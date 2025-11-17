namespace EventDB_System
{
    partial class GrocerySystem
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
            components = new System.ComponentModel.Container();
            tabControlMain = new TabControl();
            tabPage_login = new TabPage();
            btn_login = new Button();
            tb_password = new TextBox();
            tb_username = new TextBox();
            label2 = new Label();
            label1 = new Label();
            tabPage_POS = new TabPage();
            label8 = new Label();
            tabPage_inventory = new TabPage();
            label7 = new Label();
            pictureBox_back = new PictureBox();
            panel1 = new Panel();
            tabPage_home = new TabPage();
            label6 = new Label();
            tabPage_register = new TabPage();
            label5 = new Label();
            tabPage_profile = new TabPage();
            label3 = new Label();
            panel_Main = new Panel();
            panel_Top = new Panel();
            pictureBox_MenuBar = new PictureBox();
            label_leftTitle = new Label();
            panel_home = new Panel();
            btn_home = new Button();
            panel_inventory = new Panel();
            btn_inventory = new Button();
            panel_POS = new Panel();
            btn_POS = new Button();
            timer_sidebar = new System.Windows.Forms.Timer(components);
            fLP_SideBar = new FlowLayoutPanel();
            panel_Menu = new Panel();
            label4 = new Label();
            fLP_homeButton = new FlowLayoutPanel();
            fLP_settingButton = new FlowLayoutPanel();
            panel_settings = new Panel();
            btn_settings = new Button();
            panel_profile = new Panel();
            btn_profile = new Button();
            panel_register = new Panel();
            btn_register = new Button();
            panel_logOut = new Panel();
            btn_logOut = new Button();
            timer_home = new System.Windows.Forms.Timer(components);
            timer_setting = new System.Windows.Forms.Timer(components);
            tabControlMain.SuspendLayout();
            tabPage_login.SuspendLayout();
            tabPage_POS.SuspendLayout();
            tabPage_inventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_back).BeginInit();
            tabPage_home.SuspendLayout();
            tabPage_register.SuspendLayout();
            tabPage_profile.SuspendLayout();
            panel_Main.SuspendLayout();
            panel_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_MenuBar).BeginInit();
            panel_home.SuspendLayout();
            panel_inventory.SuspendLayout();
            panel_POS.SuspendLayout();
            fLP_SideBar.SuspendLayout();
            panel_Menu.SuspendLayout();
            fLP_homeButton.SuspendLayout();
            fLP_settingButton.SuspendLayout();
            panel_settings.SuspendLayout();
            panel_profile.SuspendLayout();
            panel_register.SuspendLayout();
            panel_logOut.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPage_login);
            tabControlMain.Controls.Add(tabPage_POS);
            tabControlMain.Controls.Add(tabPage_inventory);
            tabControlMain.Controls.Add(tabPage_home);
            tabControlMain.Controls.Add(tabPage_register);
            tabControlMain.Controls.Add(tabPage_profile);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(0, 0);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(692, 446);
            tabControlMain.TabIndex = 0;
            // 
            // tabPage_login
            // 
            tabPage_login.Controls.Add(btn_login);
            tabPage_login.Controls.Add(tb_password);
            tabPage_login.Controls.Add(tb_username);
            tabPage_login.Controls.Add(label2);
            tabPage_login.Controls.Add(label1);
            tabPage_login.Location = new Point(4, 24);
            tabPage_login.Name = "tabPage_login";
            tabPage_login.Padding = new Padding(3);
            tabPage_login.Size = new Size(684, 418);
            tabPage_login.TabIndex = 0;
            tabPage_login.Text = "Login";
            tabPage_login.UseVisualStyleBackColor = true;
            // 
            // btn_login
            // 
            btn_login.Font = new Font("Segoe UI", 12F);
            btn_login.Location = new Point(385, 290);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(88, 33);
            btn_login.TabIndex = 4;
            btn_login.Text = "Login";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // tb_password
            // 
            tb_password.Font = new Font("Segoe UI", 12F);
            tb_password.Location = new Point(382, 190);
            tb_password.Name = "tb_password";
            tb_password.Size = new Size(132, 29);
            tb_password.TabIndex = 3;
            // 
            // tb_username
            // 
            tb_username.Font = new Font("Segoe UI", 12F);
            tb_username.Location = new Point(382, 101);
            tb_username.Name = "tb_username";
            tb_username.Size = new Size(132, 29);
            tb_username.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(275, 193);
            label2.Name = "label2";
            label2.Size = new Size(79, 21);
            label2.TabIndex = 1;
            label2.Text = "Password:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(275, 104);
            label1.Name = "label1";
            label1.Size = new Size(84, 21);
            label1.TabIndex = 0;
            label1.Text = "Username:";
            // 
            // tabPage_POS
            // 
            tabPage_POS.BackColor = Color.LightSlateGray;
            tabPage_POS.Controls.Add(label8);
            tabPage_POS.Location = new Point(4, 24);
            tabPage_POS.Name = "tabPage_POS";
            tabPage_POS.Padding = new Padding(3);
            tabPage_POS.Size = new Size(684, 418);
            tabPage_POS.TabIndex = 2;
            tabPage_POS.Text = "POS";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(322, 202);
            label8.Name = "label8";
            label8.Size = new Size(29, 15);
            label8.TabIndex = 1;
            label8.Text = "POS";
            // 
            // tabPage_inventory
            // 
            tabPage_inventory.BackColor = SystemColors.GradientActiveCaption;
            tabPage_inventory.Controls.Add(label7);
            tabPage_inventory.Controls.Add(pictureBox_back);
            tabPage_inventory.Controls.Add(panel1);
            tabPage_inventory.Location = new Point(4, 24);
            tabPage_inventory.Name = "tabPage_inventory";
            tabPage_inventory.Padding = new Padding(3);
            tabPage_inventory.Size = new Size(684, 418);
            tabPage_inventory.TabIndex = 3;
            tabPage_inventory.Text = "inventory";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(322, 202);
            label7.Name = "label7";
            label7.Size = new Size(57, 15);
            label7.TabIndex = 7;
            label7.Text = "inventory";
            // 
            // pictureBox_back
            // 
            pictureBox_back.Image = Properties.Resources.back;
            pictureBox_back.Location = new Point(118, 18);
            pictureBox_back.Name = "pictureBox_back";
            pictureBox_back.Size = new Size(40, 32);
            pictureBox_back.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox_back.TabIndex = 6;
            pictureBox_back.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(112, 412);
            panel1.TabIndex = 0;
            // 
            // tabPage_home
            // 
            tabPage_home.Controls.Add(label6);
            tabPage_home.Location = new Point(4, 24);
            tabPage_home.Name = "tabPage_home";
            tabPage_home.Padding = new Padding(3);
            tabPage_home.Size = new Size(684, 418);
            tabPage_home.TabIndex = 4;
            tabPage_home.Text = "Home";
            tabPage_home.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(192, 150);
            label6.Name = "label6";
            label6.Size = new Size(322, 128);
            label6.TabIndex = 0;
            label6.Text = "LOGO";
            // 
            // tabPage_register
            // 
            tabPage_register.Controls.Add(label5);
            tabPage_register.Location = new Point(4, 24);
            tabPage_register.Name = "tabPage_register";
            tabPage_register.Padding = new Padding(3);
            tabPage_register.Size = new Size(684, 418);
            tabPage_register.TabIndex = 5;
            tabPage_register.Text = "Register";
            tabPage_register.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(33, 14);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 1;
            label5.Text = "Register";
            // 
            // tabPage_profile
            // 
            tabPage_profile.Controls.Add(label3);
            tabPage_profile.Location = new Point(4, 24);
            tabPage_profile.Name = "tabPage_profile";
            tabPage_profile.Size = new Size(684, 418);
            tabPage_profile.TabIndex = 6;
            tabPage_profile.Text = "Profile";
            tabPage_profile.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 30);
            label3.Name = "label3";
            label3.Size = new Size(41, 15);
            label3.TabIndex = 0;
            label3.Text = "Profile";
            // 
            // panel_Main
            // 
            panel_Main.BackColor = SystemColors.Control;
            panel_Main.Controls.Add(panel_Top);
            panel_Main.Controls.Add(tabControlMain);
            panel_Main.Dock = DockStyle.Fill;
            panel_Main.Location = new Point(206, 0);
            panel_Main.Name = "panel_Main";
            panel_Main.Size = new Size(692, 446);
            panel_Main.TabIndex = 2;
            panel_Main.Paint += panel1_Paint;
            // 
            // panel_Top
            // 
            panel_Top.BackColor = Color.FromArgb(224, 224, 224);
            panel_Top.Controls.Add(pictureBox_MenuBar);
            panel_Top.Controls.Add(label_leftTitle);
            panel_Top.Dock = DockStyle.Top;
            panel_Top.Location = new Point(0, 0);
            panel_Top.MaximumSize = new Size(0, 40);
            panel_Top.MinimumSize = new Size(692, 10);
            panel_Top.Name = "panel_Top";
            panel_Top.Size = new Size(692, 10);
            panel_Top.TabIndex = 1;
            // 
            // pictureBox_MenuBar
            // 
            pictureBox_MenuBar.Image = Properties.Resources.menu;
            pictureBox_MenuBar.Location = new Point(6, 3);
            pictureBox_MenuBar.Name = "pictureBox_MenuBar";
            pictureBox_MenuBar.Size = new Size(40, 32);
            pictureBox_MenuBar.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox_MenuBar.TabIndex = 5;
            pictureBox_MenuBar.TabStop = false;
            pictureBox_MenuBar.Click += pictureBox1_Click;
            // 
            // label_leftTitle
            // 
            label_leftTitle.AutoSize = true;
            label_leftTitle.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_leftTitle.Location = new Point(53, 4);
            label_leftTitle.Name = "label_leftTitle";
            label_leftTitle.Size = new Size(175, 30);
            label_leftTitle.TabIndex = 0;
            label_leftTitle.Text = "Welcome,  Name";
            // 
            // panel_home
            // 
            panel_home.BorderStyle = BorderStyle.FixedSingle;
            panel_home.Controls.Add(btn_home);
            panel_home.Location = new Point(0, 0);
            panel_home.Margin = new Padding(0);
            panel_home.Name = "panel_home";
            panel_home.Size = new Size(200, 45);
            panel_home.TabIndex = 3;
            // 
            // btn_home
            // 
            btn_home.BackColor = Color.FromArgb(42, 42, 42);
            btn_home.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_home.ForeColor = Color.White;
            btn_home.Image = Properties.Resources.home;
            btn_home.ImageAlign = ContentAlignment.MiddleLeft;
            btn_home.Location = new Point(-7, -8);
            btn_home.Name = "btn_home";
            btn_home.Padding = new Padding(20, 0, 0, 0);
            btn_home.Size = new Size(216, 61);
            btn_home.TabIndex = 2;
            btn_home.Text = "         Home";
            btn_home.TextAlign = ContentAlignment.MiddleLeft;
            btn_home.UseVisualStyleBackColor = false;
            btn_home.Click += btn_home_Click;
            // 
            // panel_inventory
            // 
            panel_inventory.BorderStyle = BorderStyle.FixedSingle;
            panel_inventory.Controls.Add(btn_inventory);
            panel_inventory.Location = new Point(0, 80);
            panel_inventory.Margin = new Padding(0, 1, 0, 0);
            panel_inventory.Name = "panel_inventory";
            panel_inventory.Size = new Size(200, 33);
            panel_inventory.TabIndex = 5;
            // 
            // btn_inventory
            // 
            btn_inventory.BackColor = Color.FromArgb(64, 64, 64);
            btn_inventory.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_inventory.ForeColor = Color.White;
            btn_inventory.Image = Properties.Resources.inventory;
            btn_inventory.ImageAlign = ContentAlignment.MiddleLeft;
            btn_inventory.Location = new Point(-7, -8);
            btn_inventory.Name = "btn_inventory";
            btn_inventory.Padding = new Padding(40, 0, 0, 0);
            btn_inventory.Size = new Size(216, 49);
            btn_inventory.TabIndex = 2;
            btn_inventory.Text = "         Inventory";
            btn_inventory.TextAlign = ContentAlignment.MiddleLeft;
            btn_inventory.UseVisualStyleBackColor = false;
            btn_inventory.Click += btn_Inventory_Click;
            // 
            // panel_POS
            // 
            panel_POS.BorderStyle = BorderStyle.FixedSingle;
            panel_POS.Controls.Add(btn_POS);
            panel_POS.Location = new Point(0, 46);
            panel_POS.Margin = new Padding(0, 1, 0, 0);
            panel_POS.Name = "panel_POS";
            panel_POS.Size = new Size(200, 33);
            panel_POS.TabIndex = 4;
            // 
            // btn_POS
            // 
            btn_POS.BackColor = Color.FromArgb(64, 64, 64);
            btn_POS.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_POS.ForeColor = Color.White;
            btn_POS.Image = Properties.Resources.pos;
            btn_POS.ImageAlign = ContentAlignment.MiddleLeft;
            btn_POS.Location = new Point(-7, -8);
            btn_POS.Name = "btn_POS";
            btn_POS.Padding = new Padding(40, 0, 0, 0);
            btn_POS.Size = new Size(216, 49);
            btn_POS.TabIndex = 2;
            btn_POS.Text = "         POS";
            btn_POS.TextAlign = ContentAlignment.MiddleLeft;
            btn_POS.UseVisualStyleBackColor = false;
            btn_POS.Click += btn_POS_Click;
            // 
            // timer_sidebar
            // 
            timer_sidebar.Interval = 10;
            timer_sidebar.Tick += timer_sidebar_Tick;
            // 
            // fLP_SideBar
            // 
            fLP_SideBar.BackColor = Color.FromArgb(42, 42, 42);
            fLP_SideBar.Controls.Add(panel_Menu);
            fLP_SideBar.Controls.Add(fLP_homeButton);
            fLP_SideBar.Controls.Add(fLP_settingButton);
            fLP_SideBar.Dock = DockStyle.Left;
            fLP_SideBar.Location = new Point(0, 0);
            fLP_SideBar.MaximumSize = new Size(206, 446);
            fLP_SideBar.MinimumSize = new Size(0, 446);
            fLP_SideBar.Name = "fLP_SideBar";
            fLP_SideBar.Size = new Size(206, 446);
            fLP_SideBar.TabIndex = 3;
            // 
            // panel_Menu
            // 
            panel_Menu.BorderStyle = BorderStyle.FixedSingle;
            panel_Menu.Controls.Add(label4);
            panel_Menu.Location = new Point(3, 3);
            panel_Menu.Name = "panel_Menu";
            panel_Menu.Size = new Size(200, 30);
            panel_Menu.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(72, 3);
            label4.Name = "label4";
            label4.Size = new Size(52, 21);
            label4.TabIndex = 0;
            label4.Text = "Menu";
            // 
            // fLP_homeButton
            // 
            fLP_homeButton.Controls.Add(panel_home);
            fLP_homeButton.Controls.Add(panel_POS);
            fLP_homeButton.Controls.Add(panel_inventory);
            fLP_homeButton.Location = new Point(3, 39);
            fLP_homeButton.MinimumSize = new Size(200, 45);
            fLP_homeButton.Name = "fLP_homeButton";
            fLP_homeButton.Size = new Size(200, 115);
            fLP_homeButton.TabIndex = 4;
            // 
            // fLP_settingButton
            // 
            fLP_settingButton.Controls.Add(panel_settings);
            fLP_settingButton.Controls.Add(panel_profile);
            fLP_settingButton.Controls.Add(panel_register);
            fLP_settingButton.Controls.Add(panel_logOut);
            fLP_settingButton.Location = new Point(3, 160);
            fLP_settingButton.MinimumSize = new Size(200, 45);
            fLP_settingButton.Name = "fLP_settingButton";
            fLP_settingButton.Size = new Size(200, 149);
            fLP_settingButton.TabIndex = 3;
            // 
            // panel_settings
            // 
            panel_settings.BorderStyle = BorderStyle.FixedSingle;
            panel_settings.Controls.Add(btn_settings);
            panel_settings.Location = new Point(0, 0);
            panel_settings.Margin = new Padding(0);
            panel_settings.Name = "panel_settings";
            panel_settings.Size = new Size(200, 45);
            panel_settings.TabIndex = 4;
            // 
            // btn_settings
            // 
            btn_settings.BackColor = Color.FromArgb(42, 42, 42);
            btn_settings.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_settings.ForeColor = Color.White;
            btn_settings.Image = Properties.Resources.settings;
            btn_settings.ImageAlign = ContentAlignment.MiddleLeft;
            btn_settings.Location = new Point(-7, -8);
            btn_settings.Name = "btn_settings";
            btn_settings.Padding = new Padding(20, 0, 0, 0);
            btn_settings.Size = new Size(216, 61);
            btn_settings.TabIndex = 2;
            btn_settings.Text = "         Settings";
            btn_settings.TextAlign = ContentAlignment.MiddleLeft;
            btn_settings.UseVisualStyleBackColor = false;
            btn_settings.Click += btn_settings_Click;
            // 
            // panel_profile
            // 
            panel_profile.BorderStyle = BorderStyle.FixedSingle;
            panel_profile.Controls.Add(btn_profile);
            panel_profile.Location = new Point(0, 46);
            panel_profile.Margin = new Padding(0, 1, 0, 0);
            panel_profile.Name = "panel_profile";
            panel_profile.Size = new Size(200, 33);
            panel_profile.TabIndex = 4;
            // 
            // btn_profile
            // 
            btn_profile.BackColor = Color.FromArgb(64, 64, 64);
            btn_profile.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_profile.ForeColor = Color.White;
            btn_profile.Image = Properties.Resources.profile;
            btn_profile.ImageAlign = ContentAlignment.MiddleLeft;
            btn_profile.Location = new Point(-7, -8);
            btn_profile.Name = "btn_profile";
            btn_profile.Padding = new Padding(40, 0, 0, 0);
            btn_profile.Size = new Size(216, 49);
            btn_profile.TabIndex = 2;
            btn_profile.Text = "         Profile";
            btn_profile.TextAlign = ContentAlignment.MiddleLeft;
            btn_profile.UseVisualStyleBackColor = false;
            btn_profile.Click += btn_Profile_Click;
            // 
            // panel_register
            // 
            panel_register.BorderStyle = BorderStyle.FixedSingle;
            panel_register.Controls.Add(btn_register);
            panel_register.Location = new Point(0, 80);
            panel_register.Margin = new Padding(0, 1, 0, 0);
            panel_register.Name = "panel_register";
            panel_register.Size = new Size(200, 33);
            panel_register.TabIndex = 6;
            // 
            // btn_register
            // 
            btn_register.BackColor = Color.FromArgb(64, 64, 64);
            btn_register.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_register.ForeColor = Color.White;
            btn_register.Image = Properties.Resources.register;
            btn_register.ImageAlign = ContentAlignment.MiddleLeft;
            btn_register.Location = new Point(-7, -8);
            btn_register.Name = "btn_register";
            btn_register.Padding = new Padding(40, 0, 0, 0);
            btn_register.Size = new Size(216, 49);
            btn_register.TabIndex = 2;
            btn_register.Text = "         Register";
            btn_register.TextAlign = ContentAlignment.MiddleLeft;
            btn_register.UseVisualStyleBackColor = false;
            btn_register.Click += btn_register_Click;
            // 
            // panel_logOut
            // 
            panel_logOut.BorderStyle = BorderStyle.FixedSingle;
            panel_logOut.Controls.Add(btn_logOut);
            panel_logOut.Location = new Point(0, 114);
            panel_logOut.Margin = new Padding(0, 1, 0, 0);
            panel_logOut.Name = "panel_logOut";
            panel_logOut.Size = new Size(200, 33);
            panel_logOut.TabIndex = 5;
            // 
            // btn_logOut
            // 
            btn_logOut.BackColor = Color.FromArgb(64, 64, 64);
            btn_logOut.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_logOut.ForeColor = Color.White;
            btn_logOut.Image = Properties.Resources.logout;
            btn_logOut.ImageAlign = ContentAlignment.MiddleLeft;
            btn_logOut.Location = new Point(-7, -8);
            btn_logOut.Name = "btn_logOut";
            btn_logOut.Padding = new Padding(40, 0, 0, 0);
            btn_logOut.Size = new Size(216, 49);
            btn_logOut.TabIndex = 2;
            btn_logOut.Text = "         Log out";
            btn_logOut.TextAlign = ContentAlignment.MiddleLeft;
            btn_logOut.UseVisualStyleBackColor = false;
            btn_logOut.Click += btn_LogOut_Click;
            // 
            // timer_home
            // 
            timer_home.Interval = 10;
            timer_home.Tick += timer_home_Tick;
            // 
            // timer_setting
            // 
            timer_setting.Interval = 10;
            timer_setting.Tick += timer_setting_Tick;
            // 
            // GrocerySystem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(898, 446);
            Controls.Add(panel_Main);
            Controls.Add(fLP_SideBar);
            Name = "GrocerySystem";
            Text = "GrocerySystem";
            Load += GrocerySystem_Load;
            tabControlMain.ResumeLayout(false);
            tabPage_login.ResumeLayout(false);
            tabPage_login.PerformLayout();
            tabPage_POS.ResumeLayout(false);
            tabPage_POS.PerformLayout();
            tabPage_inventory.ResumeLayout(false);
            tabPage_inventory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_back).EndInit();
            tabPage_home.ResumeLayout(false);
            tabPage_home.PerformLayout();
            tabPage_register.ResumeLayout(false);
            tabPage_register.PerformLayout();
            tabPage_profile.ResumeLayout(false);
            tabPage_profile.PerformLayout();
            panel_Main.ResumeLayout(false);
            panel_Top.ResumeLayout(false);
            panel_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_MenuBar).EndInit();
            panel_home.ResumeLayout(false);
            panel_inventory.ResumeLayout(false);
            panel_POS.ResumeLayout(false);
            fLP_SideBar.ResumeLayout(false);
            panel_Menu.ResumeLayout(false);
            panel_Menu.PerformLayout();
            fLP_homeButton.ResumeLayout(false);
            fLP_settingButton.ResumeLayout(false);
            panel_settings.ResumeLayout(false);
            panel_profile.ResumeLayout(false);
            panel_register.ResumeLayout(false);
            panel_logOut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControlMain;
        private TabPage tabPage_login;
        private TabPage tabPage_POS;
        private TabPage tabPage_inventory;
        private TextBox tb_password;
        private TextBox tb_username;
        private Label label2;
        private Label label1;
        private Button btn_login;
        private Panel panel_Main;
        private System.Windows.Forms.Timer timer_sidebar;
        private FlowLayoutPanel fLP_SideBar;
        private Panel panel_Menu;
        private Panel panel_settings;
        private Button btn_settings;
        private Panel panel_home;
        private Button btn_home;
        private Panel panel_POS;
        private Button btn_POS;
        private Panel panel_inventory;
        private Button btn_inventory;
        private System.Windows.Forms.Timer timer_home;
        private System.Windows.Forms.Timer timer_setting;
        private Panel panel_logOut;
        private Button btn_logOut;
        private Panel panel_profile;
        private Button btn_profile;
        private TabPage tabPage_home;
        private TabPage tabPage_register;
        private Panel panel_Top;
        private Label label_leftTitle;
        private Label label4;
        private PictureBox pictureBox_MenuBar;
        private Panel panel1;
        private PictureBox pictureBox_back;
        private TabPage tabPage_profile;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label3;
        private Panel panel_register;
        private Button btn_register;
        private FlowLayoutPanel fLP_settingButton;
        private FlowLayoutPanel fLP_homeButton;
    }
}
