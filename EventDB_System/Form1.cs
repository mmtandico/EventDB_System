using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace EventDB_System
{
    public partial class GrocerySystem : Form
    {
        public GrocerySystem()
        {
            InitializeComponent();
        }

        public void RTabPage_login()
        {
            int login = tabControlMain.TabPages.IndexOf(tabPage_login);
            tabControlMain.TabPages.RemoveAt(login);
        }
        public void RTabPage_POS()
        {
            int POS = tabControlMain.TabPages.IndexOf(tabPage_POS);
            tabControlMain.TabPages.RemoveAt(POS);
        }
        public void RTabPage_Home()
        {
            int home = tabControlMain.TabPages.IndexOf(tabPage_home);
            tabControlMain.TabPages.RemoveAt(home);
        }
        public void RTabPage_Register()
        {
            int register = tabControlMain.TabPages.IndexOf(tabPage_register);
            tabControlMain.TabPages.RemoveAt(register);
        }
        public void RTabPage_inventory()
        {
            int inventory = tabControlMain.TabPages.IndexOf(tabPage_inventory);
            tabControlMain.TabPages.RemoveAt(inventory);
        }
        public void RTabPage_Profile()
        {
            int profile = tabControlMain.TabPages.IndexOf(tabPage_profile);
            tabControlMain.TabPages.RemoveAt(profile);
        }

        private void GrocerySystem_Load(object sender, EventArgs e)
        {
            fLP_SideBar.Visible = false;
            pictureBox_MenuBar.Visible = false;

            panel_Top.Height = 40;

            RTabPage_POS();
            RTabPage_inventory();
            RTabPage_Home();
            RTabPage_Register();
            RTabPage_Profile();

            label_leftTitle.Text = "Log in";



        }

        bool sidebarExpand;
        bool homeCollapse;
        bool settingsCollapse;

        private void btn_login_Click(object sender, EventArgs e)
        {

            string username = tb_username.Text;
            string password = tb_password.Text;

            if (username == "admin" && password == "pass123" || username == "employee" && password == "123")
            {
                sidebarExpand = true;
                homeCollapse = true;
                settingsCollapse = true;

                if (username == "admin")
                {
                    // Admin
                    panel_register.Visible = true;
                    panel_inventory.Visible = true;

                    fLP_homeButton.MaximumSize = new Size(200, 115);
                    fLP_settingButton.MaximumSize = new Size(200, 149);

                }
                else
                {
                    // Employee
                    panel_register.Visible = false;
                    panel_inventory.Visible = false;

                    fLP_homeButton.MaximumSize = new Size(200, 85);
                    fLP_settingButton.MaximumSize = new Size(200, 115);

                }

                label_leftTitle.Text = $" Welcome , {username}";

                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RTabPage_login();

                tabControlMain.TabPages.Add(tabPage_home);

                fLP_SideBar.Visible = true;
                pictureBox_MenuBar.Visible = true;
           


                // tabControlMain.TabPages.Add(tabPage_POS);
                // tabControlMain.TabPages.Add(tabPage_inventory);
                // tabControlMain.SelectedTab = tabPage_home;

                // MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Proceed to the next form or functionality
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CloseAllSideBar()
        {
            fLP_homeButton.Height = fLP_homeButton.MinimumSize.Height;
            homeCollapse = false;
            fLP_settingButton.Height = fLP_settingButton.MinimumSize.Height;
            settingsCollapse = false;
            timer_sidebar.Start();
        }

        private void timer_sidebar_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {


                fLP_SideBar.Width -= 10;
                if (fLP_SideBar.Width == fLP_SideBar.MinimumSize.Width)
                {
                    sidebarExpand = false;
                    timer_sidebar.Stop();
                }
            }
            else
            {
                fLP_SideBar.Width += 10;
                if (fLP_SideBar.Width == fLP_SideBar.MaximumSize.Width)
                {
                    sidebarExpand = true;
                    timer_sidebar.Stop();
                }
            }
        }

        private void timer_home_Tick(object sender, EventArgs e)
        {
            if (homeCollapse)
            {
                fLP_homeButton.Height -= 10;
                if (fLP_homeButton.Height == fLP_homeButton.MinimumSize.Height)
                {
                    homeCollapse = false;
                    timer_home.Stop();
                }
            }
            else
            {
                fLP_homeButton.Height += 10;
                if (fLP_homeButton.Height == fLP_homeButton.MaximumSize.Height)
                {
                    homeCollapse = true;
                    timer_home.Stop();
                }
            }
        }
        private void timer_setting_Tick(object sender, EventArgs e)
        {
            if (settingsCollapse)
            {
                fLP_settingButton.Height -= 10;
                if (fLP_settingButton.Height == fLP_settingButton.MinimumSize.Height)
                {
                    settingsCollapse = false;
                    timer_setting.Stop();
                }
            }
            else
            {
                fLP_settingButton.Height += 10;
                if (fLP_settingButton.Height == fLP_settingButton.MaximumSize.Height)
                {
                    settingsCollapse = true;
                    timer_setting.Stop();
                }
            }
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            timer_sidebar.Start();
        }


        private void btn_home_Click(object sender, EventArgs e)
        {
            timer_home.Start();
        }

        private void btn_settings_Click(object sender, EventArgs e)
        {
            timer_setting.Start();
        }

        private void btn_POS_Click(object sender, EventArgs e)
        {
            label_leftTitle.Text = "Point of Sale";
            CloseAllSideBar();

            tabControlMain.TabPages.Clear();
            tabControlMain.TabPages.Add(tabPage_POS);

        }

        private void btn_Inventory_Click(object sender, EventArgs e)
        {
            label_leftTitle.Text = "Inventory Management";
            CloseAllSideBar();

            tabControlMain.TabPages.Clear();
            tabControlMain.TabPages.Add(tabPage_inventory);


        }

        private void btn_Profile_Click(object sender, EventArgs e)
        {
            label_leftTitle.Text = "User Profile";
            CloseAllSideBar();

            tabControlMain.TabPages.Clear();
            tabControlMain.TabPages.Add(tabPage_profile);


        }
        private void btn_register_Click(object sender, EventArgs e)
        {
           label_leftTitle.Text = "Registration";
            CloseAllSideBar();

            tabControlMain.TabPages.Clear();
            tabControlMain.TabPages.Add(tabPage_register);

        }

        private void btn_LogOut_Click(object sender, EventArgs e)
        {
            fLP_homeButton.Height = fLP_homeButton.MaximumSize.Height;
            homeCollapse = true;
            fLP_settingButton.Height = fLP_settingButton.MaximumSize.Height;
            settingsCollapse = true;

            label_leftTitle.Text = "Log in";
            fLP_SideBar.Visible = false;
            pictureBox_MenuBar.Visible = false;
           

            tabControlMain.TabPages.Clear();
            tabControlMain.TabPages.Add(tabPage_login);
        }

       
    }
}
