using DnsClient;
using DnsClient.Protocol;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static prj_cuoiky_ltm.DNS_FUNCTION;
using static System.Net.Mime.MediaTypeNames;

namespace prj_cuoiky_ltm
{
    public partial class DetailSearch : Form
    {
        private string currentIDDiaChi;
        private string currentIDTT;
        public DetailSearch()
        {
            InitializeComponent();
            ARecorddataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AAAARecorddataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MXRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            NSRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            TXTRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SubdomainDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.DoubleBuffered = true;
        }

        public DetailSearch(string idDiaChi, string IDTT = "")
        {
            InitializeComponent();
            ARecorddataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AAAARecorddataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MXRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            NSRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            TXTRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SubdomainDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.DoubleBuffered = true;
            currentIDDiaChi = idDiaChi;
            currentIDTT = IDTT;
        }
        public class IPDisplay
        {
            public string Address { get; set; }
        }

        private async void DetailSearch_Load(object sender, EventArgs e)
        {
            try
            {
                string domain = DNS_FUNCTION.domainName;
                // Chuẩn hoá domain thành hostname hợp lệ (loại bỏ scheme, path)
                string normalized = NormalizeHostname(domain);
                if (string.IsNullOrWhiteSpace(normalized))
                {
                    MessageBox.Show("Domain/host không hợp lệ.");
                    Close();
                    return;
                }
                DNS_FUNCTION.domainName = normalized;
                bool ignoreSsl = DNS_FUNCTION.SSLcheck;
                // Tạo ID Thông Tin TRƯỚC khi chạy các tác vụ phụ thuộc
                currentIDTT = DATABASE.InsertThongTin(currentIDDiaChi, "Init");
                if (string.IsNullOrWhiteSpace(currentIDTT))
                {
                    MessageBox.Show("Không thể khởi tạo bản ghi 'thongtin' cho phiên làm việc hiện tại.");
                    Close();
                    return;
                }

                // 🔹 Chạy 2 tác vụ song song: DNS lookup và Firewall check
                var dnsTask = Task.Run(async () =>
                {
                    try
                    {
                        // Lấy danh sách IP
                        IPAddress[] addressList = await DNS_FUNCTION.GetAddressAsync();

                        // Tách IPv4 / IPv6 (chỉ giữ ToString)
                        var ipv4 = addressList
                            .Where(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                            .Select(ip => ip.ToString())
                            .ToArray();

                        var ipv6 = addressList
                            .Where(ip => ip.AddressFamily == AddressFamily.InterNetworkV6)
                            .Select(ip => ip.ToString())
                            .ToArray();

                        var ipv4Locations = await DNS_FUNCTION.getLocationList(ipv4);
                        var ipv6Locations = await DNS_FUNCTION.getLocationList(ipv6);

                        // Sau khi cập nhật DataGridView ARecorddataGridView
                        foreach (var loc in ipv4Locations)
                        {
                            DATABASE.InsertA_AAAARecord(
                                currentIDTT,
                                false,               // IPv4 → false → NUMBER(1) = 0
                                loc.IP,
                                loc.Country,
                                loc.City,
                                loc.Lat,
                                loc.Lon
                            );
                        }

                        // Sau khi cập nhật DataGridView AAAARecorddataGridView
                        foreach (var loc in ipv6Locations)
                        {
                            DATABASE.InsertA_AAAARecord(
                                currentIDTT,
                                true,                // IPv6 → true → NUMBER(1) = 1
                                loc.IP,
                                loc.Country,
                                loc.City,
                                loc.Lat,
                                loc.Lon
                            );
                        }


                        // Tạo DataTable cho IPv4
                        DataTable dt4 = new DataTable();
                        dt4.Columns.Add("IP");
                        dt4.Columns.Add("Country");
                        dt4.Columns.Add("City");
                        dt4.Columns.Add("Lat");
                        dt4.Columns.Add("Lon");

                        foreach (var loc in ipv4Locations)
                        {
                            dt4.Rows.Add(loc.IP, loc.Country, loc.City, loc.Lat, loc.Lon);
                        }

                        // Tạo DataTable cho IPv6
                        DataTable dt6 = new DataTable();
                        dt6.Columns.Add("IP");
                        dt6.Columns.Add("Country");
                        dt6.Columns.Add("City");
                        dt6.Columns.Add("Lat");
                        dt6.Columns.Add("Lon");

                        foreach (var loc in ipv6Locations)
                        {
                            dt6.Rows.Add(loc.IP, loc.Country, loc.City, loc.Lat, loc.Lon);
                        }



                        // Cập nhật UI
                        Invoke((Action)(() =>
                        {
                            ARecorddataGridView.DataSource = dt4;
                            AAAARecorddataGridView.DataSource = dt6;
                        }));
                    }
                    catch (Exception ex)
                    {
                        Invoke((Action)(() =>
                        {
                            MessageBox.Show("DNS lookup failed: " + ex.Message);
                        }));
                    }
                });


                var firewallTask = Task.Run(async () =>
                {
                    try
                    {
                        var info = await DNS_FUNCTION.FireWallFunction.CheckFireWallAsync(domain, ignoreSsl);
                        // Lưu vào DB (Firewall)
                        try
                        {
                            var sb = new StringBuilder();
                            sb.AppendLine($"Domain: {info.Domain}");
                            if (info.Timeout) sb.AppendLine("Timeout: true");
                            if (info.StatusCode != 0) sb.AppendLine($"HTTP: {info.StatusCode} {info.StatusMessage}");
                            if (!string.IsNullOrEmpty(info.ErrorMessage)) sb.AppendLine("Error: " + info.ErrorMessage);
                            if (info.HasWaf)
                            {
                                sb.AppendLine("Detected:");
                                foreach (var fw in info.DetectedFirewalls)
                                    sb.AppendLine("- " + fw);
                            }
                            DATABASE.InsertAdditionalInfo(currentIDTT, "Firewall", sb.ToString());
                        }
                        catch { }

                        Invoke((Action)(() =>
                        {
                            if (info.HasWaf)
                            {
                                FireWallRichTextBox.AppendText($"--- SIGNATURE DETECTION ---\r\n");
                                foreach (var fw in info.DetectedFirewalls)
                                    FireWallRichTextBox.AppendText($"Firewall detected: {fw}\r\n");
                            }
                            else if (!string.IsNullOrEmpty(info.ErrorMessage))
                            {
                                FireWallRichTextBox.AppendText($"Error: {info.ErrorMessage}\r\n");
                            }
                            else
                            {
                                FireWallRichTextBox.AppendText("Không phát hiện signature WAF rõ ràng.\r\n");
                            }
                        }));
                    }
                    catch (Exception ex)
                    {
                        Invoke((Action)(() =>
                        {
                            MessageBox.Show("Firewall check error: " + ex.Message);
                            Close();
                        }));
                    }
                });

                var frameworktask = DetectFrameworkAsync(DNS_FUNCTION.domainName);
                var whoisTask = appendWhoIsResult();

                var progress = new Progress<string>(s =>
                {
                    textBox_HienThi.AppendText(s + "\r\n");
                });

                var dnsResults = await DNS_FUNCTION.ScanDnsRecordsAsync(DNS_FUNCTION.domainName, progress);
                var results = await DNS_FUNCTION.MassiveBruteForceAsync(DNS_FUNCTION.domainName, progress, maxParallelism: 100, resolveTimeoutSeconds: 4);

                var displayRecord = displayRecords(results, dnsResults);
                // 🔹 Đợi cả hai hoàn tất
                await Task.WhenAll(dnsTask, firewallTask, frameworktask, displayRecord, whoisTask);

                AppendBasicInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cannot extract '{DNS_FUNCTION.domainName}':\n{ex.Message}");
                Close();
            }
        }

        private static string NormalizeHostname(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            input = input.Trim();
            try
            {
                if (input.Contains("://"))
                {
                    var uri = new Uri(input);
                    return string.IsNullOrWhiteSpace(uri.Host) ? null : uri.Host.TrimEnd('.');
                }
                if (input.Contains("/") || input.Contains("?"))
                {
                    var uri = new Uri("http://" + input);
                    return string.IsNullOrWhiteSpace(uri.Host) ? null : uri.Host.TrimEnd('.');
                }
                return input.TrimEnd('.');
            }
            catch
            {
                return input.TrimEnd('.');
            }
        }

        private async Task DetectFrameworkAsync(string input)
        {
            var info = await DNS_FUNCTION.DetectAsync(input);

            FrameworkRichTextBox.Clear();
            var sb = new StringBuilder();

            if (!info.IsValidUrl)
            {
                FrameworkRichTextBox.AppendText("URL không hợp lệ.\r\n");
                sb.AppendLine("URL không hợp lệ.");
                try { DATABASE.InsertAdditionalInfo(currentIDTT, "Framework", sb.ToString()); } catch { }
                return;
            }

            if (!string.IsNullOrEmpty(info.ErrorMessage))
            {
                FrameworkRichTextBox.AppendText("Lỗi: " + info.ErrorMessage + "\r\n");
                sb.AppendLine("Lỗi: " + info.ErrorMessage);
                try { DATABASE.InsertAdditionalInfo(currentIDTT, "Framework", sb.ToString()); } catch { }
                return;
            }

            FrameworkRichTextBox.AppendText($"Kết quả phát hiện cho {info.Url}\r\n");
            FrameworkRichTextBox.AppendText($"Status code: {info.StatusCode}\r\n\r\n");
            sb.AppendLine($"Kết quả phát hiện cho {info.Url}");
            sb.AppendLine($"Status code: {info.StatusCode}");

            if (info.DetectedFrameworks.Count > 0)
            {
                foreach (var f in info.DetectedFrameworks)
                {
                    FrameworkRichTextBox.AppendText("• " + f + "\r\n");
                    sb.AppendLine("• " + f);
                }
            }
            else
            {
                FrameworkRichTextBox.AppendText("Không phát hiện rõ ràng framework.\r\n");
                sb.AppendLine("Không phát hiện rõ ràng framework.");
            }

            try { DATABASE.InsertAdditionalInfo(currentIDTT, "Framework", sb.ToString()); } catch { }
        }

        private void DetailSearchpanel_Paint(object sender, PaintEventArgs e)
        {

        }
     
        private async Task displayRecords(List<DomainResult> results, DnsRecordResult dnsResults)
        {
            string input = DNS_FUNCTION.domainName;

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Vui lòng nhập tên miền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            textBox_HienThi.Clear();
            textBox_HienThi.AppendText($"[+] Đang quét subdomain cho: {input}\r\n");
            textBox_HienThi.AppendText("Đang thực thi, vui lòng chờ...\r\n\r\n");

            try
            {
                var progress = new Progress<string>(s =>
                {
                    textBox_HienThi.AppendText(s + "\r\n");
                });

                // Quét DNS records (MX, NS, TXT) trước
                textBox_HienThi.AppendText("\r\n=== QUÉT DNS RECORDS ===\r\n");
               

                await appendRecords(dnsResults);
                // Quét subdomain

                appendSubdomain(results);

                // Hiển thị kết quả theo format object
                DisplayObjectFormatResults(results, dnsResults, input);


            }
            catch (Exception ex)
            {
                textBox_HienThi.AppendText($"\r\n[!] Lỗi: {ex.Message}\r\n");
            }
        }

        private async Task DisplayObjectFormatResults(List<DomainResult> subdomainResults, DnsRecordResult dnsResults, string domain)
        {
            textBox_HienThi.AppendText("\r\n=== KẾT QUẢ THEO FORMAT OBJECT ===\r\n\r\n");

            // Hiển thị DNS Records cho domain chính
            textBox_HienThi.AppendText($"Domain: {domain}\r\n");
            textBox_HienThi.AppendText("{\r\n");

            if (dnsResults != null)
            {
                if (dnsResults.MxRecords.Any())
                {
                    textBox_HienThi.AppendText("  MX Records: [\r\n");
                    foreach (var mx in dnsResults.MxRecords)
                    {
                        textBox_HienThi.AppendText($"    \"{mx}\",\r\n");
                    }
                    textBox_HienThi.AppendText("  ],\r\n");
                }

                if (dnsResults.NsRecords.Any())
                {
                    textBox_HienThi.AppendText("  NS Records: [\r\n");
                    foreach (var ns in dnsResults.NsRecords)
                    {
                        textBox_HienThi.AppendText($"    \"{ns}\",\r\n");
                    }
                    textBox_HienThi.AppendText("  ],\r\n");
                }

                if (dnsResults.TxtRecords.Any())
                {
                    textBox_HienThi.AppendText("  TXT Records: [\r\n");
                    foreach (var txt in dnsResults.TxtRecords)
                    {
                        textBox_HienThi.AppendText($"    \"{txt}\",\r\n");
                    }
                    textBox_HienThi.AppendText("  ],\r\n");
                }
            }

            // Hiển thị Subdomain Results
            if (subdomainResults != null && subdomainResults.Count > 0)
            {
                textBox_HienThi.AppendText("  Subdomains: [\r\n");

                foreach (var r in subdomainResults.OrderBy(x => x.Host))
                {
                    textBox_HienThi.AppendText("    {\r\n");
                    textBox_HienThi.AppendText($"      Host: \"{r.Host}\",\r\n");
                    textBox_HienThi.AppendText($"      IP: \"{r.Ip ?? "N/A"}\",\r\n");
                    textBox_HienThi.AppendText($"      ASN: \"{r.ASN ?? "N/A"}\",\r\n");
                    textBox_HienThi.AppendText($"      ASN_Name: \"{r.ASNName ?? "N/A"}\",\r\n");
                    textBox_HienThi.AppendText($"      RevIP: \"{r.RevIP ?? "N/A"}\",\r\n");

                    textBox_HienThi.AppendText("    },\r\n");
                }

                textBox_HienThi.AppendText("  ]\r\n");
            }
            else
            {
                textBox_HienThi.AppendText("  Subdomains: []\r\n");
            }

            textBox_HienThi.AppendText("}\r\n");

            // Thống kê
            textBox_HienThi.AppendText($"\r\n=== THỐNG KÊ ===\r\n");
            textBox_HienThi.AppendText($"Tổng số subdomain: {subdomainResults?.Count ?? 0}\r\n");
            if (dnsResults != null)
            {
                textBox_HienThi.AppendText($"MX Records: {dnsResults.MxRecords.Count}\r\n");
                textBox_HienThi.AppendText($"NS Records: {dnsResults.NsRecords.Count}\r\n");
                textBox_HienThi.AppendText($"TXT Records: {dnsResults.TxtRecords.Count}\r\n");
            }
        }

        public class RecordDisplay
        {
            public string content { get; set; }
        }

        public class NSDisplay
        {
            public string NS { get; set; }
        }
        private async Task appendRecords(DnsRecordResult dnsResults)
        {


            var TXTRecords = dnsResults.TxtRecords
                .Select(cnt => new RecordDisplay { content = cnt.ToString() })
                .ToList();

            var NSRecords = dnsResults.NsRecords
                .Select(cnt => new RecordDisplay { content = cnt.ToString() })
                .ToList();

            var MXRecords = dnsResults.MxRecords
                 .Select(cnt => new RecordDisplay { content = cnt.ToString() })
                 .ToList();

            // TXT
            foreach (var txt in dnsResults.TxtRecords)
            {
                DATABASE.InsertMXNSTXTRecord(currentIDTT,"TXT" , txt.ToString());
            }

            // NS
            foreach (var ns in dnsResults.NsRecords)
            {
                DATABASE.InsertMXNSTXTRecord(currentIDTT, "NS", ns.ToString());
            }

            // MX
            foreach (var mx in dnsResults.MxRecords)
            {
                DATABASE.InsertMXNSTXTRecord(currentIDTT, "MX", mx.ToString());
            }


            TXTRecordsDataGridView.DataSource = new BindingList<RecordDisplay>(TXTRecords);
            NSRecordsDataGridView.DataSource = new BindingList<RecordDisplay>(NSRecords);
            MXRecordsDataGridView.DataSource = new BindingList<RecordDisplay>(MXRecords);
        }

        private async Task appendSubdomain(List<DomainResult> subdomainResults)
        {
            DataTable tb = new DataTable();
            tb.Columns.Add("Host");
            tb.Columns.Add("IP");
            tb.Columns.Add("ASN");
            tb.Columns.Add("ASN Name");
            tb.Columns.Add("RevIP");
            if (subdomainResults != null && subdomainResults.Count > 0)
            {
                foreach (var r in subdomainResults.OrderBy(x => x.Host))
                {
                    tb.Rows.Add(
                        r.Host ?? "",
                        r.Ip ?? "",
                        r.ASN ?? "",
                        r.ASNName ?? "",
                        r.RevIP ?? ""
                    );
                }
                SubdomainDataGridView.DataSource = tb;
            }
            else
            {
                tb.Rows.Add(
                        "",
                        "",
                        "",
                        "",
                        ""
                    );
            }
            if (subdomainResults != null && subdomainResults.Count > 0)
            {
                foreach (var r in subdomainResults)
                {
                    DATABASE.InsertSubdomain(
                        currentIDTT,
                        r.Host ?? "",
                        r.Ip ?? "",
                        r.ASN ?? "",
                        r.ASNName ?? "",
                        r.RevIP ?? ""
                    );
                }
            }

        }

        private void ShowMapFromGrid(DataGridView grid, int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= grid.Rows.Count)
                return;

            var row = grid.Rows[rowIndex];

            if (row.Cells["Lat"].Value == null || row.Cells["Lon"].Value == null)
                return;

            if (!double.TryParse(row.Cells["Lat"].Value.ToString(), out double lat))
                return;
            if (!double.TryParse(row.Cells["Lon"].Value.ToString(), out double lon))
                return;

            // Lấy URL map (dùng OSM để tránh API key)
            string url = DNS_FUNCTION.GetOSMMapUrl(lat, lon);

            // Mở form hiển thị map
            Map form = new Map(url);
            form.Show();
        }
        private void ARecorddataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ShowMapFromGrid(ARecorddataGridView, e.RowIndex);
        }
        private void AAAARecorddataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ShowMapFromGrid(AAAARecorddataGridView, e.RowIndex);
        }

        private void AAAARecorddataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void AppendBasicInfo()
        {
            DomainNameLabel.Text = $"Domain Name: {DNS_FUNCTION.domainName}";
            TotalOfARecordLabel.Text = $"Total Of A Records: {ARecorddataGridView.Rows.Count - 1}";
            TotalOfAAAARecordLabel.Text = $"Total Of AAAA Records: {AAAARecorddataGridView.Rows.Count - 1}";
            TotalOfNSRecordLabel.Text = $"Total Of NS Records: {NSRecordsDataGridView.Rows.Count - 1}";
            TotalOfMXRecordLabel.Text = $"Total Of MX Records: {MXRecordsDataGridView.Rows.Count - 1}";
            TotalOfTXTRecordLabel.Text = $"Total Of TXT Records: {TXTRecordsDataGridView.Rows.Count - 1}";
            DATABASE.InsertBasicInformation(currentIDTT, DNS_FUNCTION.domainName, ARecorddataGridView.Rows.Count - 1, AAAARecorddataGridView.Rows.Count - 1, MXRecordsDataGridView.Rows.Count - 1, TXTRecordsDataGridView.Rows.Count - 1, NSRecordsDataGridView.Rows.Count - 1);

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private async Task appendWhoIsResult()
        {
            try
            {
                string host = NormalizeHostname(DNS_FUNCTION.domainName);
                if (string.IsNullOrWhiteSpace(host))
                {
                    WhoIsRichTextBox.Text = "Whois error: invalid host.";
                    return;
                }
                WhoIsRichTextBox.Text = await WhoisClient.QueryFullWhoisAsync(host);
                DATABASE.InsertAdditionalInfo(currentIDTT, "WhoIs", WhoIsRichTextBox.Text);
            }
            catch (Exception ex)
            {
                WhoIsRichTextBox.Text = "Whois error: " + ex.Message;
                try { DATABASE.InsertAdditionalInfo(currentIDTT, "WhoIs", "Error: " + ex.Message); } catch { }
            }
        }
    }
}
