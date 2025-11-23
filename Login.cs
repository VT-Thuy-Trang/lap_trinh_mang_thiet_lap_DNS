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
    public partial class Login : Form
    {

        public Login()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private bool loginAtempt(string username, string password)
        {
            return DATABASE.checkUsername(username) && DATABASE.checkPassword(password, username);
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (loginAtempt(LoginUsernameTextBox.Text, LoginPasswordTextBox.Text))
            {
                this.DialogResult = DialogResult.OK;
                
                this.Close();

                dasboard.username = LoginUsernameTextBox.Text;
            }
            else
            {
                MessageBox.Show("Fail");
            }

        }

        private void RegisterLabel_Click(object sender, EventArgs e)
        {
            Register temp = new Register();

            temp.Show();
        }

        private void ForgetPasswordLabel_Click(object sender, EventArgs e)
        {
            ForgetPassword temp = new ForgetPassword();
            temp.Show();
        }
    }
}
