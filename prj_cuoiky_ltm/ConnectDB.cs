using Oracle.ManagedDataAccess.Client;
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
    public partial class ConnectDB : Form
    {
        OracleConnection conn;
        public ConnectDB()
        {
            InitializeComponent();
            this.CenterToScreen();
        }
        private void connectButton_Click(object sender, EventArgs e)
        {
            DATABASE.setDB(HostTextBox.Text, portTextBox.Text, SIDTextBox.Text, usernameTextBox.Text, passwordTextBox.Text);
            conn = DATABASE.get_connet();

            if(conn.State == ConnectionState.Open)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Kết nối thất bại");
            }
        }
    }
}
