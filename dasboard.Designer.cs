namespace prj_cuoiky_ltm
{
    partial class dasboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TabPane = new TabControl();
            FindTabPane = new TabPage();
            CheckSSLTLS = new CheckBox();
            label1 = new Label();
            checkButton = new Button();
            DomainTextBox = new TextBox();
            UserInfotabPane = new TabPage();
            splitContainer1 = new SplitContainer();
            UserInfoPanel = new Panel();
            ChangeButton = new Button();
            AccountIDLabel = new Label();
            DateCreateLabel = new Label();
            label6 = new Label();
            label4 = new Label();
            EmailTextBox = new TextBox();
            UsernameTextBox = new TextBox();
            label2 = new Label();
            SearchHistoryPanel = new Panel();
            label17 = new Label();
            richTextBox1 = new RichTextBox();
            HistorySearchTextBox = new TextBox();
            SearchButton = new Button();
            SearchHistoryDataGridView = new DataGridView();
            label3 = new Label();
            tabPage1 = new TabPage();
            splitContainer2 = new SplitContainer();
            panel1 = new Panel();
            labelStatus = new Label();
            ProfileListCreate = new Button();
            ProfileListRefreshButton = new Button();
            FreeVPNRefreshButton = new Button();
            RemoveProfileButton = new Button();
            FreeVPNAddButton = new Button();
            FreeVPNSearchButton = new Button();
            YourProfileSearchButton = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label5 = new Label();
            FreeVPNDataGridView = new DataGridView();
            ProfileListDataGridView = new DataGridView();
            panel2 = new Panel();
            DefaultConnectGroupBox = new GroupBox();
            AutoConnectComboBox = new ComboBox();
            label19 = new Label();
            DEFAddressLabel = new Label();
            DEFProfileNameLabel = new Label();
            label16 = new Label();
            DetailProfileGroupBox = new GroupBox();
            PRFDefaultButton = new Button();
            PRFConnectButton = new Button();
            button2 = new Button();
            PRFUpdateProfilebutton = new Button();
            label13 = new Label();
            TestConnectLabel = new Label();
            label12 = new Label();
            label15 = new Label();
            label14 = new Label();
            label11 = new Label();
            label10 = new Label();
            PRFPrtocolTextBox = new TextBox();
            PRFPasswordTextBox = new TextBox();
            PRFUsernameTextBox = new TextBox();
            PRFDnsTextBox = new TextBox();
            PRFPortTextBox = new TextBox();
            PRFAddressTextBox = new TextBox();
            label7 = new Label();
            TabPane.SuspendLayout();
            FindTabPane.SuspendLayout();
            UserInfotabPane.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            UserInfoPanel.SuspendLayout();
            SearchHistoryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SearchHistoryDataGridView).BeginInit();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FreeVPNDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ProfileListDataGridView).BeginInit();
            panel2.SuspendLayout();
            DefaultConnectGroupBox.SuspendLayout();
            DetailProfileGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // TabPane
            // 
            TabPane.Controls.Add(FindTabPane);
            TabPane.Controls.Add(UserInfotabPane);
            TabPane.Controls.Add(tabPage1);
            TabPane.Location = new Point(0, 12);
            TabPane.Name = "TabPane";
            TabPane.SelectedIndex = 0;
            TabPane.Size = new Size(1089, 751);
            TabPane.TabIndex = 0;
            // 
            // FindTabPane
            // 
            FindTabPane.Controls.Add(CheckSSLTLS);
            FindTabPane.Controls.Add(label1);
            FindTabPane.Controls.Add(checkButton);
            FindTabPane.Controls.Add(DomainTextBox);
            FindTabPane.Location = new Point(4, 29);
            FindTabPane.Name = "FindTabPane";
            FindTabPane.Padding = new Padding(3);
            FindTabPane.Size = new Size(1081, 718);
            FindTabPane.TabIndex = 0;
            FindTabPane.Text = "Find";
            FindTabPane.UseVisualStyleBackColor = true;
            // 
            // CheckSSLTLS
            // 
            CheckSSLTLS.AutoSize = true;
            CheckSSLTLS.Location = new Point(767, 275);
            CheckSSLTLS.Name = "CheckSSLTLS";
            CheckSSLTLS.Size = new Size(111, 24);
            CheckSSLTLS.TabIndex = 7;
            CheckSSLTLS.Text = "Use SSL/TLS";
            CheckSSLTLS.UseVisualStyleBackColor = true;
            CheckSSLTLS.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(229, 275);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 6;
            label1.Text = "Domain name:";
            // 
            // checkButton
            // 
            checkButton.Location = new Point(341, 362);
            checkButton.Name = "checkButton";
            checkButton.Size = new Size(410, 48);
            checkButton.TabIndex = 5;
            checkButton.Text = "Check";
            checkButton.UseVisualStyleBackColor = true;
            checkButton.Click += checkButton_Click_1;
            // 
            // DomainTextBox
            // 
            DomainTextBox.Location = new Point(341, 272);
            DomainTextBox.Name = "DomainTextBox";
            DomainTextBox.Size = new Size(410, 27);
            DomainTextBox.TabIndex = 4;
            // 
            // UserInfotabPane
            // 
            UserInfotabPane.Controls.Add(splitContainer1);
            UserInfotabPane.Location = new Point(4, 29);
            UserInfotabPane.Name = "UserInfotabPane";
            UserInfotabPane.Padding = new Padding(3);
            UserInfotabPane.Size = new Size(1081, 718);
            UserInfotabPane.TabIndex = 1;
            UserInfotabPane.Text = "User info";
            UserInfotabPane.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(UserInfoPanel);
            splitContainer1.Panel1.Controls.Add(label2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(SearchHistoryPanel);
            splitContainer1.Panel2.Controls.Add(label3);
            splitContainer1.Size = new Size(1078, 715);
            splitContainer1.SplitterDistance = 468;
            splitContainer1.TabIndex = 1;
            // 
            // UserInfoPanel
            // 
            UserInfoPanel.Controls.Add(ChangeButton);
            UserInfoPanel.Controls.Add(AccountIDLabel);
            UserInfoPanel.Controls.Add(DateCreateLabel);
            UserInfoPanel.Controls.Add(label6);
            UserInfoPanel.Controls.Add(label4);
            UserInfoPanel.Controls.Add(EmailTextBox);
            UserInfoPanel.Controls.Add(UsernameTextBox);
            UserInfoPanel.Dock = DockStyle.Fill;
            UserInfoPanel.Location = new Point(0, 76);
            UserInfoPanel.Name = "UserInfoPanel";
            UserInfoPanel.Size = new Size(468, 639);
            UserInfoPanel.TabIndex = 1;
            // 
            // ChangeButton
            // 
            ChangeButton.Location = new Point(39, 258);
            ChangeButton.Name = "ChangeButton";
            ChangeButton.Size = new Size(383, 45);
            ChangeButton.TabIndex = 2;
            ChangeButton.Text = "Change";
            ChangeButton.UseVisualStyleBackColor = true;
            ChangeButton.Click += ChangeButton_Click;
            // 
            // AccountIDLabel
            // 
            AccountIDLabel.AutoSize = true;
            AccountIDLabel.Location = new Point(39, 490);
            AccountIDLabel.Name = "AccountIDLabel";
            AccountIDLabel.Size = new Size(89, 20);
            AccountIDLabel.TabIndex = 1;
            AccountIDLabel.Text = "Account ID: ";
            AccountIDLabel.Click += AccountIDLabel_Click;
            // 
            // DateCreateLabel
            // 
            DateCreateLabel.AutoSize = true;
            DateCreateLabel.Location = new Point(39, 547);
            DateCreateLabel.Name = "DateCreateLabel";
            DateCreateLabel.Size = new Size(134, 20);
            DateCreateLabel.TabIndex = 1;
            DateCreateLabel.Text = "Acount created at: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(39, 168);
            label6.Name = "label6";
            label6.Size = new Size(49, 20);
            label6.TabIndex = 1;
            label6.Text = "Email:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 74);
            label4.Name = "label4";
            label4.Size = new Size(82, 20);
            label4.TabIndex = 1;
            label4.Text = "User name:";
            // 
            // EmailTextBox
            // 
            EmailTextBox.Location = new Point(39, 191);
            EmailTextBox.Name = "EmailTextBox";
            EmailTextBox.Size = new Size(383, 27);
            EmailTextBox.TabIndex = 0;
            // 
            // UsernameTextBox
            // 
            UsernameTextBox.Location = new Point(39, 97);
            UsernameTextBox.Name = "UsernameTextBox";
            UsernameTextBox.Size = new Size(383, 27);
            UsernameTextBox.TabIndex = 0;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Top;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(468, 76);
            label2.TabIndex = 0;
            label2.Text = "USER INFORMATION";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SearchHistoryPanel
            // 
            SearchHistoryPanel.Controls.Add(label17);
            SearchHistoryPanel.Controls.Add(richTextBox1);
            SearchHistoryPanel.Controls.Add(HistorySearchTextBox);
            SearchHistoryPanel.Controls.Add(SearchButton);
            SearchHistoryPanel.Controls.Add(SearchHistoryDataGridView);
            SearchHistoryPanel.Dock = DockStyle.Fill;
            SearchHistoryPanel.Location = new Point(0, 76);
            SearchHistoryPanel.Name = "SearchHistoryPanel";
            SearchHistoryPanel.Size = new Size(606, 639);
            SearchHistoryPanel.TabIndex = 1;
            SearchHistoryPanel.Paint += SearchHistoryPanel_Paint;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(20, 364);
            label17.Name = "label17";
            label17.Size = new Size(146, 20);
            label17.TabIndex = 4;
            label17.Text = "Detail search history:";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(20, 387);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(573, 224);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = "";
            // 
            // HistorySearchTextBox
            // 
            HistorySearchTextBox.Location = new Point(340, 34);
            HistorySearchTextBox.Name = "HistorySearchTextBox";
            HistorySearchTextBox.Size = new Size(253, 27);
            HistorySearchTextBox.TabIndex = 2;
            // 
            // SearchButton
            // 
            SearchButton.Location = new Point(237, 32);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(97, 31);
            SearchButton.TabIndex = 1;
            SearchButton.Text = "Search";
            SearchButton.UseVisualStyleBackColor = true;
            SearchButton.Click += SearchButton_Click;
            // 
            // SearchHistoryDataGridView
            // 
            SearchHistoryDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            SearchHistoryDataGridView.Location = new Point(20, 69);
            SearchHistoryDataGridView.Name = "SearchHistoryDataGridView";
            SearchHistoryDataGridView.RowHeadersWidth = 51;
            SearchHistoryDataGridView.Size = new Size(573, 234);
            SearchHistoryDataGridView.TabIndex = 0;
            SearchHistoryDataGridView.CellContentClick += SearchHistoryDataGridView_CellContentClick;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Top;
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(606, 76);
            label3.TabIndex = 0;
            label3.Text = "SEARCH HISTORY";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(splitContainer2);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1081, 718);
            tabPage1.TabIndex = 2;
            tabPage1.Text = "Setting";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(3, 3);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(panel1);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(panel2);
            splitContainer2.Size = new Size(1075, 712);
            splitContainer2.SplitterDistance = 513;
            splitContainer2.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(labelStatus);
            panel1.Controls.Add(ProfileListCreate);
            panel1.Controls.Add(ProfileListRefreshButton);
            panel1.Controls.Add(FreeVPNRefreshButton);
            panel1.Controls.Add(RemoveProfileButton);
            panel1.Controls.Add(FreeVPNAddButton);
            panel1.Controls.Add(FreeVPNSearchButton);
            panel1.Controls.Add(YourProfileSearchButton);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(FreeVPNDataGridView);
            panel1.Controls.Add(ProfileListDataGridView);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(513, 712);
            panel1.TabIndex = 0;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(20, 617);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(0, 20);
            labelStatus.TabIndex = 5;
            // 
            // ProfileListCreate
            // 
            ProfileListCreate.Location = new Point(339, 305);
            ProfileListCreate.Name = "ProfileListCreate";
            ProfileListCreate.Size = new Size(72, 30);
            ProfileListCreate.TabIndex = 4;
            ProfileListCreate.Text = "Create";
            ProfileListCreate.UseVisualStyleBackColor = true;
            ProfileListCreate.Click += ProfileListCreate_Click;
            // 
            // ProfileListRefreshButton
            // 
            ProfileListRefreshButton.Location = new Point(261, 305);
            ProfileListRefreshButton.Name = "ProfileListRefreshButton";
            ProfileListRefreshButton.Size = new Size(72, 30);
            ProfileListRefreshButton.TabIndex = 4;
            ProfileListRefreshButton.Text = "Refresh";
            ProfileListRefreshButton.UseVisualStyleBackColor = true;
            ProfileListRefreshButton.Click += ProfileListRefreshButton_Click;
            // 
            // FreeVPNRefreshButton
            // 
            FreeVPNRefreshButton.Location = new Point(339, 617);
            FreeVPNRefreshButton.Name = "FreeVPNRefreshButton";
            FreeVPNRefreshButton.Size = new Size(72, 30);
            FreeVPNRefreshButton.TabIndex = 4;
            FreeVPNRefreshButton.Text = "Refresh";
            FreeVPNRefreshButton.UseVisualStyleBackColor = true;
            // 
            // RemoveProfileButton
            // 
            RemoveProfileButton.Location = new Point(417, 305);
            RemoveProfileButton.Name = "RemoveProfileButton";
            RemoveProfileButton.Size = new Size(72, 30);
            RemoveProfileButton.TabIndex = 4;
            RemoveProfileButton.Text = "Remove";
            RemoveProfileButton.UseVisualStyleBackColor = true;
            RemoveProfileButton.Click += RemoveProfileButton_Click;
            // 
            // FreeVPNAddButton
            // 
            FreeVPNAddButton.Location = new Point(417, 617);
            FreeVPNAddButton.Name = "FreeVPNAddButton";
            FreeVPNAddButton.Size = new Size(72, 30);
            FreeVPNAddButton.TabIndex = 4;
            FreeVPNAddButton.Text = "Add";
            FreeVPNAddButton.UseVisualStyleBackColor = true;
            FreeVPNAddButton.Click += FreeVPNAddButton_Click;
            // 
            // FreeVPNSearchButton
            // 
            FreeVPNSearchButton.Location = new Point(205, 380);
            FreeVPNSearchButton.Name = "FreeVPNSearchButton";
            FreeVPNSearchButton.Size = new Size(72, 30);
            FreeVPNSearchButton.TabIndex = 4;
            FreeVPNSearchButton.Text = "Search";
            FreeVPNSearchButton.UseVisualStyleBackColor = true;
            // 
            // YourProfileSearchButton
            // 
            YourProfileSearchButton.Location = new Point(205, 71);
            YourProfileSearchButton.Name = "YourProfileSearchButton";
            YourProfileSearchButton.Size = new Size(72, 30);
            YourProfileSearchButton.TabIndex = 4;
            YourProfileSearchButton.Text = "Search";
            YourProfileSearchButton.UseVisualStyleBackColor = true;
            YourProfileSearchButton.Click += YourProfileSearchButton_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(283, 71);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(206, 27);
            textBox2.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(283, 383);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(206, 27);
            textBox1.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(20, 393);
            label9.Name = "label9";
            label9.Size = new Size(107, 20);
            label9.TabIndex = 2;
            label9.Text = "FREE VPN LIST:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(20, 81);
            label8.Name = "label8";
            label8.Size = new Size(89, 20);
            label8.TabIndex = 2;
            label8.Text = "Your profile:";
            // 
            // label5
            // 
            label5.Dock = DockStyle.Top;
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(513, 74);
            label5.TabIndex = 1;
            label5.Text = "VPN LIST";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FreeVPNDataGridView
            // 
            FreeVPNDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            FreeVPNDataGridView.Location = new Point(20, 416);
            FreeVPNDataGridView.Name = "FreeVPNDataGridView";
            FreeVPNDataGridView.RowHeadersWidth = 51;
            FreeVPNDataGridView.Size = new Size(469, 195);
            FreeVPNDataGridView.TabIndex = 0;
            FreeVPNDataGridView.CellContentDoubleClick += FreeVPNDataGridView_CellDoubleClick;
            // 
            // ProfileListDataGridView
            // 
            ProfileListDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ProfileListDataGridView.Location = new Point(20, 104);
            ProfileListDataGridView.Name = "ProfileListDataGridView";
            ProfileListDataGridView.RowHeadersWidth = 51;
            ProfileListDataGridView.Size = new Size(469, 195);
            ProfileListDataGridView.TabIndex = 0;
            ProfileListDataGridView.CellContentDoubleClick += ProfileListDataGridView_CellContentDoubleClick;
            // 
            // panel2
            // 
            panel2.Controls.Add(DefaultConnectGroupBox);
            panel2.Controls.Add(DetailProfileGroupBox);
            panel2.Controls.Add(label7);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(558, 712);
            panel2.TabIndex = 0;
            // 
            // DefaultConnectGroupBox
            // 
            DefaultConnectGroupBox.Controls.Add(AutoConnectComboBox);
            DefaultConnectGroupBox.Controls.Add(label19);
            DefaultConnectGroupBox.Controls.Add(DEFAddressLabel);
            DefaultConnectGroupBox.Controls.Add(DEFProfileNameLabel);
            DefaultConnectGroupBox.Controls.Add(label16);
            DefaultConnectGroupBox.Dock = DockStyle.Bottom;
            DefaultConnectGroupBox.Location = new Point(0, 536);
            DefaultConnectGroupBox.Name = "DefaultConnectGroupBox";
            DefaultConnectGroupBox.Size = new Size(558, 176);
            DefaultConnectGroupBox.TabIndex = 5;
            DefaultConnectGroupBox.TabStop = false;
            DefaultConnectGroupBox.Text = "- DEFAULT CONNECT -";
            // 
            // AutoConnectComboBox
            // 
            AutoConnectComboBox.FormattingEnabled = true;
            AutoConnectComboBox.Location = new Point(454, 121);
            AutoConnectComboBox.Name = "AutoConnectComboBox";
            AutoConnectComboBox.Size = new Size(88, 28);
            AutoConnectComboBox.TabIndex = 8;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(317, 124);
            label19.Name = "label19";
            label19.Size = new Size(131, 20);
            label19.TabIndex = 4;
            label19.Text = "- AUTO CONNECT:";
            // 
            // DEFAddressLabel
            // 
            DEFAddressLabel.AutoSize = true;
            DEFAddressLabel.Location = new Point(24, 121);
            DEFAddressLabel.Name = "DEFAddressLabel";
            DEFAddressLabel.Size = new Size(87, 20);
            DEFAddressLabel.TabIndex = 5;
            DEFAddressLabel.Text = "- ADDRESS:";
            // 
            // DEFProfileNameLabel
            // 
            DEFProfileNameLabel.AutoSize = true;
            DEFProfileNameLabel.Location = new Point(24, 80);
            DEFProfileNameLabel.Name = "DEFProfileNameLabel";
            DEFProfileNameLabel.Size = new Size(185, 20);
            DEFProfileNameLabel.TabIndex = 6;
            DEFProfileNameLabel.Text = "- DEFAULT PROFILE NAME:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(197, 36);
            label16.Name = "label16";
            label16.Size = new Size(168, 20);
            label16.TabIndex = 7;
            label16.Text = "CONNECT STATE: NONE";
            // 
            // DetailProfileGroupBox
            // 
            DetailProfileGroupBox.Controls.Add(PRFDefaultButton);
            DetailProfileGroupBox.Controls.Add(PRFConnectButton);
            DetailProfileGroupBox.Controls.Add(button2);
            DetailProfileGroupBox.Controls.Add(PRFUpdateProfilebutton);
            DetailProfileGroupBox.Controls.Add(label13);
            DetailProfileGroupBox.Controls.Add(TestConnectLabel);
            DetailProfileGroupBox.Controls.Add(label12);
            DetailProfileGroupBox.Controls.Add(label15);
            DetailProfileGroupBox.Controls.Add(label14);
            DetailProfileGroupBox.Controls.Add(label11);
            DetailProfileGroupBox.Controls.Add(label10);
            DetailProfileGroupBox.Controls.Add(PRFPrtocolTextBox);
            DetailProfileGroupBox.Controls.Add(PRFPasswordTextBox);
            DetailProfileGroupBox.Controls.Add(PRFUsernameTextBox);
            DetailProfileGroupBox.Controls.Add(PRFDnsTextBox);
            DetailProfileGroupBox.Controls.Add(PRFPortTextBox);
            DetailProfileGroupBox.Controls.Add(PRFAddressTextBox);
            DetailProfileGroupBox.Dock = DockStyle.Fill;
            DetailProfileGroupBox.Location = new Point(0, 74);
            DetailProfileGroupBox.Name = "DetailProfileGroupBox";
            DetailProfileGroupBox.Size = new Size(558, 638);
            DetailProfileGroupBox.TabIndex = 4;
            DetailProfileGroupBox.TabStop = false;
            DetailProfileGroupBox.Text = "PROFILE NAME: ";
            // 
            // PRFDefaultButton
            // 
            PRFDefaultButton.Location = new Point(37, 408);
            PRFDefaultButton.Name = "PRFDefaultButton";
            PRFDefaultButton.Size = new Size(486, 29);
            PRFDefaultButton.TabIndex = 17;
            PRFDefaultButton.Text = "Set as default";
            PRFDefaultButton.UseVisualStyleBackColor = true;
            PRFDefaultButton.Click += button3_Click;
            // 
            // PRFConnectButton
            // 
            PRFConnectButton.Location = new Point(37, 354);
            PRFConnectButton.Name = "PRFConnectButton";
            PRFConnectButton.Size = new Size(486, 29);
            PRFConnectButton.TabIndex = 18;
            PRFConnectButton.Text = "Connect";
            PRFConnectButton.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(37, 237);
            button2.Name = "button2";
            button2.Size = new Size(160, 29);
            button2.TabIndex = 18;
            button2.Text = "Test connect";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // PRFUpdateProfilebutton
            // 
            PRFUpdateProfilebutton.Location = new Point(37, 302);
            PRFUpdateProfilebutton.Name = "PRFUpdateProfilebutton";
            PRFUpdateProfilebutton.Size = new Size(486, 29);
            PRFUpdateProfilebutton.TabIndex = 19;
            PRFUpdateProfilebutton.Text = "Update profile";
            PRFUpdateProfilebutton.UseVisualStyleBackColor = true;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(327, 216);
            label13.Name = "label13";
            label13.Size = new Size(101, 20);
            label13.TabIndex = 11;
            label13.Text = "Protocol type:";
            // 
            // TestConnectLabel
            // 
            TestConnectLabel.AutoSize = true;
            TestConnectLabel.Location = new Point(34, 205);
            TestConnectLabel.Name = "TestConnectLabel";
            TestConnectLabel.Size = new Size(163, 20);
            TestConnectLabel.TabIndex = 7;
            TestConnectLabel.Text = "CONNECT STATE: None";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(327, 155);
            label12.Name = "label12";
            label12.Size = new Size(42, 20);
            label12.TabIndex = 12;
            label12.Text = "DNS:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(27, 28);
            label15.Name = "label15";
            label15.Size = new Size(78, 20);
            label15.TabIndex = 13;
            label15.Text = "Username:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(27, 93);
            label14.Name = "label14";
            label14.Size = new Size(73, 20);
            label14.TabIndex = 14;
            label14.Text = "Password:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(327, 93);
            label11.Name = "label11";
            label11.Size = new Size(38, 20);
            label11.TabIndex = 15;
            label11.Text = "Port:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(327, 26);
            label10.Name = "label10";
            label10.Size = new Size(108, 20);
            label10.TabIndex = 16;
            label10.Text = "Server address:";
            // 
            // PRFPrtocolTextBox
            // 
            PRFPrtocolTextBox.Location = new Point(327, 239);
            PRFPrtocolTextBox.Name = "PRFPrtocolTextBox";
            PRFPrtocolTextBox.Size = new Size(196, 27);
            PRFPrtocolTextBox.TabIndex = 5;
            // 
            // PRFPasswordTextBox
            // 
            PRFPasswordTextBox.Location = new Point(27, 116);
            PRFPasswordTextBox.Name = "PRFPasswordTextBox";
            PRFPasswordTextBox.Size = new Size(264, 27);
            PRFPasswordTextBox.TabIndex = 6;
            // 
            // PRFUsernameTextBox
            // 
            PRFUsernameTextBox.Location = new Point(27, 51);
            PRFUsernameTextBox.Name = "PRFUsernameTextBox";
            PRFUsernameTextBox.Size = new Size(264, 27);
            PRFUsernameTextBox.TabIndex = 7;
            // 
            // PRFDnsTextBox
            // 
            PRFDnsTextBox.Location = new Point(327, 178);
            PRFDnsTextBox.Name = "PRFDnsTextBox";
            PRFDnsTextBox.Size = new Size(196, 27);
            PRFDnsTextBox.TabIndex = 8;
            // 
            // PRFPortTextBox
            // 
            PRFPortTextBox.Location = new Point(327, 116);
            PRFPortTextBox.Name = "PRFPortTextBox";
            PRFPortTextBox.Size = new Size(196, 27);
            PRFPortTextBox.TabIndex = 9;
            // 
            // PRFAddressTextBox
            // 
            PRFAddressTextBox.Location = new Point(327, 49);
            PRFAddressTextBox.Name = "PRFAddressTextBox";
            PRFAddressTextBox.Size = new Size(196, 27);
            PRFAddressTextBox.TabIndex = 10;
            // 
            // label7
            // 
            label7.Dock = DockStyle.Top;
            label7.Location = new Point(0, 0);
            label7.Name = "label7";
            label7.Size = new Size(558, 74);
            label7.TabIndex = 0;
            label7.Text = "VPN PROFILE";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dasboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1090, 765);
            Controls.Add(TabPane);
            Name = "dasboard";
            Text = "DASHBOARD";
            Load += dasboard_Load;
            TabPane.ResumeLayout(false);
            FindTabPane.ResumeLayout(false);
            FindTabPane.PerformLayout();
            UserInfotabPane.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            UserInfoPanel.ResumeLayout(false);
            UserInfoPanel.PerformLayout();
            SearchHistoryPanel.ResumeLayout(false);
            SearchHistoryPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)SearchHistoryDataGridView).EndInit();
            tabPage1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)FreeVPNDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)ProfileListDataGridView).EndInit();
            panel2.ResumeLayout(false);
            DefaultConnectGroupBox.ResumeLayout(false);
            DefaultConnectGroupBox.PerformLayout();
            DetailProfileGroupBox.ResumeLayout(false);
            DetailProfileGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl TabPane;
        private TabPage FindTabPane;
        private Label label1;
        private Button checkButton;
        private TextBox DomainTextBox;
        private TabPage UserInfotabPane;
        private TabPage tabPage1;
        private SplitContainer splitContainer1;
        private Label label2;
        private Panel UserInfoPanel;
        private Label label3;
        private Panel SearchHistoryPanel;
        private TextBox EmailTextBox;
        private TextBox UsernameTextBox;
        private Label DateCreateLabel;
        private Label label6;
        private Label label4;
        private Button ChangeButton;
        private Label AccountIDLabel;
        public static string username;
        private DataGridView SearchHistoryDataGridView;
        private SplitContainer splitContainer2;
        private Panel panel1;
        private Panel panel2;
        private Label label5;
        private DataGridView ProfileListDataGridView;
        private Label label7;
        private TextBox textBox1;
        private Label label9;
        private Label label8;
        private DataGridView FreeVPNDataGridView;
        private TextBox textBox2;
        private Button FreeVPNSearchButton;
        private Button YourProfileSearchButton;
        private Button FreeVPNRefreshButton;
        private Button FreeVPNAddButton;
        private Button ProfileListRefreshButton;
        private Button RemoveProfileButton;
        private Button ProfileListCreate;
        private GroupBox DefaultConnectGroupBox;
        private GroupBox DetailProfileGroupBox;
        private Button PRFDefaultButton;
        private Button button2;
        private Button PRFUpdateProfilebutton;
        private Label label13;
        private Label label12;
        private Label label15;
        private Label label14;
        private Label label11;
        private Label label10;
        private TextBox PRFPrtocolTextBox;
        private TextBox PRFPasswordTextBox;
        private TextBox PRFUsernameTextBox;
        private TextBox PRFDnsTextBox;
        private TextBox PRFPortTextBox;
        private TextBox PRFAddressTextBox;
        private ComboBox AutoConnectComboBox;
        private Label label19;
        private Label DEFAddressLabel;
        private Label DEFProfileNameLabel;
        private Label label16;
        private Button PRFConnectButton;
        private Label TestConnectLabel;
        private Label labelStatus;
        private Label label17;
        private RichTextBox richTextBox1;
        private TextBox HistorySearchTextBox;
        private Button SearchButton;
        private CheckBox CheckSSLTLS;
    }
}
