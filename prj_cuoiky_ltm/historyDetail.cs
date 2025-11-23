using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prj_cuoiky_ltm
{
    public partial class historyDetail : Form
    {
        private string currentIDDiaChi;
        private string currentIDTT;
        public historyDetail()
        {
            InitializeComponent();
            ARecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AAAARecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MXRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            NSRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            TXTRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SubdomainDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.DoubleBuffered = true;
        }

        public historyDetail(string idDiaChi, string IDTT = "")
        {
            InitializeComponent();
            ARecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AAAARecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MXRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            NSRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            TXTRecordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SubdomainDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.DoubleBuffered = true;
            currentIDDiaChi = idDiaChi;
            currentIDTT = IDTT;
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void HistoryDetailPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void historyDetail_Load(object sender, EventArgs e)
        {
            currentIDTT = DATABASE.GetIDTT(currentIDDiaChi);
            ARecordsDataGridView.DataSource = DATABASE.GetA_Record(currentIDTT);
            AAAARecordsDataGridView.DataSource = DATABASE.GetAAAA_Record(currentIDTT);
            MXRecordsDataGridView.DataSource = DATABASE.GetMXRecord(currentIDTT);
            NSRecordsDataGridView.DataSource = DATABASE.GetNSRecord(currentIDTT);
            TXTRecordsDataGridView.DataSource = DATABASE.GetTXTRecord(currentIDTT);
            SubdomainDataGridView.DataSource = DATABASE.GetSubdomain(currentIDTT);

            FrameworkRichTextBox.Text = DATABASE.GetFrameworkAdditionalInfo(currentIDTT);
            FirewallRichTextBox.Text = DATABASE.GetFirewallAdditionalInfo(currentIDTT);
            WhoisRichTextBox.Text = DATABASE.GetWhoIsAdditionalInfo(currentIDTT);
            LoadBasicInformation(currentIDTT);
        }

        private void LoadBasicInformation(string idThongTin)
        {
            DataTable dt = DATABASE.GetBasicInformation(idThongTin);

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin.");
                return;
            }

            DataRow row = dt.Rows[0];

            // Gán giá trị vào label
            DomainNameLabel.Text = "Domain Name: " + row["domain_name"]?.ToString();
            ARecordLabel.Text = "Total Of A Records: " + row["totalarecord"]?.ToString();
            AAAARecordLabel.Text = "Total Of AAAA Records: " + row["totalaaaarecord"]?.ToString();
            MXRecordLabel.Text = "Total Of MX Records: " + row["totalmxrecord"]?.ToString();
            NSRecordLabel.Text = "Total Of NS Records: " + row["totalnsrecord"]?.ToString();
            TXTRecordLabel.Text = "Total Of TXT Records: " + row["totaltxtrecord"]?.ToString();
        }

    }
}
