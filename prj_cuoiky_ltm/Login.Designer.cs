namespace prj_cuoiky_ltm
{
    partial class Login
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
            label1 = new Label();
            LoginUsernameTextBox = new TextBox();
            label2 = new Label();
            LoginPasswordTextBox = new TextBox();
            LoginButton = new Button();
            RegisterLabel = new Label();
            ForgetPasswordLabel = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(198, 121);
            label1.Name = "label1";
            label1.Size = new Size(86, 20);
            label1.TabIndex = 0;
            label1.Text = "User name: ";
            // 
            // LoginUsernameTextBox
            // 
            LoginUsernameTextBox.Location = new Point(198, 158);
            LoginUsernameTextBox.Name = "LoginUsernameTextBox";
            LoginUsernameTextBox.Size = new Size(359, 27);
            LoginUsernameTextBox.TabIndex = 0;
            LoginUsernameTextBox.Text = "testUser1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(198, 209);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 1;
            label2.Text = "Password:";
            // 
            // LoginPasswordTextBox
            // 
            LoginPasswordTextBox.Location = new Point(198, 246);
            LoginPasswordTextBox.Name = "LoginPasswordTextBox";
            LoginPasswordTextBox.Size = new Size(359, 27);
            LoginPasswordTextBox.TabIndex = 1;
            LoginPasswordTextBox.Text = "123";
            LoginPasswordTextBox.PasswordChar = '*';
            // 
            // LoginButton
            // 
            LoginButton.Location = new Point(198, 300);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(359, 48);
            LoginButton.TabIndex = 3;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // RegisterLabel
            // 
            RegisterLabel.AutoSize = true;
            RegisterLabel.BorderStyle = BorderStyle.FixedSingle;
            RegisterLabel.Cursor = Cursors.Hand;
            RegisterLabel.Location = new Point(494, 376);
            RegisterLabel.Name = "RegisterLabel";
            RegisterLabel.Size = new Size(65, 22);
            RegisterLabel.TabIndex = 4;
            RegisterLabel.Text = "Register";
            RegisterLabel.Click += RegisterLabel_Click;
            // 
            // ForgetPasswordLabel
            // 
            ForgetPasswordLabel.AutoSize = true;
            ForgetPasswordLabel.BorderStyle = BorderStyle.FixedSingle;
            ForgetPasswordLabel.Cursor = Cursors.Hand;
            ForgetPasswordLabel.Location = new Point(198, 376);
            ForgetPasswordLabel.Name = "ForgetPasswordLabel";
            ForgetPasswordLabel.Size = new Size(121, 22);
            ForgetPasswordLabel.TabIndex = 5;
            ForgetPasswordLabel.Text = "Forget password";
            ForgetPasswordLabel.Click += ForgetPasswordLabel_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ForgetPasswordLabel);
            Controls.Add(RegisterLabel);
            Controls.Add(LoginButton);
            Controls.Add(LoginPasswordTextBox);
            Controls.Add(label2);
            Controls.Add(LoginUsernameTextBox);
            Controls.Add(label1);
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox LoginUsernameTextBox;
        private Label label2;
        private TextBox LoginPasswordTextBox;
        private Button LoginButton;
        private Label RegisterLabel;
        private Label ForgetPasswordLabel;
    }
}