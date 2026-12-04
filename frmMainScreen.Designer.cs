namespace BankManagementSystem
{
    partial class frmMainScreen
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainScreen));
            this.lblShowUsername = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblShowDate2 = new System.Windows.Forms.Label();
            this.lblShowTime2 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.homeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showClientsListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showClientsListToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewClientToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteClientToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.updateClientToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.findClientToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.transactionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.depositToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.withdrawToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.totalBalancesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transferToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transferLogsListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.currenciesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listCurrenciesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.findCurrencyToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.updateRateToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.currencyCalculatorToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.manageUsersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showUsersListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loginRegistersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblShowUsername
            // 
            this.lblShowUsername.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblShowUsername.AutoSize = true;
            this.lblShowUsername.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblShowUsername.ForeColor = System.Drawing.Color.Blue;
            this.lblShowUsername.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblShowUsername.Location = new System.Drawing.Point(1249, 9);
            this.lblShowUsername.Name = "lblShowUsername";
            this.lblShowUsername.Size = new System.Drawing.Size(70, 14);
            this.lblShowUsername.TabIndex = 7;
            this.lblShowUsername.Text = "User Name";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblShowDate2
            // 
            this.lblShowDate2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblShowDate2.AutoSize = true;
            this.lblShowDate2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblShowDate2.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShowDate2.ForeColor = System.Drawing.Color.Black;
            this.lblShowDate2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblShowDate2.Location = new System.Drawing.Point(1249, 58);
            this.lblShowDate2.Name = "lblShowDate2";
            this.lblShowDate2.Size = new System.Drawing.Size(37, 17);
            this.lblShowDate2.TabIndex = 15;
            this.lblShowDate2.Text = "Date";
            this.lblShowDate2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblShowTime2
            // 
            this.lblShowTime2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblShowTime2.AutoSize = true;
            this.lblShowTime2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblShowTime2.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShowTime2.ForeColor = System.Drawing.Color.Black;
            this.lblShowTime2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblShowTime2.Location = new System.Drawing.Point(1249, 32);
            this.lblShowTime2.Name = "lblShowTime2";
            this.lblShowTime2.Size = new System.Drawing.Size(37, 17);
            this.lblShowTime2.TabIndex = 16;
            this.lblShowTime2.Text = "Time";
            this.lblShowTime2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.homeToolStripMenuItem,
            this.showClientsListToolStripMenuItem,
            this.transactionsToolStripMenuItem,
            this.currenciesToolStripMenuItem,
            this.manageUsersToolStripMenuItem,
            this.loginRegistersToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1351, 80);
            this.menuStrip1.TabIndex = 18;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // homeToolStripMenuItem
            // 
            this.homeToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.home72;
            this.homeToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            this.homeToolStripMenuItem.Size = new System.Drawing.Size(124, 76);
            this.homeToolStripMenuItem.Text = "Home";
            this.homeToolStripMenuItem.Click += new System.EventHandler(this.homeToolStripMenuItem_Click);
            // 
            // showClientsListToolStripMenuItem
            // 
            this.showClientsListToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showClientsListToolStripMenuItem1,
            this.addNewClientToolStripMenuItem1,
            this.deleteClientToolStripMenuItem1,
            this.updateClientToolStripMenuItem1,
            this.findClientToolStripMenuItem1});
            this.showClientsListToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.Clients72;
            this.showClientsListToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.showClientsListToolStripMenuItem.Name = "showClientsListToolStripMenuItem";
            this.showClientsListToolStripMenuItem.Size = new System.Drawing.Size(173, 76);
            this.showClientsListToolStripMenuItem.Text = "Manage Clients";
            // 
            // showClientsListToolStripMenuItem1
            // 
            this.showClientsListToolStripMenuItem1.Image = global::BankManagementSystem.Properties.Resources.ClientsList48;
            this.showClientsListToolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.showClientsListToolStripMenuItem1.Name = "showClientsListToolStripMenuItem1";
            this.showClientsListToolStripMenuItem1.Size = new System.Drawing.Size(195, 54);
            this.showClientsListToolStripMenuItem1.Text = "Show Clients List";
            this.showClientsListToolStripMenuItem1.Click += new System.EventHandler(this.showClientsListToolStripMenuItem1_Click);
            // 
            // addNewClientToolStripMenuItem1
            // 
            this.addNewClientToolStripMenuItem1.Image = global::BankManagementSystem.Properties.Resources.ClientAdd48;
            this.addNewClientToolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.addNewClientToolStripMenuItem1.Name = "addNewClientToolStripMenuItem1";
            this.addNewClientToolStripMenuItem1.Size = new System.Drawing.Size(195, 54);
            this.addNewClientToolStripMenuItem1.Text = "Add New Client";
            this.addNewClientToolStripMenuItem1.Click += new System.EventHandler(this.addNewClientToolStripMenuItem1_Click);
            // 
            // deleteClientToolStripMenuItem1
            // 
            this.deleteClientToolStripMenuItem1.Image = global::BankManagementSystem.Properties.Resources.ClientDelete48;
            this.deleteClientToolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.deleteClientToolStripMenuItem1.Name = "deleteClientToolStripMenuItem1";
            this.deleteClientToolStripMenuItem1.Size = new System.Drawing.Size(195, 54);
            this.deleteClientToolStripMenuItem1.Text = "Delete Client";
            this.deleteClientToolStripMenuItem1.Click += new System.EventHandler(this.deleteClientToolStripMenuItem1_Click);
            // 
            // updateClientToolStripMenuItem1
            // 
            this.updateClientToolStripMenuItem1.Image = global::BankManagementSystem.Properties.Resources.ClientEdit48;
            this.updateClientToolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.updateClientToolStripMenuItem1.Name = "updateClientToolStripMenuItem1";
            this.updateClientToolStripMenuItem1.Size = new System.Drawing.Size(195, 54);
            this.updateClientToolStripMenuItem1.Text = "Update Client";
            this.updateClientToolStripMenuItem1.Click += new System.EventHandler(this.updateClientToolStripMenuItem1_Click);
            // 
            // findClientToolStripMenuItem1
            // 
            this.findClientToolStripMenuItem1.Image = global::BankManagementSystem.Properties.Resources.ClientFind48;
            this.findClientToolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.findClientToolStripMenuItem1.Name = "findClientToolStripMenuItem1";
            this.findClientToolStripMenuItem1.Size = new System.Drawing.Size(195, 54);
            this.findClientToolStripMenuItem1.Text = "Find Client";
            this.findClientToolStripMenuItem1.Click += new System.EventHandler(this.findClientToolStripMenuItem1_Click);
            // 
            // transactionsToolStripMenuItem
            // 
            this.transactionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.depositToolStripMenuItem,
            this.withdrawToolStripMenuItem,
            this.totalBalancesToolStripMenuItem,
            this.transferToolStripMenuItem,
            this.transferLogsListToolStripMenuItem});
            this.transactionsToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.Transaction72;
            this.transactionsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            this.transactionsToolStripMenuItem.Size = new System.Drawing.Size(157, 76);
            this.transactionsToolStripMenuItem.Text = "Transactions";
            // 
            // depositToolStripMenuItem
            // 
            this.depositToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.Deposit32;
            this.depositToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.depositToolStripMenuItem.Name = "depositToolStripMenuItem";
            this.depositToolStripMenuItem.Size = new System.Drawing.Size(196, 38);
            this.depositToolStripMenuItem.Text = "Deposit";
            this.depositToolStripMenuItem.Click += new System.EventHandler(this.depositToolStripMenuItem_Click);
            // 
            // withdrawToolStripMenuItem
            // 
            this.withdrawToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.Withdraw32;
            this.withdrawToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.withdrawToolStripMenuItem.Name = "withdrawToolStripMenuItem";
            this.withdrawToolStripMenuItem.Size = new System.Drawing.Size(196, 38);
            this.withdrawToolStripMenuItem.Text = "Withdraw";
            this.withdrawToolStripMenuItem.Click += new System.EventHandler(this.withdrawToolStripMenuItem_Click);
            // 
            // totalBalancesToolStripMenuItem
            // 
            this.totalBalancesToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.Balance32;
            this.totalBalancesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.totalBalancesToolStripMenuItem.Name = "totalBalancesToolStripMenuItem";
            this.totalBalancesToolStripMenuItem.Size = new System.Drawing.Size(196, 38);
            this.totalBalancesToolStripMenuItem.Text = "Total Balances";
            this.totalBalancesToolStripMenuItem.Click += new System.EventHandler(this.totalBalancesToolStripMenuItem_Click);
            // 
            // transferToolStripMenuItem
            // 
            this.transferToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.Transfer32;
            this.transferToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.transferToolStripMenuItem.Name = "transferToolStripMenuItem";
            this.transferToolStripMenuItem.Size = new System.Drawing.Size(196, 38);
            this.transferToolStripMenuItem.Text = "Transfer";
            this.transferToolStripMenuItem.Click += new System.EventHandler(this.transferToolStripMenuItem_Click);
            // 
            // transferLogsListToolStripMenuItem
            // 
            this.transferLogsListToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.TransferLogsList32;
            this.transferLogsListToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.transferLogsListToolStripMenuItem.Name = "transferLogsListToolStripMenuItem";
            this.transferLogsListToolStripMenuItem.Size = new System.Drawing.Size(196, 38);
            this.transferLogsListToolStripMenuItem.Text = "Transfer Logs List";
            this.transferLogsListToolStripMenuItem.Click += new System.EventHandler(this.transferLogsListToolStripMenuItem_Click);
            // 
            // currenciesToolStripMenuItem
            // 
            this.currenciesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listCurrenciesToolStripMenuItem1,
            this.findCurrencyToolStripMenuItem1,
            this.updateRateToolStripMenuItem1,
            this.currencyCalculatorToolStripMenuItem1});
            this.currenciesToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.Currencies72;
            this.currenciesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.currenciesToolStripMenuItem.Name = "currenciesToolStripMenuItem";
            this.currenciesToolStripMenuItem.Size = new System.Drawing.Size(147, 76);
            this.currenciesToolStripMenuItem.Text = "Currencies";
            // 
            // listCurrenciesToolStripMenuItem1
            // 
            this.listCurrenciesToolStripMenuItem1.Image = global::BankManagementSystem.Properties.Resources.ListCurrencies48;
            this.listCurrenciesToolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.listCurrenciesToolStripMenuItem1.Name = "listCurrenciesToolStripMenuItem1";
            this.listCurrenciesToolStripMenuItem1.Size = new System.Drawing.Size(212, 54);
            this.listCurrenciesToolStripMenuItem1.Text = "List Currencies";
            this.listCurrenciesToolStripMenuItem1.Click += new System.EventHandler(this.listCurrenciesToolStripMenuItem1_Click);
            // 
            // findCurrencyToolStripMenuItem1
            // 
            this.findCurrencyToolStripMenuItem1.Image = global::BankManagementSystem.Properties.Resources.FindCurrency48;
            this.findCurrencyToolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.findCurrencyToolStripMenuItem1.Name = "findCurrencyToolStripMenuItem1";
            this.findCurrencyToolStripMenuItem1.Size = new System.Drawing.Size(212, 54);
            this.findCurrencyToolStripMenuItem1.Text = "Find Currency";
            this.findCurrencyToolStripMenuItem1.Click += new System.EventHandler(this.findCurrencyToolStripMenuItem1_Click);
            // 
            // updateRateToolStripMenuItem1
            // 
            this.updateRateToolStripMenuItem1.Image = global::BankManagementSystem.Properties.Resources.UpdateRate48;
            this.updateRateToolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.updateRateToolStripMenuItem1.Name = "updateRateToolStripMenuItem1";
            this.updateRateToolStripMenuItem1.Size = new System.Drawing.Size(212, 54);
            this.updateRateToolStripMenuItem1.Text = "Update Rate";
            this.updateRateToolStripMenuItem1.Click += new System.EventHandler(this.updateRateToolStripMenuItem1_Click);
            // 
            // currencyCalculatorToolStripMenuItem1
            // 
            this.currencyCalculatorToolStripMenuItem1.Image = global::BankManagementSystem.Properties.Resources.CurrencyCalculator48;
            this.currencyCalculatorToolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.currencyCalculatorToolStripMenuItem1.Name = "currencyCalculatorToolStripMenuItem1";
            this.currencyCalculatorToolStripMenuItem1.Size = new System.Drawing.Size(212, 54);
            this.currencyCalculatorToolStripMenuItem1.Text = "Currency Calculator";
            this.currencyCalculatorToolStripMenuItem1.Click += new System.EventHandler(this.currencyCalculatorToolStripMenuItem1_Click);
            // 
            // manageUsersToolStripMenuItem
            // 
            this.manageUsersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showUsersListToolStripMenuItem,
            this.addNewUserToolStripMenuItem,
            this.deleteUserToolStripMenuItem,
            this.updateUserToolStripMenuItem,
            this.findUserToolStripMenuItem});
            this.manageUsersToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.Users72;
            this.manageUsersToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.manageUsersToolStripMenuItem.Name = "manageUsersToolStripMenuItem";
            this.manageUsersToolStripMenuItem.Size = new System.Drawing.Size(165, 76);
            this.manageUsersToolStripMenuItem.Text = "Manage Users";
            // 
            // showUsersListToolStripMenuItem
            // 
            this.showUsersListToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.UserGroup48;
            this.showUsersListToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.showUsersListToolStripMenuItem.Name = "showUsersListToolStripMenuItem";
            this.showUsersListToolStripMenuItem.Size = new System.Drawing.Size(212, 54);
            this.showUsersListToolStripMenuItem.Text = "Show Users List";
            this.showUsersListToolStripMenuItem.Click += new System.EventHandler(this.showUsersListToolStripMenuItem_Click);
            // 
            // addNewUserToolStripMenuItem
            // 
            this.addNewUserToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.UserAdd48_1;
            this.addNewUserToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.addNewUserToolStripMenuItem.Name = "addNewUserToolStripMenuItem";
            this.addNewUserToolStripMenuItem.Size = new System.Drawing.Size(212, 54);
            this.addNewUserToolStripMenuItem.Text = "Add New User";
            this.addNewUserToolStripMenuItem.Click += new System.EventHandler(this.addNewUserToolStripMenuItem_Click);
            // 
            // deleteUserToolStripMenuItem
            // 
            this.deleteUserToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.UserDelete48_1;
            this.deleteUserToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.deleteUserToolStripMenuItem.Name = "deleteUserToolStripMenuItem";
            this.deleteUserToolStripMenuItem.Size = new System.Drawing.Size(212, 54);
            this.deleteUserToolStripMenuItem.Text = "Delete User";
            this.deleteUserToolStripMenuItem.Click += new System.EventHandler(this.deleteUserToolStripMenuItem_Click);
            // 
            // updateUserToolStripMenuItem
            // 
            this.updateUserToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.UserEdit48_1;
            this.updateUserToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.updateUserToolStripMenuItem.Name = "updateUserToolStripMenuItem";
            this.updateUserToolStripMenuItem.Size = new System.Drawing.Size(212, 54);
            this.updateUserToolStripMenuItem.Text = "Update User";
            this.updateUserToolStripMenuItem.Click += new System.EventHandler(this.updateUserToolStripMenuItem_Click);
            // 
            // findUserToolStripMenuItem
            // 
            this.findUserToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.UserFind48_1;
            this.findUserToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.findUserToolStripMenuItem.Name = "findUserToolStripMenuItem";
            this.findUserToolStripMenuItem.Size = new System.Drawing.Size(212, 54);
            this.findUserToolStripMenuItem.Text = "Find User";
            this.findUserToolStripMenuItem.Click += new System.EventHandler(this.findUserToolStripMenuItem_Click);
            // 
            // loginRegistersToolStripMenuItem
            // 
            this.loginRegistersToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.Registration72;
            this.loginRegistersToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.loginRegistersToolStripMenuItem.Name = "loginRegistersToolStripMenuItem";
            this.loginRegistersToolStripMenuItem.Size = new System.Drawing.Size(171, 76);
            this.loginRegistersToolStripMenuItem.Text = "Login Registers";
            this.loginRegistersToolStripMenuItem.Click += new System.EventHandler(this.loginRegistersToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Image = global::BankManagementSystem.Properties.Resources.Logout72;
            this.logoutToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(129, 76);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1351, 649);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // frmMainScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1351, 649);
            this.Controls.Add(this.lblShowDate2);
            this.Controls.Add(this.lblShowTime2);
            this.Controls.Add(this.lblShowUsername);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.pictureBox1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMainScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main Screen";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMainScreen_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblShowUsername;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblShowDate2;
        private System.Windows.Forms.Label lblShowTime2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem homeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showClientsListToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageUsersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loginRegistersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem currenciesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showUsersListToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listCurrenciesToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem findCurrencyToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem updateRateToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem currencyCalculatorToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem showClientsListToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem addNewClientToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem deleteClientToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem updateClientToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem findClientToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem transactionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem depositToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem withdrawToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem totalBalancesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem transferToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem transferLogsListToolStripMenuItem;
    }
}