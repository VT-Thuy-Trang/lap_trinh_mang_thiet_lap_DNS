using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;

namespace prj_cuoiky_ltm
{
    public partial class ForgetPassword : Form
    {
        public ForgetPassword()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private bool checkEmail(string mail)
        {
            try
            {
                MailAddress m = new MailAddress(mail);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private bool checkExistUser(string username, string email)
        {
            return DATABASE.checkEmail(email);
        }

        private void ChangePassButton_Click(object sender, EventArgs e)
        {
            if (checkEmail(CPEmailTextBox.Text))
            {
                if (CPNewPassTextBox.Text.Equals(CPCheckPassTextBox.Text))
                {
                    if (checkExistUser(CPUsernameTextBox.Text, CPEmailTextBox.Text))
                    {
                       if( DATABASE.updatePass(CPUsernameTextBox.Text, CPNewPassTextBox.Text))
                        {
                            MessageBox.Show("Update successfull!");
                        }
                        else
                        {
                            MessageBox.Show("Update fail!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Incorrect information!");
                    }
                }
                else
                {
                    MessageBox.Show("Password does not meet!");
                }
            } else
            {
                MessageBox.Show("Email in invalid format!");
            }
        }
    }
}
