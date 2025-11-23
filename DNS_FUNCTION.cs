using DnsClient;
using System;
using System.CodeDom.Compiler;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace prj_cuoiky_ltm
{
    public static class DNS_FUNCTION
    {
        public static string domainName;

        public static bool SSLcheck { get; set; } = false;

        public class location
        {
            public string IP { get; set; }
            public double Lat { get; set; }
            public double Lon { get; set; }
            public string Country { get; set; }
            public string City { get; set; }
        }


        public static IPAddress[] getAddress()
        {
            // Hỗ trợ IP trực tiếp hoặc hostname
            if (!string.IsNullOrWhiteSpace(domainName) && IPAddress.TryParse(domainName, out var ip))
            {
                return new[] { ip };
            }
            return Dns.GetHostEntry(domainName).AddressList;
        }

        public static async Task<IPAddress[]> GetAddressAsync()
        {
            return await Task.Run(() => getAddress());
        }

        // Chuẩn hoá mọi đầu vào (domain/url/uri/ip) về host hoặc IP thuần
        public static string NormalizeToHostOrIp(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            input = input.Trim();

            // IPv6 dạng [::1]:port
            var bracketMatch = Regex.Match(input, @"^\[(.+?)\](?::\d+)?$");
            if (bracketMatch.Success)
            {
                var inner = bracketMatch.Groups[1].Value;
                if (IPAddress.TryParse(inner, out _)) return inner;
            }

            // Nếu là IP (IPv4/IPv6)
            if (IPAddress.TryParse(input, out _)) return input;

            // Nếu có scheme hoặc path/port → dùng Uri để tách host
            try
            {
                if (input.Contains("://"))
                {
                    if (Uri.TryCreate(input, UriKind.Absolute, out var u) && !string.IsNullOrWhiteSpace(u.Host))
                        return u.Host.TrimEnd('.');
                }
                else if (input.Contains("/") || input.Contains("?") || input.Contains(":"))
                {
                    if (Uri.TryCreate("http://" + input, UriKind.Absolute, out var u2) && !string.IsNullOrWhiteSpace(u2.Host))
                        return u2.Host.TrimEnd('.');
                }
            }
            catch { }

            // Mặc định: coi như hostname
            return input.TrimEnd('.');
        }

        // Kiểm tra có thể phân giải DNS hay không (hostname) hoặc IP hợp lệ
        public static async Task<bool> IsResolvableAsync(string hostOrIp, int dnsTimeoutSeconds = 5)
        {
            if (string.IsNullOrWhiteSpace(hostOrIp)) return false;
            if (IPAddress.TryParse(hostOrIp, out _)) return true; // IP hợp lệ coi như tồn tại
            try
            {
                var resolveTask = Dns.GetHostAddressesAsync(hostOrIp);
                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(dnsTimeoutSeconds));
                var completed = await Task.WhenAny(resolveTask, timeoutTask).ConfigureAwait(false);
                if (completed != resolveTask) return false; // timeout
                var addrs = await resolveTask.ConfigureAwait(false);
                return addrs != null && addrs.Length > 0;
            }
            catch
            {
                return false;
            }
        }

        public static async Task<bool> TestVPNConnection(string ip, string port, string protocol = "http")
        {
            try
            {
                // Tạo proxy
                var proxy = new System.Net.WebProxy($"{protocol}://{ip}:{port}", true);

                // Gắn proxy vào HttpClient
                var handler = new HttpClientHandler
                {
                    Proxy = proxy,
                    UseProxy = true,
                };

                using (var client = new HttpClient(handler))
                {
                    client.Timeout = TimeSpan.FromSeconds(20); // tránh treo lâu

                    // URL kiểm tra nhẹ, Google trả về 204 nếu OK
                    var testUrl = "https://www.google.com/generate_204";

                    var response = await client.GetAsync(testUrl);

                    // Nếu kết nối thành công (200 <= code < 400)
                    return response.IsSuccessStatusCode;
                }
            }
            catch
            {
                return false;
            }
        }

        public static async Task<bool> TestVPNConnectionCredential(string ip, string port, string pass, string username, string protocol = "http")
        {
            try
            {
                // Tạo proxy
                var proxy = new System.Net.WebProxy($"{protocol}://{ip}:{port}", true);

                // Gắn proxy vào HttpClient
                var handler = new HttpClientHandler
                {
                    Proxy = proxy,
                    UseProxy = true,
                };

                handler.Proxy.Credentials = new NetworkCredential(username, pass);

                using (var client = new HttpClient(handler))
                {
                    client.Timeout = TimeSpan.FromSeconds(5); // tránh treo lâu

                    // URL kiểm tra nhẹ, Google trả về 204 nếu OK
                    var testUrl = "https://www.google.com/generate_204";

                    var response = await client.GetAsync(testUrl);

                    // Nếu kết nối thành công (200 <= code < 400)
                    return response.IsSuccessStatusCode;
                }
            }
            catch
            {
                // Lỗi kết nối, timeout, DNS fail, v.v...
                return false;
            }
        }

        public class FireWallInfo
        {
            public string Domain { get; set; }
            public long ResponseTimeMs { get; set; }
            public int StatusCode { get; set; }
            public string StatusMessage { get; set; }
            public List<string> DetectedFirewalls { get; set; } = new List<string>();
            public string RawHeaders { get; set; }
            public string RawBody { get; set; }
            public string ErrorMessage { get; set; }
            public bool Timeout { get; set; }

            public bool HasWaf => DetectedFirewalls.Count > 0;
        }

        public static class FireWallFunction
        {
            public static async Task<FireWallInfo> CheckFireWallAsync(string domain, bool ignoreSslErrors = false)
            {
                ignoreSslErrors = SSLcheck;
                var result = new FireWallInfo { Domain = domain };

                if (string.IsNullOrWhiteSpace(domain))
                {
                    result.ErrorMessage = "Domain is empty.";
                    return result;
                }

                string url = domain.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                    ? domain
                    : "https://" + domain;

                try
                {
                    ServicePointManager.SecurityProtocol =
                        SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                    var handler = new HttpClientHandler
                    {
                        AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                        AllowAutoRedirect = true
                    };

                    if (ignoreSslErrors)
                    {
                        handler.ServerCertificateCustomValidationCallback = (sender2, cert, chain, errors) => true;
                    }

                    using var client = new HttpClient(handler)
                    {
                        Timeout = TimeSpan.FromSeconds(15)
                    };

                    var sw = Stopwatch.StartNew();
                    var response = await client.GetAsync(url);
                    sw.Stop();

                    result.ResponseTimeMs = sw.ElapsedMilliseconds;
                    result.StatusCode = (int)response.StatusCode;
                    result.StatusMessage = response.ReasonPhrase;
                    result.RawHeaders = response.Headers.ToString();
                    result.RawBody = await response.Content.ReadAsStringAsync();

                    // --- Signature Detection ---
                    var headerSignatures = GetSignaturePatterns();

                    foreach (var sig in headerSignatures)
                    {
                        if (Regex.IsMatch(result.RawHeaders + result.RawBody, sig.Value, RegexOptions.IgnoreCase))
                        {
                            result.DetectedFirewalls.Add(sig.Key);
                        }
                    }
                }
                catch (HttpRequestException ex)
                {
                    result.ErrorMessage = $"HttpRequestException: {ex.Message} | Inner: {ex.InnerException?.Message}";
                }
                catch (TaskCanceledException)
                {
                    result.Timeout = true;
                    result.ErrorMessage = "Timeout: Server không phản hồi kịp thời.";
                }
                catch (Exception ex)
                {
                    result.ErrorMessage = $"Error: {ex.Message} | Inner: {ex.InnerException?.Message}";
                }

                return result;
            }

            private static Dictionary<string, string> GetSignaturePatterns()
            {
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Cloudflare", "cloudflare|cf-ray|cf-request-id|__cfduid|__cf_bm|cf-chl-bypass" },
                { "Akamai", "AkamaiGHost|Akamai|X-Akamai-|akamai-cache" },
                { "Imperva", "Incapsula|visid_incap_|incap_ses|x-iinfo|imperva" },
                { "F5 BIG-IP", "BIGipServer|F5|X-F5-Request-ID|X-WA-Info" },
                { "Fortinet", "FortiWeb|fortigate|FGT|fortiwaf" },
                { "Barracuda", "Barracuda|barracuda|barra" },
                { "AWS / CloudFront", "x-amz-cf-id|x-cache|Via: 1.1 .*amazon|CloudFront" },
                { "Fastly", "Fastly|fastly|x-fastly" },
                { "StackPath", "stackpath|StackPath" },
                { "Radware AppWall", "radware|appwall|x-slb" },
                { "Citrix / NetScaler", "netscaler|citrix|NSC_" },
                { "Palo Alto", "pan|PA-|X-PAN-" },
                { "Yunjiasu (Baidu)", "yunjiasu|bfe|baidu" },
                { "DDoS-GUARD", "ddos-guard|ddosguard" },
                { "DOSarrest", "dosarrest|DOSarrest" },
                { "Cloudbric", "cloudbric" },
                { "Distil Networks", "Distil|x-distil" },
                { "PerimeterX", "PerimeterX|px-captcha|px_cookie|x-px-" },
                { "DataDome", "DataDome|datadome" },
                { "Signal Sciences", "signalsciences|signalsciences-cookie" },
                { "Reblaze", "reblaze|rbzid" },
                { "NSFOCUS", "nsfocus|NSFOCUS" },
                { "SafeDog", "safedog|WAF/2.0" },
                { "Armor Defense", "armor|armor-def" },
                { "BitNinja", "bitninja|bnx_" },
                { "ModSecurity", "Mod_Security|mod_security|mod_security2" },
                { "Naxsi", "naxsi|NAXSI" },
                { "360 WAF (Qihoo)", "360wzws|wzws-waf-cgi|360waf|360security" },
                { "Wordfence", "Wordfence|wf_loginalert" },
                { "Sucuri", "Sucuri|sucuri|sucuri_cloudproxy_uuid" },
                { "Azure Front Door", "azurefd|x-azure-ref" },
                { "BlazingFast", "blazingfast|bf_cache" },
                { "Imunify360", "imunify|imunify360" },
                { "AliYun / Alibaba", "aliyun|alibaba|x-aliyun" },
                { "ArvanCloud", "arvancloud|x-arvancloud" },
                { "Qiniu WAF", "qiniu|QiniuCDN" },
                { "Tencent Cloud", "tencent|QCloud|x-tencent" },
                { "Huawei Cloud", "huaweicloud|huawei" },
                { "AppTrana", "apptrana" },
                { "Generic WAF", "waf|firewall|blocked|Access Denied" }
            };
            }
        }

        public class FrameworkInfo
        {
            public string Url { get; set; } = "";
            public bool IsValidUrl { get; set; }
            public int StatusCode { get; set; }
            public Dictionary<string, string> Headers { get; set; } = new();
            public List<string> DetectedFrameworks { get; set; } = new();
            public string ErrorMessage { get; set; } = "";
        }

        public static async Task<FrameworkInfo> DetectAsync(string input)
        {
            var info = new FrameworkInfo();

            // --- Chuẩn hoá URL ---
            string url = (input.StartsWith("http://") || input.StartsWith("https://")) ? input : "https://" + input;

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                info.ErrorMessage = "URL không hợp lệ.";
                info.IsValidUrl = false;
                return info;
            }

            info.Url = uri.ToString();
            info.IsValidUrl = true;

            try
            {
                var handler = new HttpClientHandler
                {
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                    ServerCertificateCustomValidationCallback = (req, cert, chain, errors) => true
                };

                using var http = new HttpClient(handler);
                http.Timeout = TimeSpan.FromSeconds(15);
                http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");

                var resp = await http.GetAsync(url);
                info.StatusCode = (int)resp.StatusCode;

                foreach (var header in resp.Headers)
                    info.Headers[header.Key] = string.Join(", ", header.Value);

                var html = await resp.Content.ReadAsStringAsync();
                var found = new List<string>();

                void check(string pattern, string msg)
                {
                    if (Regex.IsMatch(html, pattern, RegexOptions.IgnoreCase))
                        found.Add(msg);
                }

                // --- Header check ---
                if (resp.Headers.TryGetValues("Server", out var server))
                    found.Add("Server: " + string.Join(", ", server));
                if (resp.Headers.TryGetValues("X-Powered-By", out var powered))
                    found.Add("Powered By: " + string.Join(", ", powered));
                if (resp.Headers.TryGetValues("X-AspNet-Version", out var asp))
                    found.Add("ASP.NET Version: " + string.Join(", ", asp));

                // --- META GENERATOR ---
                var metaGen = Regex.Match(html, @"<meta\s+name=['""]generator['""]\s+content=['""]([^'""]+)['""]", RegexOptions.IgnoreCase);
                if (metaGen.Success)
                    found.Add("Generator: " + metaGen.Groups[1].Value);
                // --- PHP CMS & Framework ---
                check(@"wp-content|wp-includes", "WordPress");
                check(@"woocommerce", "WooCommerce (WordPress Plugin)");
                check(@"joomla|Joomla!", "Joomla");
                check(@"drupal", "Drupal");
                check(@"moodle", "Moodle");
                check(@"magento", "Magento");
                check(@"prestashop", "PrestaShop");
                check(@"typo3", "TYPO3");
                check(@"laravel", "Laravel");
                check(@"symfony", "Symfony");
                check(@"codeigniter", "CodeIgniter");
                check(@"yii", "Yii Framework");
                check(@"cakephp", "CakePHP");
                check(@"phpsessid", "Generic PHP Site");
                check(@"fuelphp", "FuelPHP");
                check(@"phalcon", "Phalcon");
                check(@"zend", "Zend Framework");

                // --- Python Frameworks ---
                check(@"django|csrftoken", "Django");
                check(@"flask", "Flask");
                check(@"pyramid", "Pyramid");
                check(@"bottle", "Bottle");
                check(@"tornado", "Tornado");
                check(@"fastapi", "FastAPI");

                // --- Ruby Frameworks ---
                check(@"rails|_rails_session", "Ruby on Rails");
                check(@"sinatra", "Sinatra");
                check(@"hanami", "Hanami");

                // --- Java Frameworks ---
                check(@"spring", "Spring Framework");
                check(@"jsp", "JavaServer Pages");
                check(@"jsf", "JavaServer Faces");
                check(@"struts", "Apache Struts");
                check(@"grails", "Grails");

                // --- .NET / Microsoft Stack ---
                check(@"__VIEWSTATE", "ASP.NET WebForms");
                check(@"X-AspNetMvc-Version", "ASP.NET MVC");
                check(@"blazor", "Blazor");
                check(@"razor", "Razor Pages");
                check(@"aspnetcore", "ASP.NET Core");

                // --- Node.js & JavaScript Backends ---
                check(@"express", "Express.js");
                check(@"nestjs", "NestJS");
                check(@"hapi", "Hapi.js");
                check(@"koa", "Koa.js");
                check(@"sails", "Sails.js");
                check(@"adonis", "AdonisJS");

                // --- Frontend JS Frameworks ---
                check(@"__NEXT_DATA__", "Next.js");
                check(@"__NUXT__", "Nuxt.js");
                check(@"React", "React.js");
                check(@"Angular", "Angular");
                check(@"Vue", "Vue.js");
                check(@"Svelte", "Svelte");
                check(@"Alpine\.js", "Alpine.js");
                check(@"ember", "Ember.js");
                check(@"backbone", "Backbone.js");
                check(@"jquery", "jQuery");

                // --- CMS khác ---
                check(@"ghost", "Ghost CMS");
                check(@"craftcms", "CraftCMS");
                check(@"strapi", "Strapi (Headless CMS)");
                check(@"directus", "Directus");
                check(@"keystone", "KeystoneJS");
                check(@"contao", "Contao CMS");
                check(@"silverstripe", "SilverStripe");

                // --- E-commerce Platforms ---
                check(@"shopify", "Shopify");
                check(@"bigcommerce", "BigCommerce");
                check(@"opencart", "OpenCart");
                check(@"oscommerce", "osCommerce");
                check(@"wix", "Wix");
                check(@"squarespace", "Squarespace");

                // --- Hosting / CDN / PaaS ---
                check(@"cloudflare", "Cloudflare");
                check(@"vercel", "Vercel Hosting");
                check(@"netlify", "Netlify");
                check(@"firebase", "Firebase Hosting");
                check(@"heroku", "Heroku");
                check(@"digitalocean", "DigitalOcean");
                check(@"azurewebsites", "Microsoft Azure Web App");
                check(@"amazonaws", "Amazon AWS");
                check(@"google", "Google Cloud");
                check(@"fastly", "Fastly CDN");

                // --- Security / Headers / Others ---
                check(@"mod_security", "Apache ModSecurity");
                check(@"csp", "Content-Security-Policy Detected");
                check(@"x-powered-by", "Server Technology Header Present");

                info.DetectedFrameworks = found;
            }
            catch (Exception ex)
            {
                info.ErrorMessage = ex.Message;
            }

            return info;
        }

        private static readonly HttpClient _http = new HttpClient() { Timeout = TimeSpan.FromSeconds(10) };

        // Danh sách subdomain phổ biến (dùng để brute)
        private static readonly string[] _commonSubdomains = new[]
        {
            "www","mail","ftp","admin","cpanel","webmail","ns1","ns2",
            "blog","dev","test","api","app","cdn","chat","docs","drive",
            "forum","help","img","login","media","mobile","my","news",
            "portal","shop","ssl","static","support","video","vpn","wiki",
            "me","alarm","elearning","learn","learning","music","meeting",
            "qna","quiz","sharecode","sharedoc","sharefile","shortlink","tailieu"
        };

        /// <summary>
        /// DomainResult chứa toàn bộ thông tin cần thiết cho mỗi host
        /// </summary>
        public class DomainResult
        {
            public string Host { get; set; }
            public string Ip { get; set; }
            public string ASN { get; set; }
            public string ASNName { get; set; }
            public string RevIP { get; set; }

        }

        /// <summary>
        /// Kết quả quét DNS records cho domain chính
        /// </summary>
        public class DnsRecordResult
        {
            public List<string> MxRecords { get; set; } = new List<string>();
            public List<string> NsRecords { get; set; } = new List<string>();
            public List<string> TxtRecords { get; set; } = new List<string>();
        }

        public static async Task<DnsRecordResult> ScanDnsRecordsAsync(
    string domain,
    IProgress<string>? progress)
        {
            var result = new DnsRecordResult();
            progress?.Report($"[DNS] Đang quét DNS records cho: {domain}");

            try
            {
                var lookup = new LookupClient();

                // Chạy tất cả query song song
                var mxTask = lookup.QueryAsync(domain, QueryType.MX);
                var txtTask = lookup.QueryAsync(domain, QueryType.TXT);
                var nsTask = lookup.QueryAsync(domain, QueryType.NS);

                await Task.WhenAll(mxTask, txtTask, nsTask);

                // Đọc kết quả
                var mxRecords = mxTask.Result.Answers.MxRecords();
                var txtRecords = txtTask.Result.Answers.TxtRecords();
                var nsRecords = nsTask.Result.Answers.NsRecords();


                // Convert
                foreach (var record in mxRecords)
                    result.MxRecords.Add(record.Exchange.Value);

                foreach (var record in txtRecords)
                    result.TxtRecords.Add(string.Join(" ", record.Text));

                foreach (var record in nsRecords)
                    result.NsRecords.Add(record.NSDName.Value);


                // Progress
                progress?.Report($"[DNS] MX: {result.MxRecords.Count}, TXT: {result.TxtRecords.Count}, NS: {result.NsRecords.Count}");
            }
            catch (Exception ex)
            {
                progress?.Report($"[DNS ERROR] {ex.Message}");
            }

            return result;
        }

        public static async Task<List<DomainResult>> MassiveBruteForceAsync(
    string domain,
    IProgress<string> progress = null,
    int maxParallelism = 100,
    int resolveTimeoutSeconds = 5,
    CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(domain))
                return new List<DomainResult>();

            domain = TrimDomain(domain);

            var candidates = _commonSubdomains.Select(s => $"{s}.{domain}").ToList();

            var resultsBag = new ConcurrentDictionary<string, DomainResult>(StringComparer.OrdinalIgnoreCase);
            var semaphore = new SemaphoreSlim(maxParallelism);
            var tasks = new List<Task>();

            foreach (var sub in candidates)
            {
                if (cancellationToken.IsCancellationRequested) break;

                await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);

                var task = Task.Run(async () =>
                {
                    try
                    {
                        // Race DNS lookup với timeout
                        var lookupTask = Dns.GetHostAddressesAsync(sub);
                        var delayTask = Task.Delay(TimeSpan.FromSeconds(resolveTimeoutSeconds), cancellationToken);

                        var completed = await Task.WhenAny(lookupTask, delayTask).ConfigureAwait(false);

                        if (completed != lookupTask)
                            return; // timeout

                        IPAddress[] addrs = null;
                        try { addrs = await lookupTask.ConfigureAwait(false); } catch { }

                        if (addrs == null || addrs.Length == 0)
                            return; // no DNS

                        var ip = addrs[0].ToString();


                        var isReal = await IsRealSubdomainAsync(sub, domain);
                        if (!isReal)
                        {
                            progress?.Report($"[-] {sub} → fake (wildcard detected)");
                            return;
                        }

                        // Subdomain hợp lệ
                        var dr = new DomainResult
                        {
                            Host = sub,
                            Ip = ip,
                            //HasA = true
                        };

                        // Song song enrich
                        var asnTask = GetAsnInfoAsync(ip);
                        var revTask = Task.Run(() => DoReverseLookup(ip));


                        await Task.WhenAll(asnTask, revTask).ConfigureAwait(false);

                        var asnInfo = asnTask.Result;
                        dr.ASN = asnInfo?.Asn;
                        dr.ASNName = asnInfo?.AsnName;
                        dr.RevIP = revTask.Result;

                        resultsBag.TryAdd(sub, dr);

                        progress?.Report($"[FOUND] {sub} -> {ip}");
                    }
                    catch (Exception ex)
                    {
                        progress?.Report($"[ERR] {sub}: {ex.Message}");
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }, cancellationToken);

                tasks.Add(task);

                if (tasks.Count >= maxParallelism * 4)
                {
                    try { await Task.WhenAll(tasks).ConfigureAwait(false); } catch { }
                    tasks.Clear();
                }
            }

            try { await Task.WhenAll(tasks).ConfigureAwait(false); } catch { }

            return resultsBag.Values.OrderBy(x => x.Host).ToList();
        }

        /// <summary>
        /// Small helper for reverse DNS
        /// </summary>
        public static string DoReverseLookup(string ip)
        {
            try
            {
                var entry = Dns.GetHostEntry(ip);
                return entry?.HostName;
            }
            catch { return null; }
        }

        /// <summary>
        /// Get ASN info from ipinfo.io
        /// </summary>
        public static async Task<(string Asn, string AsnName, string Country)?> GetAsnInfoAsync(string ip)
        {
            try
            {
                var url = $"https://ipinfo.io/{WebUtility.UrlEncode(ip)}/json";
                var resp = await _http.GetAsync(url).ConfigureAwait(false);
                resp.EnsureSuccessStatusCode();
                var json = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);

                var doc = JsonDocument.Parse(json);
                string org = null, country = null;
                if (doc.RootElement.TryGetProperty("org", out var orgEl)) org = orgEl.GetString();
                if (doc.RootElement.TryGetProperty("country", out var cEl)) country = cEl.GetString();

                if (string.IsNullOrEmpty(org)) return (null, null, country);

                var parts = org.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                var asn = parts.Length > 0 ? parts[0] : null;
                var asnName = parts.Length > 1 ? parts[1] : null;
                return (asn, asnName, country);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Placeholder: lấy Open Services từ DB
        /// </summary>


        /// <summary>
        /// Kiểm tra subdomain có tồn tại thật không – tránh wildcard.
        /// </summary>
        public static async Task<bool> IsRealSubdomainAsync(string sub, string parentDomain)
        {
            try
            {
                // 1) Kiểm tra A record
                var addrs = await Dns.GetHostAddressesAsync(sub);
                if (addrs == null || addrs.Length == 0)
                    return false;

                var resolvedIp = addrs[0].ToString();

                // 2) Kiểm tra wildcard: resolve một subdomain ngẫu nhiên để so sánh
                var rnd = Guid.NewGuid().ToString("N").Substring(0, 8);
                var fakeSub = $"{rnd}.{parentDomain}";

                try
                {
                    var fakeAddrs = await Dns.GetHostAddressesAsync(fakeSub);
                    if (fakeAddrs != null && fakeAddrs.Length > 0)
                    {
                        // Nếu IP của sub thật bằng IP wildcard → kết quả giả
                        if (fakeAddrs[0].ToString() == resolvedIp)
                            return false;
                    }
                }
                catch { }

                // 3) HTTP HEAD probe (nếu server có web)
                try
                {
                    using var req = new HttpRequestMessage(HttpMethod.Head, $"http://{sub}");
                    using var resp = await _http.SendAsync(req);
                    if ((int)resp.StatusCode < 500)
                        return true;
                }
                catch { }

                return true; // passed DNS, non-wildcard → hợp lệ
            }
            catch
            {
                return false;
            }
        }

        private static string TrimDomain(string input)
        {
            input = input.Trim();
            input = Regex.Replace(input, @"^https?://", "", RegexOptions.IgnoreCase).TrimEnd('/');
            return input;
        }

        public static async Task<(double Lat, double Lon, string Country, string City)> GetGeoInfoAsync(string ip)
        {
            using var client = new HttpClient();

            string url = $"http://ip-api.com/json/{Uri.EscapeDataString(ip)}?fields=status,message,country,city,lat,lon";
            string json = await client.GetStringAsync(url);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Kiểm tra API lỗi
            if (root.TryGetProperty("status", out var statusProp) &&
                statusProp.GetString() == "fail")
            {
                string msg = root.TryGetProperty("message", out var msgProp)
                    ? msgProp.GetString()
                    : "Unknown error";

                throw new Exception($"GeoIP lookup failed: {msg}");
            }

            // Lấy giá trị an toàn
            double lat = root.TryGetProperty("lat", out var latProp) ? latProp.GetDouble() : 0;
            double lon = root.TryGetProperty("lon", out var lonProp) ? lonProp.GetDouble() : 0;

            string country = root.TryGetProperty("country", out var cProp) ? cProp.GetString() : "";
            string city = root.TryGetProperty("city", out var cityProp) ? cityProp.GetString() : "";

            return (lat, lon, country, city);
        }
        public static async Task<List<location>> getLocationList(string[] IPs)
        {
            var results = new List<location>();

            if (IPs == null || IPs.Length == 0)
                return results;

            // Chạy song song tất cả truy vấn geo
            var tasks = IPs.Select(async ip =>
            {
                try
                {
                    var geo = await GetGeoInfoAsync(ip);
                    return new location
                    {
                        IP = ip,
                        Lat = geo.Lat,
                        Lon = geo.Lon,
                        Country = geo.Country,
                        City = geo.City
                    };
                }
                catch
                {
                    return null;
                }
            });

            var completed = await Task.WhenAll(tasks);

            // Lọc bỏ null (những IP query lỗi)
            results = completed.Where(x => x != null).ToList();

            return results;
        }

        public static string GetOSMMapUrl(double lat, double lon)
        {
            return $"https://www.openstreetmap.org/#map=12/{lat}/{lon}";
        }



        public static class WhoisClient
        {
            private const int PORT = 43;
            private const int TIMEOUT = 9000;

            private static async Task<string> SendWhoisAsync(string server, string query)
            {
                using TcpClient client = new TcpClient();

                var connectTask = client.ConnectAsync(server, PORT);
                if (await Task.WhenAny(connectTask, Task.Delay(TIMEOUT)) != connectTask)
                    throw new TimeoutException("Timeout connecting to WHOIS server: " + server);

                using NetworkStream stream = client.GetStream();
                using StreamWriter writer = new StreamWriter(stream, Encoding.ASCII)
                {
                    NewLine = "\r\n",
                    AutoFlush = true
                };
                using StreamReader reader = new StreamReader(stream, Encoding.ASCII);

                await writer.WriteLineAsync(query);
                return await reader.ReadToEndAsync();
            }

            private static async Task<string> GetIanaWhoisServerAsync(string domain)
            {
                string tld = domain.Substring(domain.LastIndexOf('.') + 1);
                string data = await SendWhoisAsync("whois.iana.org", tld);

                foreach (string line in data.Split('\n'))
                {
                    if (line.StartsWith("whois:", StringComparison.OrdinalIgnoreCase))
                        return line.Split(':')[1].Trim();
                }

                throw new Exception("IANA: No WHOIS server found for this TLD.");
            }

            public static async Task<string> QueryFullWhoisAsync(string domain)
            {
                StringBuilder output = new StringBuilder();

        
                string registryServer = await GetIanaWhoisServerAsync(domain);

                output.AppendLine("===== IANA WHOIS =====");
                output.AppendLine("Server: whois.iana.org");
                output.AppendLine();

                string registryResult = await SendWhoisAsync(registryServer, domain);

                output.AppendLine("===== REGISTRY WHOIS =====");
                output.AppendLine($"Server: {registryServer}");
                output.AppendLine(registryResult);
                output.AppendLine();

                string registrarServer = null;

                foreach (string line in registryResult.Split('\n'))
                {
                    if (line.StartsWith("Registrar WHOIS Server:", StringComparison.OrdinalIgnoreCase))
                    {
                        registrarServer = line.Split(':')[1].Trim();
                        break;
                    }
                }

                if (!string.IsNullOrWhiteSpace(registrarServer))
                {
                    string registrarResult = await SendWhoisAsync(registrarServer, domain);

                    output.AppendLine("===== REGISTRAR WHOIS =====");
                    output.AppendLine($"Server: {registrarServer}");
                    output.AppendLine(registrarResult);
                }

                return output.ToString();
            }
        }
    }
}
