namespace prj_cuoiky_ltm
{
    partial class ForgetPassword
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
            CPUsernameTextBox = new TextBox();
            label2 = new Label();
            CPEmailTextBox = new TextBox();
            label3 = new Label();
            CPNewPassTextBox = new TextBox();
            label4 = new Label();
            CPCheckPassTextBox = new TextBox();
            ChangePassButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(230, 96);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 0;
            label1.Text = "Username:";
            // 
            // CPUsernameTextBox
            // 
            CPUsernameTextBox.Location = new Point(230, 131);
            CPUsernameTextBox.Name = "CPUsernameTextBox";
            CPUsernameTextBox.Size = new Size(319, 27);
            CPUsernameTextBox.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(230, 168);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 0;
            label2.Text = "Email:";
            // 
            // CPEmailTextBox
            // 
            CPEmailTextBox.Location = new Point(230, 203);
            CPEmailTextBox.Name = "CPEmailTextBox";
            CPEmailTextBox.Size = new Size(319, 27);
            CPEmailTextBox.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(230, 250);
            label3.Name = "label3";
            label3.Size = new Size(109, 20);
            label3.TabIndex = 0;
            label3.Text = "New password:";
            // 
            // CPNewPassTextBox
            // 
            CPNewPassTextBox.Location = new Point(230, 285);
            CPNewPassTextBox.Name = "CPNewPassTextBox";
            CPNewPassTextBox.Size = new Size(319, 27);
            CPNewPassTextBox.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(230, 335);
            label4.Name = "label4";
            label4.Size = new Size(185, 20);
            label4.TabIndex = 0;
            label4.Text = "Enter new password again:";
            // 
            // CPCheckPassTextBox
            // 
            CPCheckPassTextBox.Location = new Point(230, 370);
            CPCheckPassTextBox.Name = "CPCheckPassTextBox";
            CPCheckPassTextBox.Size = new Size(319, 27);
            CPCheckPassTextBox.TabIndex = 1;
            // 
            // ChangePassButton
            // 
            ChangePassButton.Location = new Point(230, 429);
            ChangePassButton.Name = "ChangePassButton";
            ChangePassButton.Size = new Size(319, 60);
            ChangePassButton.TabIndex = 2;
            ChangePassButton.Text = "Change password";
            ChangePassButton.UseVisualStyleBackColor = true;
            ChangePassButton.Click += ChangePassButton_Click;
            // 
            // ForgetPassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(810, 551);
            Controls.Add(ChangePassButton);
            Controls.Add(CPCheckPassTextBox);
            Controls.Add(label4);
            Controls.Add(CPNewPassTextBox);
            Controls.Add(label3);
            Controls.Add(CPEmailTextBox);
            Controls.Add(label2);
            Controls.Add(CPUsernameTextBox);
            Controls.Add(label1);
            Name = "ForgetPassword";
            Text = "ForgetPassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox CPUsernameTextBox;
        private Label label2;
        private TextBox CPEmailTextBox;
        private Label label3;
        private TextBox CPNewPassTextBox;
        private Label label4;
        private TextBox CPCheckPassTextBox;
        private Button ChangePassButton;
    }
}