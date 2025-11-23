namespace prj_cuoiky_ltm
{
    partial class ConnectDB
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            HostTextBox = new TextBox();
            connectButton = new Button();
            label1 = new Label();
            portTextBox = new TextBox();
            label2 = new Label();
            SIDTextBox = new TextBox();
            label3 = new Label();
            usernameTextBox = new TextBox();
            label4 = new Label();
            passwordTextBox = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // HostTextBox
            // 
            HostTextBox.Location = new Point(179, 126);
            HostTextBox.Name = "HostTextBox";
            HostTextBox.Size = new Size(439, 27);
            HostTextBox.TabIndex = 0;
            HostTextBox.Text = "localhost";
            // 
            // connectButton
            // 
            connectButton.Location = new Point(179, 555);
            connectButton.Name = "connectButton";
            connectButton.Size = new Size(439, 56);
            connectButton.TabIndex = 1;
            connectButton.Text = "Connect";
            connectButton.UseVisualStyleBackColor = true;
            connectButton.Click += connectButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(179, 103);
            label1.Name = "label1";
            label1.Size = new Size(43, 20);
            label1.TabIndex = 2;
            label1.Text = "Host:";
            // 
            // portTextBox
            // 
            portTextBox.Location = new Point(179, 229);
            portTextBox.Name = "portTextBox";
            portTextBox.Size = new Size(439, 27);
            portTextBox.TabIndex = 0;
            portTextBox.Text = "1521";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(179, 206);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 2;
            label2.Text = "Port:";
            // 
            // SIDTextBox
            // 
            SIDTextBox.Location = new Point(179, 318);
            SIDTextBox.Name = "SIDTextBox";
            SIDTextBox.Size = new Size(439, 27);
            SIDTextBox.TabIndex = 0;
            SIDTextBox.Text = "FREEPDB1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(179, 295);
            label3.Name = "label3";
            label3.Size = new Size(35, 20);
            label3.TabIndex = 2;
            label3.Text = "SID:";
            // 
            // usernameTextBox
            // 
            usernameTextBox.Location = new Point(179, 419);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(439, 27);
            usernameTextBox.TabIndex = 0;
            usernameTextBox.Text = "LTM_DNS_PRJ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(179, 396);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 2;
            label4.Text = "Username:";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(179, 497);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(439, 27);
            passwordTextBox.TabIndex = 0;
            passwordTextBox.Text = "123";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(179, 474);
            label5.Name = "label5";
            label5.Size = new Size(73, 20);
            label5.TabIndex = 2;
            label5.Text = "Password:";
            // 
            // ConnectDB
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 687);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(passwordTextBox);
            Controls.Add(usernameTextBox);
            Controls.Add(label1);
            Controls.Add(SIDTextBox);
            Controls.Add(connectButton);
            Controls.Add(portTextBox);
            Controls.Add(HostTextBox);
            Name = "ConnectDB";
            Text = "ConnectDB";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox HostTextBox;
        private Button connectButton;
        private Label label1;
        private TextBox portTextBox;
        private Label label2;
        private TextBox SIDTextBox;
        private Label label3;
        private TextBox usernameTextBox;
        private Label label4;
        private TextBox passwordTextBox;
        private Label label5;
    }
}