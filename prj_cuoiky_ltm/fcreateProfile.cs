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
    public partial class fcreateProfile : Form
    {
        public string profileName { get; set; } = "None";
        public string username { get; set; } = "None";
        public string password { get; set; } = "None";
        public string address { get; set; } = "None";
        public string port { get; set; } = "None";
        public string dns { get; set; } = "None";
        public string protocolType { get; set; } = "None";
        public int setDefault { get; set; } = 0;
        public int setAuto { get; set; } = 0;

        public fcreateProfile()
        {
            InitializeComponent();
            SetDefaultComboBox.Items.Add("Yes");
            SetDefaultComboBox.Items.Add("No");
            SetDefaultComboBox.SelectedItem = "No";

            SetAutoConnectComboBox.Items.Add("Yes");
            SetAutoConnectComboBox.Items.Add("No");
            SetAutoConnectComboBox.SelectedItem = "No";

            SetAuthencationComboBox.Items.Add("Yes");
            SetAuthencationComboBox.Items.Add("No");
            SetAuthencationComboBox.SelectedItem = "No";

            UsernameTextBox.Enabled = false;
            PassTextBox.Enabled = false;


        }

        private void label11_Click(object sender, EventArgs e)
        {
            
        }

        private void createProfileButton_Click(object sender, EventArgs e)
        {
            profileName = ProfileNameTextBox.Text;
            username = UsernameTextBox.Text;
            password = PassTextBox.Text;
            address = AddressTextBox.Text;
            port = PortTextBox.Text;
            dns = DNSTextBox.Text;
            protocolType = ProtocolTyepTextBox.Text;

            if (SetDefaultComboBox.SelectedItem.ToString().Equals("Yes"))
            {
                setDefault = 1;
            }
            else setDefault = 0;

            if (SetAutoConnectComboBox.SelectedItem.ToString().Equals("Yes"))
            {
                setDefault = 1;
            }
            else setDefault = 0;

            this.DialogResult = DialogResult.OK; // báo hiệu form tạo thành công
            this.Close(); // đóng form
        }


        private void SetAuthencationComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(SetAuthencationComboBox.SelectedItem == "Yes")
            {
                UsernameTextBox.Enabled = true;
                PassTextBox.Enabled = true;
            }
        }
    }
}
