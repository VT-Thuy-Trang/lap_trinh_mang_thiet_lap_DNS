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
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace prj_cuoiky_ltm
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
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
        private void RegisterButton_Click(object sender, EventArgs e)
        {
            if (!DATABASE.checkUsername(RegisterUsernameTextBox.Text))
            {
                if (checkEmail(RegisterEmailTextBox.Text))
                {
                    if (DATABASE.InsertNewUs(RegisterUsernameTextBox.Text, RegisterPasswordTextBox.Text, RegisterEmailTextBox.Text))
                        MessageBox.Show("Create new user successfull");
                    else
                        MessageBox.Show("Fail!");
                }
            }
            else
            {
                MessageBox.Show("Username existed!");
            }
        }
    }
}
