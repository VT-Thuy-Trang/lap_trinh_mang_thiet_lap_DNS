namespace prj_cuoiky_ltm
{
    partial class Register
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
            RegisterUsernameTextBox = new TextBox();
            label2 = new Label();
            RegisterPasswordTextBox = new TextBox();
            label3 = new Label();
            RegisterEmailTextBox = new TextBox();
            RegisterButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(171, 127);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 0;
            label1.Text = "Username:";
            // 
            // RegisterUsernameTextBox
            // 
            RegisterUsernameTextBox.Location = new Point(171, 150);
            RegisterUsernameTextBox.Name = "RegisterUsernameTextBox";
            RegisterUsernameTextBox.Size = new Size(295, 27);
            RegisterUsernameTextBox.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(171, 192);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 0;
            label2.Text = "Password:";
            // 
            // RegisterPasswordTextBox
            // 
            RegisterPasswordTextBox.Location = new Point(171, 215);
            RegisterPasswordTextBox.Name = "RegisterPasswordTextBox";
            RegisterPasswordTextBox.Size = new Size(295, 27);
            RegisterPasswordTextBox.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(171, 254);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 0;
            label3.Text = "Email:";
            // 
            // RegisterEmailTextBox
            // 
            RegisterEmailTextBox.Location = new Point(172, 277);
            RegisterEmailTextBox.Name = "RegisterEmailTextBox";
            RegisterEmailTextBox.Size = new Size(295, 27);
            RegisterEmailTextBox.TabIndex = 1;
            // 
            // RegisterButton
            // 
            RegisterButton.Location = new Point(171, 344);
            RegisterButton.Name = "RegisterButton";
            RegisterButton.Size = new Size(295, 32);
            RegisterButton.TabIndex = 2;
            RegisterButton.Text = "Register";
            RegisterButton.UseVisualStyleBackColor = true;
            RegisterButton.Click += RegisterButton_Click;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(668, 450);
            Controls.Add(RegisterButton);
            Controls.Add(RegisterEmailTextBox);
            Controls.Add(RegisterPasswordTextBox);
            Controls.Add(label3);
            Controls.Add(RegisterUsernameTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Register";
            Text = "Register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox RegisterUsernameTextBox;
        private Label label2;
        private TextBox RegisterPasswordTextBox;
        private Label label3;
        private TextBox RegisterEmailTextBox;
        private Button RegisterButton;
    }
}