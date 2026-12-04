namespace BankManagementSystem
{
    partial class AddNewUser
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
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.cPBar1 = new CircularProgressBar.CircularProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ckbAll = new System.Windows.Forms.CheckBox();
            this.ckbManageUsers = new System.Windows.Forms.CheckBox();
            this.ckbTransactions = new System.Windows.Forms.CheckBox();
            this.ckbFindClient = new System.Windows.Forms.CheckBox();
            this.ckbUpdateClient = new System.Windows.Forms.CheckBox();
            this.ckbDeleteClient = new System.Windows.Forms.CheckBox();
            this.ckbAddNewClien = new System.Windows.Forms.CheckBox();
            this.ckbClientList = new System.Windows.Forms.CheckBox();
            this.txtbAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtbUsername = new System.Windows.Forms.TextBox();
            this.txtbSalary = new System.Windows.Forms.TextBox();
            this.lblSalary = new System.Windows.Forms.Label();
            this.txtbPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtbEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lnklblRemove = new System.Windows.Forms.LinkLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lnklblSetImage = new System.Windows.Forms.LinkLabel();
            this.txtbPhone = new System.Windows.Forms.TextBox();
            this.txtbName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.ckbLoginRegisters = new System.Windows.Forms.CheckBox();
            this.ckbCurrencies = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // cPBar1
            // 
            this.cPBar1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cPBar1.AnimationFunction = WinFormAnimation.KnownAnimationFunctions.Liner;
            this.cPBar1.AnimationSpeed = 500;
            this.cPBar1.BackColor = System.Drawing.Color.Transparent;
            this.cPBar1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.cPBar1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cPBar1.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.cPBar1.InnerMargin = 2;
            this.cPBar1.InnerWidth = -1;
            this.cPBar1.Location = new System.Drawing.Point(677, 356);
            this.cPBar1.MarqueeAnimationSpeed = 2000;
            this.cPBar1.Name = "cPBar1";
            this.cPBar1.OuterColor = System.Drawing.Color.Gray;
            this.cPBar1.OuterMargin = -25;
            this.cPBar1.OuterWidth = 26;
            this.cPBar1.ProgressColor = System.Drawing.Color.Lime;
            this.cPBar1.ProgressWidth = 12;
            this.cPBar1.SecondaryFont = new System.Drawing.Font("Tahoma", 10F);
            this.cPBar1.Size = new System.Drawing.Size(90, 90);
            this.cPBar1.StartAngle = 270;
            this.cPBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.cPBar1.SubscriptColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.cPBar1.SubscriptMargin = new System.Windows.Forms.Padding(10, -35, 0, 0);
            this.cPBar1.SubscriptText = "";
            this.cPBar1.SuperscriptColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.cPBar1.SuperscriptMargin = new System.Windows.Forms.Padding(10, 35, 0, 0);
            this.cPBar1.SuperscriptText = "°C";
            this.cPBar1.TabIndex = 141;
            this.cPBar1.TextMargin = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.cPBar1.Value = 68;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 11F);
            this.label1.Location = new System.Drawing.Point(55, 524);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 23);
            this.label1.TabIndex = 140;
            this.label1.Text = "Permissions:";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox1.Controls.Add(this.ckbCurrencies);
            this.groupBox1.Controls.Add(this.ckbLoginRegisters);
            this.groupBox1.Controls.Add(this.ckbAll);
            this.groupBox1.Controls.Add(this.ckbManageUsers);
            this.groupBox1.Controls.Add(this.ckbTransactions);
            this.groupBox1.Controls.Add(this.ckbFindClient);
            this.groupBox1.Controls.Add(this.ckbUpdateClient);
            this.groupBox1.Controls.Add(this.ckbDeleteClient);
            this.groupBox1.Controls.Add(this.ckbAddNewClien);
            this.groupBox1.Controls.Add(this.ckbClientList);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(172, 507);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(636, 116);
            this.groupBox1.TabIndex = 126;
            this.groupBox1.TabStop = false;
            // 
            // ckbAll
            // 
            this.ckbAll.AutoSize = true;
            this.ckbAll.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbAll.Location = new System.Drawing.Point(6, 17);
            this.ckbAll.Name = "ckbAll";
            this.ckbAll.Size = new System.Drawing.Size(51, 25);
            this.ckbAll.TabIndex = 7;
            this.ckbAll.Text = "All";
            this.ckbAll.UseVisualStyleBackColor = true;
            this.ckbAll.CheckedChanged += new System.EventHandler(this.ckbAll_CheckedChanged);
            // 
            // ckbManageUsers
            // 
            this.ckbManageUsers.AutoSize = true;
            this.ckbManageUsers.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbManageUsers.Location = new System.Drawing.Point(497, 49);
            this.ckbManageUsers.Name = "ckbManageUsers";
            this.ckbManageUsers.Size = new System.Drawing.Size(137, 25);
            this.ckbManageUsers.TabIndex = 6;
            this.ckbManageUsers.Text = "Manage Users";
            this.ckbManageUsers.UseVisualStyleBackColor = true;
            // 
            // ckbTransactions
            // 
            this.ckbTransactions.AutoSize = true;
            this.ckbTransactions.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbTransactions.Location = new System.Drawing.Point(282, 49);
            this.ckbTransactions.Name = "ckbTransactions";
            this.ckbTransactions.Size = new System.Drawing.Size(127, 25);
            this.ckbTransactions.TabIndex = 5;
            this.ckbTransactions.Text = "Transactions";
            this.ckbTransactions.UseVisualStyleBackColor = true;
            // 
            // ckbFindClient
            // 
            this.ckbFindClient.AutoSize = true;
            this.ckbFindClient.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbFindClient.Location = new System.Drawing.Point(98, 49);
            this.ckbFindClient.Name = "ckbFindClient";
            this.ckbFindClient.Size = new System.Drawing.Size(110, 25);
            this.ckbFindClient.TabIndex = 4;
            this.ckbFindClient.Text = "Find Client";
            this.ckbFindClient.UseVisualStyleBackColor = true;
            // 
            // ckbUpdateClient
            // 
            this.ckbUpdateClient.AutoSize = true;
            this.ckbUpdateClient.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbUpdateClient.Location = new System.Drawing.Point(98, 80);
            this.ckbUpdateClient.Name = "ckbUpdateClient";
            this.ckbUpdateClient.Size = new System.Drawing.Size(132, 25);
            this.ckbUpdateClient.TabIndex = 3;
            this.ckbUpdateClient.Text = "Update Client";
            this.ckbUpdateClient.UseVisualStyleBackColor = true;
            // 
            // ckbDeleteClient
            // 
            this.ckbDeleteClient.AutoSize = true;
            this.ckbDeleteClient.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbDeleteClient.Location = new System.Drawing.Point(497, 17);
            this.ckbDeleteClient.Name = "ckbDeleteClient";
            this.ckbDeleteClient.Size = new System.Drawing.Size(128, 25);
            this.ckbDeleteClient.TabIndex = 2;
            this.ckbDeleteClient.Text = "Delete Client";
            this.ckbDeleteClient.UseVisualStyleBackColor = true;
            // 
            // ckbAddNewClien
            // 
            this.ckbAddNewClien.AutoSize = true;
            this.ckbAddNewClien.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbAddNewClien.Location = new System.Drawing.Point(282, 17);
            this.ckbAddNewClien.Name = "ckbAddNewClien";
            this.ckbAddNewClien.Size = new System.Drawing.Size(140, 25);
            this.ckbAddNewClien.TabIndex = 1;
            this.ckbAddNewClien.Text = "Add New Clien";
            this.ckbAddNewClien.UseVisualStyleBackColor = true;
            // 
            // ckbClientList
            // 
            this.ckbClientList.AutoSize = true;
            this.ckbClientList.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbClientList.Location = new System.Drawing.Point(98, 17);
            this.ckbClientList.Name = "ckbClientList";
            this.ckbClientList.Size = new System.Drawing.Size(105, 25);
            this.ckbClientList.TabIndex = 0;
            this.ckbClientList.Text = "Client List";
            this.ckbClientList.UseVisualStyleBackColor = true;
            // 
            // txtbAddress
            // 
            this.txtbAddress.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtbAddress.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbAddress.Location = new System.Drawing.Point(172, 470);
            this.txtbAddress.MaxLength = 50;
            this.txtbAddress.Name = "txtbAddress";
            this.txtbAddress.Size = new System.Drawing.Size(387, 29);
            this.txtbAddress.TabIndex = 125;
            this.txtbAddress.TextChanged += new System.EventHandler(this.txtbAddress_TextChanged);
            this.txtbAddress.Leave += new System.EventHandler(this.txtbAddress_Leave);
            this.txtbAddress.Validating += new System.ComponentModel.CancelEventHandler(this.txtbAddress_Validating);
            // 
            // lblAddress
            // 
            this.lblAddress.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblAddress.Location = new System.Drawing.Point(85, 473);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(83, 23);
            this.lblAddress.TabIndex = 139;
            this.lblAddress.Text = "Address:";
            // 
            // txtbUsername
            // 
            this.txtbUsername.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtbUsername.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbUsername.Location = new System.Drawing.Point(172, 134);
            this.txtbUsername.MaxLength = 50;
            this.txtbUsername.Name = "txtbUsername";
            this.txtbUsername.Size = new System.Drawing.Size(387, 29);
            this.txtbUsername.TabIndex = 119;
            this.txtbUsername.TextChanged += new System.EventHandler(this.txtbUsername_TextChanged);
            this.txtbUsername.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbUsername_KeyPress);
            this.txtbUsername.Leave += new System.EventHandler(this.txtbUsername_Leave);
            this.txtbUsername.Validating += new System.ComponentModel.CancelEventHandler(this.txtbUsername_Validating);
            // 
            // txtbSalary
            // 
            this.txtbSalary.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtbSalary.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbSalary.Location = new System.Drawing.Point(172, 414);
            this.txtbSalary.MaxLength = 6;
            this.txtbSalary.Name = "txtbSalary";
            this.txtbSalary.Size = new System.Drawing.Size(387, 29);
            this.txtbSalary.TabIndex = 124;
            this.txtbSalary.TextChanged += new System.EventHandler(this.txtbSalary_TextChanged);
            this.txtbSalary.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbSalary_KeyPress);
            this.txtbSalary.Leave += new System.EventHandler(this.txtbSalary_Leave);
            this.txtbSalary.Validating += new System.ComponentModel.CancelEventHandler(this.txtbSalary_Validating);
            // 
            // lblSalary
            // 
            this.lblSalary.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblSalary.AutoSize = true;
            this.lblSalary.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblSalary.Location = new System.Drawing.Point(100, 417);
            this.lblSalary.Margin = new System.Windows.Forms.Padding(0);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Size = new System.Drawing.Size(68, 23);
            this.lblSalary.TabIndex = 138;
            this.lblSalary.Text = "Salary:";
            // 
            // txtbPassword
            // 
            this.txtbPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtbPassword.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbPassword.Location = new System.Drawing.Point(172, 190);
            this.txtbPassword.MaxLength = 4;
            this.txtbPassword.Name = "txtbPassword";
            this.txtbPassword.Size = new System.Drawing.Size(387, 29);
            this.txtbPassword.TabIndex = 120;
            this.txtbPassword.TextChanged += new System.EventHandler(this.txtbPassword_TextChanged);
            this.txtbPassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbPassword_KeyPress);
            this.txtbPassword.Leave += new System.EventHandler(this.txtbPassword_Leave);
            this.txtbPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtbPassword_Validating);
            // 
            // lblPassword
            // 
            this.lblPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblPassword.Location = new System.Drawing.Point(73, 193);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(0);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(95, 23);
            this.lblPassword.TabIndex = 137;
            this.lblPassword.Text = "Password:";
            // 
            // txtbEmail
            // 
            this.txtbEmail.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtbEmail.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbEmail.Location = new System.Drawing.Point(172, 302);
            this.txtbEmail.MaxLength = 50;
            this.txtbEmail.Name = "txtbEmail";
            this.txtbEmail.Size = new System.Drawing.Size(387, 29);
            this.txtbEmail.TabIndex = 122;
            this.txtbEmail.TextChanged += new System.EventHandler(this.txtbEmail_TextChanged);
            this.txtbEmail.Leave += new System.EventHandler(this.txtbEmail_Leave);
            this.txtbEmail.Validating += new System.ComponentModel.CancelEventHandler(this.txtbEmail_Validating);
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblEmail.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEmail.ImageKey = "(none)";
            this.lblEmail.Location = new System.Drawing.Point(106, 305);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(62, 23);
            this.lblEmail.TabIndex = 136;
            this.lblEmail.Text = "Email:";
            // 
            // lnklblRemove
            // 
            this.lnklblRemove.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lnklblRemove.AutoSize = true;
            this.lnklblRemove.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lnklblRemove.Location = new System.Drawing.Point(744, 129);
            this.lnklblRemove.Name = "lnklblRemove";
            this.lnklblRemove.Size = new System.Drawing.Size(79, 21);
            this.lnklblRemove.TabIndex = 130;
            this.lnklblRemove.TabStop = true;
            this.lnklblRemove.Text = "Remove";
            this.lnklblRemove.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lnklblRemove.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnklblRemove_LinkClicked);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(172, 648);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 33);
            this.btnClose.TabIndex = 128;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(469, 648);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 33);
            this.btnSave.TabIndex = 127;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBox1.Location = new System.Drawing.Point(636, 159);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(172, 170);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 135;
            this.pictureBox1.TabStop = false;
            // 
            // lnklblSetImage
            // 
            this.lnklblSetImage.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lnklblSetImage.AutoSize = true;
            this.lnklblSetImage.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lnklblSetImage.Location = new System.Drawing.Point(632, 129);
            this.lnklblSetImage.Name = "lnklblSetImage";
            this.lnklblSetImage.Size = new System.Drawing.Size(98, 21);
            this.lnklblSetImage.TabIndex = 129;
            this.lnklblSetImage.TabStop = true;
            this.lnklblSetImage.Text = "Set Image";
            this.lnklblSetImage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lnklblSetImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnklblSetImage_LinkClicked);
            // 
            // txtbPhone
            // 
            this.txtbPhone.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtbPhone.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbPhone.Location = new System.Drawing.Point(172, 358);
            this.txtbPhone.MaxLength = 11;
            this.txtbPhone.Name = "txtbPhone";
            this.txtbPhone.Size = new System.Drawing.Size(387, 29);
            this.txtbPhone.TabIndex = 123;
            this.txtbPhone.TextChanged += new System.EventHandler(this.txtbPhone_TextChanged);
            this.txtbPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbPhone_KeyPress);
            this.txtbPhone.Leave += new System.EventHandler(this.txtbPhone_Leave);
            this.txtbPhone.Validating += new System.ComponentModel.CancelEventHandler(this.txtbPhone_Validating);
            // 
            // txtbName
            // 
            this.txtbName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtbName.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbName.Location = new System.Drawing.Point(172, 246);
            this.txtbName.MaxLength = 50;
            this.txtbName.Name = "txtbName";
            this.txtbName.Size = new System.Drawing.Size(387, 29);
            this.txtbName.TabIndex = 121;
            this.txtbName.TextChanged += new System.EventHandler(this.txtbName_TextChanged);
            this.txtbName.Leave += new System.EventHandler(this.txtbName_Leave);
            this.txtbName.Validating += new System.ComponentModel.CancelEventHandler(this.txtbName_Validating);
            // 
            // lblPhone
            // 
            this.lblPhone.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblPhone.Location = new System.Drawing.Point(99, 361);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(69, 23);
            this.lblPhone.TabIndex = 134;
            this.lblPhone.Text = "Phone:";
            // 
            // lblName
            // 
            this.lblName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblName.Location = new System.Drawing.Point(102, 249);
            this.lblName.Margin = new System.Windows.Forms.Padding(0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(66, 23);
            this.lblName.TabIndex = 133;
            this.lblName.Text = "Name:";
            // 
            // lblUsername
            // 
            this.lblUsername.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblUsername.Location = new System.Drawing.Point(56, 137);
            this.lblUsername.Margin = new System.Windows.Forms.Padding(0);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(112, 23);
            this.lblUsername.TabIndex = 132;
            this.lblUsername.Text = "Username:";
            // 
            // ckbLoginRegisters
            // 
            this.ckbLoginRegisters.AutoSize = true;
            this.ckbLoginRegisters.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbLoginRegisters.Location = new System.Drawing.Point(282, 80);
            this.ckbLoginRegisters.Name = "ckbLoginRegisters";
            this.ckbLoginRegisters.Size = new System.Drawing.Size(146, 25);
            this.ckbLoginRegisters.TabIndex = 8;
            this.ckbLoginRegisters.Text = "Login Registers";
            this.ckbLoginRegisters.UseVisualStyleBackColor = true;
            // 
            // ckbCurrencies
            // 
            this.ckbCurrencies.AutoSize = true;
            this.ckbCurrencies.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbCurrencies.Location = new System.Drawing.Point(497, 80);
            this.ckbCurrencies.Name = "ckbCurrencies";
            this.ckbCurrencies.Size = new System.Drawing.Size(110, 25);
            this.ckbCurrencies.TabIndex = 9;
            this.ckbCurrencies.Text = "Currencies";
            this.ckbCurrencies.UseVisualStyleBackColor = true;
            // 
            // AddNewUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(881, 723);
            this.Controls.Add(this.cPBar1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtbAddress);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtbUsername);
            this.Controls.Add(this.txtbSalary);
            this.Controls.Add(this.lblSalary);
            this.Controls.Add(this.txtbPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtbEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lnklblRemove);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lnklblSetImage);
            this.Controls.Add(this.txtbPhone);
            this.Controls.Add(this.txtbName);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblUsername);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AddNewUser";
            this.Text = "Form12";
            this.Load += new System.EventHandler(this.Form12_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private CircularProgressBar.CircularProgressBar cPBar1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox ckbAll;
        private System.Windows.Forms.CheckBox ckbManageUsers;
        private System.Windows.Forms.CheckBox ckbTransactions;
        private System.Windows.Forms.CheckBox ckbFindClient;
        private System.Windows.Forms.CheckBox ckbUpdateClient;
        private System.Windows.Forms.CheckBox ckbDeleteClient;
        private System.Windows.Forms.CheckBox ckbAddNewClien;
        private System.Windows.Forms.CheckBox ckbClientList;
        private System.Windows.Forms.TextBox txtbAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtbUsername;
        private System.Windows.Forms.TextBox txtbSalary;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.TextBox txtbPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtbEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.LinkLabel lnklblRemove;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.LinkLabel lnklblSetImage;
        private System.Windows.Forms.TextBox txtbPhone;
        private System.Windows.Forms.TextBox txtbName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.CheckBox ckbLoginRegisters;
        private System.Windows.Forms.CheckBox ckbCurrencies;
    }
}