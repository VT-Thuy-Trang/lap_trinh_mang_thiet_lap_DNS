using System;
using System.Data;
using System.Diagnostics.Metrics;
using System.Net.Http;
using System.Windows.Forms;

namespace prj_cuoiky_ltm
{
    public partial class dasboard : Form
    {
        public string id { get; set; }
        private DataTable _searchHistory;
        public dasboard()
        {
            InitializeComponent();
            this.CenterToScreen();

            // Cấu hình DataGridView
            FreeVPNDataGridView.Columns.Add("IP", "IP");
            FreeVPNDataGridView.Columns.Add("Port", "Port");
            FreeVPNDataGridView.Columns.Add("Country", "Country");
            FreeVPNDataGridView.Columns.Add("Protocol", "Protocol");

            ProfileListDataGridView.Columns.Clear();
            ProfileListDataGridView.Columns.Add("ProfileName", "Profile Name");
            ProfileListDataGridView.Columns.Add("Username", "Username");
            ProfileListDataGridView.Columns.Add("Password", "Password");
            ProfileListDataGridView.Columns.Add("Address", "Address (IP)");
            ProfileListDataGridView.Columns.Add("Port", "Port");
            ProfileListDataGridView.Columns.Add("DNS", "DNS");
            ProfileListDataGridView.Columns.Add("ProtocolType", "Protocol Type");
            ProfileListDataGridView.Columns.Add("AutoConnect", "Auto conenct");
            ProfileListDataGridView.Columns.Add("SetDefault", "Set Default");
            ProfileListDataGridView.Columns.Add("ConnState", "State");

            // Tuỳ chọn: chỉ đọc cho grid Free
            FreeVPNDataGridView.ReadOnly = true;
            ProfileListDataGridView.ReadOnly = true;

            // Cho phép chọn cả hàng
            FreeVPNDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ProfileListDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            SearchHistoryDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Gắn sự kiện nút
            FreeVPNRefreshButton.Click += async (s, e) => await LoadFreeVPNs();
        }

        private async void checkButton_Click_1(object sender, EventArgs e)
        {
            string input = DomainTextBox.Text?.Trim();
            string hostOrIp = DNS_FUNCTION.NormalizeToHostOrIp(input);
            if (string.IsNullOrWhiteSpace(hostOrIp))
            {
                MessageBox.Show("Đầu vào không hợp lệ. Vui lòng nhập domain, URL/URI hoặc địa chỉ IP.");
                return;
            }

            bool exists = await DNS_FUNCTION.IsResolvableAsync(hostOrIp);
            if (!exists)
            {
                MessageBox.Show($"Tên miền/địa chỉ không tồn tại hoặc không thể phân giải DNS: {hostOrIp}");
                return;
            }

            DNS_FUNCTION.domainName = hostOrIp;
            string idDiachi = DATABASE.InsertNewSearchHistory(id, DNS_FUNCTION.domainName, DateTime.Now);
            DetailSearch searchResultForm = new DetailSearch(idDiachi);
            searchResultForm.Show();


            searchResultReload();

            if (CheckSSLTLS.Checked)
            {
                DNS_FUNCTION.SSLcheck = true;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void ChangeButton_Click(object sender, EventArgs e)
        {
            if (DATABASE.updateUserInfor(dasboard.username, EmailTextBox.Text, UsernameTextBox.Text))
            {
                MessageBox.Show("Update successfull!");
                this.Refresh();
                dasboard.username = UsernameTextBox.Text;
            }
            else
                MessageBox.Show("Failed!");
        }

        private void dasboard_Load(object sender, EventArgs e)
        {
            UsernameTextBox.Text = dasboard.username;
            EmailTextBox.Text = DATABASE.GetGmail(dasboard.username);

            DateTime getTime = DATABASE.GetCreatedTime(dasboard.username);

            DateCreateLabel.Text = "Acount created at: " + getTime;

            string id = DATABASE.GetUsernameID(dasboard.username);
            this.id = id;

            AccountIDLabel.Text = "Account ID: " + id;

            LoadFreeVPNs();

            _searchHistory = DATABASE.GetSearchHistory(id);
            SearchHistoryDataGridView.DataSource = _searchHistory;
            SetupSearchSuggestions();
        }

        private void searchResultReload()
        {
            _searchHistory = DATABASE.GetSearchHistory(id);
            SearchHistoryDataGridView.DataSource = _searchHistory;
        }
        private void YourProfileSearchButton_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private async Task LoadFreeVPNs()
        {
            labelStatus.Text = $"Loading list VPN"; // hiển thị ở status thay vì MessageBox
            try
            {
                FreeVPNDataGridView.Rows.Clear();
                FreeVPNDataGridView.Refresh();

                using (HttpClient client = new HttpClient())
                {
                    // Timeout 5 giây để tránh chờ quá lâu
                    client.Timeout = TimeSpan.FromSeconds(5);
                    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

                    string[] sources =
                    {
                "https://api.proxyscrape.com/v2/?request=getproxies&protocol=http&timeout=1000&country=all&simplified=true"
            };

                    string response = string.Empty;

                    // Thử lần lượt các nguồn
                    foreach (var url in sources)
                    {
                        try
                        {
                            response = await client.GetStringAsync(url);
                            if (!string.IsNullOrWhiteSpace(response))
                                break;
                        }
                        catch
                        {
                            // thử nguồn kế tiếp nếu lỗi
                            continue;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(response))
                    {
                        MessageBox.Show("Không nhận được dữ liệu từ bất kỳ nguồn nào.");
                        return;
                    }

                    // Xử lý dữ liệu
                    var lines = response.Split('\n');
                    int count = 0;

                    // Dùng Invoke để thêm dữ liệu nhanh mà không block UI
                    await Task.Run(() =>
                    {

                        foreach (string line in lines)
                        {
                            var trimmed = line.Trim();
                            if (string.IsNullOrEmpty(trimmed)) continue;

                            var parts = trimmed.Split(':');
                            if (parts.Length == 2)
                            {
                                this.Invoke(new Action(() =>
                                {
                                    FreeVPNDataGridView.Rows.Add(parts[0], parts[1], "Unknown", "HTTP");
                                }));
                                if (count > 20) break;
                                count++;
                            }
                        }
                    });

                    labelStatus.Text = $"Đã tải {count} proxy miễn phí."; // hiển thị ở status thay vì MessageBox
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách VPN: " + ex.Message);
            }
        }

        private void FreeVPNAddButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (FreeVPNDataGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Hãy chọn một dòng từ danh sách VPN miễn phí.");
                    return;
                }

                foreach (DataGridViewRow row in FreeVPNDataGridView.SelectedRows)
                {
                    if (row.IsNewRow) continue;

                    string ip = row.Cells["IP"].Value?.ToString() ?? "None";
                    string port = row.Cells["Port"].Value?.ToString() ?? "None";

                    string protocol = row.Cells["Protocol"].Value?.ToString() ?? "None";

                    // Kiểm tra trùng IP trong danh sách Used
                    bool exists = ProfileListDataGridView.Rows
                        .Cast<DataGridViewRow>()
                        .Any(r => !r.IsNewRow && (r.Cells["Address"].Value?.ToString() == ip));

                    if (exists)
                        continue; // bỏ qua nếu đã có

                    using (fcreateProfile formA = new fcreateProfile())
                    {
                        // Gán sẵn dữ liệu từ hàng được chọn
                        formA.address = ip;
                        formA.port = port;
                        formA.protocolType = protocol;

                        // (tuỳ chọn) hiển thị sẵn trong textbox:
                        formA.Load += (s, ev) =>
                        {
                            formA.AddressTextBox.Text = ip;
                            formA.PortTextBox.Text = port;
                            formA.ProtocolTyepTextBox.Text = protocol;
                        };

                        // Mở form tạo profile dạng dialog (chờ người dùng nhấn OK)
                        if (formA.ShowDialog() == DialogResult.OK)
                        {
                            // Lấy dữ liệu đã nhập
                            string name = formA.profileName;
                            string user = formA.username;
                            string pass = formA.password;
                            string addr = formA.address;
                            string portTmp = formA.port;
                            string dns = formA.dns;
                            string proto = formA.protocolType;
                            int def = formA.setDefault;
                            int auto = formA.setAuto;

                            // Kiểm tra trùng IP trong danh sách Used
                            bool existsProfileName = ProfileListDataGridView.Rows
                                .Cast<DataGridViewRow>()
                                .Any(r => !r.IsNewRow && (r.Cells["ProfileName"].Value?.ToString() == name));

                            if (existsProfileName)
                            {
                                MessageBox.Show("Profile name existed!");
                                continue; // bỏ qua nếu đã có

                            }
                            if (name != "None")
                            {
                                ProfileListDataGridView.Rows.Add(
                                    name, user, pass, addr, portTmp, dns, proto, auto, def, "Disconnected"
                                );
                                MessageBox.Show("Đã thêm vào danh sách VPN đang dùng.");
                            }
                        }
                    }

                }
            }
            catch (Exception b)
            {
                MessageBox.Show("err" + b.Message);
            }


        }

        private void FreeVPNDataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                FreeVPNAddButton_Click(sender, e);
        }

        private void RemoveProfileButton_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in ProfileListDataGridView.SelectedRows)
            {
                if (!row.IsNewRow)
                    ProfileListDataGridView.Rows.Remove(row);
            }
            refreshDetailProfile();
        }

        private void ProfileListRefreshButton_Click(object sender, EventArgs e)
        {
            this.Refresh();
        }

        private void ProfileListCreate_Click(object sender, EventArgs e)
        {
            using (fcreateProfile formA = new fcreateProfile())
            {
                // Mở form tạo profile dạng dialog (chờ người dùng nhấn OK)
                if (formA.ShowDialog() == DialogResult.OK)
                {
                    // Lấy dữ liệu đã nhập
                    string name = formA.profileName;
                    string user = formA.username;
                    string pass = formA.password;
                    string addr = formA.address;
                    string portTmp = formA.port;
                    string dns = formA.dns;
                    string proto = formA.protocolType;
                    int def = formA.setDefault;
                    int auto = formA.setAuto;

                    // Kiểm tra trùng IP trong danh sách Used
                    bool existsProfileName = ProfileListDataGridView.Rows
                        .Cast<DataGridViewRow>()
                        .Any(r => !r.IsNewRow && (r.Cells["ProfileName"].Value?.ToString() == name));

                    if (existsProfileName)
                    {
                        MessageBox.Show("Profile name existed!");
                        return; // bỏ qua nếu đã có

                    }

                    if (name != "None")
                    {
                        ProfileListDataGridView.Rows.Add(
                            name, user, pass, addr, portTmp, dns, proto, auto, def, "Disconnected"
                        );
                    }
                    else MessageBox.Show("Profile name is missing or invalid!");
                }
            }
        }

        private void ProfileListDataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = ProfileListDataGridView.SelectedRows[0];

            PRFAddressTextBox.Text = row.Cells["Address"].Value?.ToString() ?? "None";
            string init = "PROFILE NAME: ";
            DetailProfileGroupBox.Text = init + row.Cells["ProfileName"].Value?.ToString() ?? "None"; ;
            PRFUsernameTextBox.Text = row.Cells["Username"].Value?.ToString() ?? "None";
            PRFPasswordTextBox.Text = row.Cells["Password"].Value?.ToString() ?? "None";
            PRFPortTextBox.Text = row.Cells["Port"].Value?.ToString() ?? "None";
            PRFDnsTextBox.Text = row.Cells["DNS"].Value?.ToString() ?? "None";
            PRFPrtocolTextBox.Text = row.Cells["ProtocolType"].Value?.ToString() ?? "None";
        }

        private void refreshDetailProfile()
        {
            PRFAddressTextBox.Text = "";
            string init = "PROFILE NAME: ";
            DetailProfileGroupBox.Text = init;
            PRFUsernameTextBox.Text = "";
            PRFPasswordTextBox.Text = "";
            PRFPortTextBox.Text = "";
            PRFDnsTextBox.Text = "";
            PRFPrtocolTextBox.Text = "";
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (DetailProfileGroupBox.Text != "PROFILE NAME: ")
            {
                TestConnectLabel.Text = "CONNECT STATE: CHECKING!";
                if (await DNS_FUNCTION.TestVPNConnection(PRFAddressTextBox.Text, PRFPortTextBox.Text, PRFPrtocolTextBox.Text))
                {
                    TestConnectLabel.Text = "CONNECT STATE: SUCCESSFULL!";
                }
                else TestConnectLabel.Text = "CONNECT STATE: FAILED!";
            }

            TestExampleAsync();
        }

        private async Task TestExampleAsync()
        {
            bool ok = await TestVPNConnectionAsync("185.193.31.127", "80", "http");
            MessageBox.Show(ok ? "VPN hoạt động!" : "Không thể kết nối VPN.");
        }

        private async Task<bool> TestVPNConnectionAsync(string ip, string port, string protocol = "http")
        {
            try
            {
                var proxy = new System.Net.WebProxy($"{protocol}://{ip}:{port}", true);
                var handler = new HttpClientHandler
                {
                    Proxy = proxy,
                    UseProxy = true,
                };

                using (var client = new HttpClient(handler))
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    var response = await client.GetAsync("https://www.google.com/generate_204");
                    return response.IsSuccessStatusCode;
                }
            }
            catch
            {
                return false;
            }
        }

        private void SearchHistoryPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AccountIDLabel_Click(object sender, EventArgs e)
        {

        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string keyword = HistorySearchTextBox.Text.Trim().ToLower();

            if (_searchHistory == null || _searchHistory.Rows.Count == 0)
                return;

            DataView dv = new DataView(_searchHistory);

            // Không dùng UPPER hay TO_CHAR ở đây
            dv.RowFilter = $"CONVERT(TenMien, 'System.String') LIKE '%{keyword}%' OR " +
                           $"CONVERT(ThoiGian, 'System.String') LIKE '%{keyword}%'";

            SearchHistoryDataGridView.DataSource = dv;
        }

        private void SetupSearchSuggestions()
        {
            // Tạo danh sách tất cả domain + thời gian dạng chuỗi
            AutoCompleteStringCollection suggestions = new AutoCompleteStringCollection();

            if (_searchHistory != null)
            {
                foreach (DataRow row in _searchHistory.Rows)
                {
                    string domain = row["TenMien"]?.ToString();
                    string time = Convert.ToDateTime(row["ThoiGian"]).ToString("yyyy-MM-dd HH:mm:ss");
                    if (!string.IsNullOrWhiteSpace(domain))
                        suggestions.Add(domain);
                    if (!string.IsNullOrWhiteSpace(time))
                        suggestions.Add(time);
                }
            }

            HistorySearchTextBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            HistorySearchTextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
            HistorySearchTextBox.AutoCompleteCustomSource = suggestions;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void SearchHistoryDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Tránh click vào header hoặc vùng không hợp lệ
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // Lấy dòng được click
            DataGridViewRow row = SearchHistoryDataGridView.Rows[e.RowIndex];

            // Lấy giá trị iddiachi từ DataGridView (đã DataBind bằng DataTable)
            string idDiachi = row.Cells["iddiachi"].Value?.ToString();

            if (string.IsNullOrEmpty(idDiachi))
            {
                MessageBox.Show("Không lấy được ID Địa Chỉ.");
                return;
            }

            // Mở form detail và truyền idDiachi
            historyDetail temp = new historyDetail(idDiachi);
            temp.Show();

        }
    }
}
