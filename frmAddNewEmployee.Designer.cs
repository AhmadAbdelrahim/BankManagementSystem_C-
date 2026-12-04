namespace BankManagementSystem
{
    partial class frmAddNewEmployee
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
            this.lnklblSetImage = new System.Windows.Forms.LinkLabel();
            this.txtbPhone = new System.Windows.Forms.TextBox();
            this.txtbName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtbAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ckbAll = new System.Windows.Forms.CheckBox();
            this.ckbManageUsers = new System.Windows.Forms.CheckBox();
            this.ckbTransactions = new System.Windows.Forms.CheckBox();
            this.ckbFindClient = new System.Windows.Forms.CheckBox();
            this.ckbUpdateClient = new System.Windows.Forms.CheckBox();
            this.ckbDeleteClient = new System.Windows.Forms.CheckBox();
            this.ckbAddNewClien = new System.Windows.Forms.CheckBox();
            this.ckbClientList = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cPBar1 = new CircularProgressBar.CircularProgressBar();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtbUsername
            // 
            this.txtbUsername.Location = new System.Drawing.Point(91, 107);
            this.txtbUsername.MaxLength = 50;
            this.txtbUsername.Name = "txtbUsername";
            this.txtbUsername.Size = new System.Drawing.Size(302, 24);
            this.txtbUsername.TabIndex = 0;
            this.txtbUsername.TextChanged += new System.EventHandler(this.txtbUsername_TextChanged);
            this.txtbUsername.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbUsername_KeyPress);
            this.txtbUsername.Leave += new System.EventHandler(this.txtbUsername_Leave);
            this.txtbUsername.Validating += new System.ComponentModel.CancelEventHandler(this.txtbUsername_Validating);
            // 
            // txtbSalary
            // 
            this.txtbSalary.Location = new System.Drawing.Point(91, 347);
            this.txtbSalary.MaxLength = 6;
            this.txtbSalary.Name = "txtbSalary";
            this.txtbSalary.Size = new System.Drawing.Size(302, 24);
            this.txtbSalary.TabIndex = 5;
            this.txtbSalary.TextChanged += new System.EventHandler(this.txtbSalary_TextChanged);
            this.txtbSalary.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbSalary_KeyPress);
            this.txtbSalary.Leave += new System.EventHandler(this.txtbSalary_Leave);
            this.txtbSalary.Validating += new System.ComponentModel.CancelEventHandler(this.txtbSalary_Validating);
            // 
            // lblSalary
            // 
            this.lblSalary.AutoSize = true;
            this.lblSalary.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblSalary.Location = new System.Drawing.Point(41, 350);
            this.lblSalary.Margin = new System.Windows.Forms.Padding(0);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Size = new System.Drawing.Size(52, 18);
            this.lblSalary.TabIndex = 66;
            this.lblSalary.Text = "Salary:";
            // 
            // txtbPassword
            // 
            this.txtbPassword.Location = new System.Drawing.Point(91, 155);
            this.txtbPassword.MaxLength = 4;
            this.txtbPassword.Name = "txtbPassword";
            this.txtbPassword.Size = new System.Drawing.Size(302, 24);
            this.txtbPassword.TabIndex = 1;
            this.txtbPassword.TextChanged += new System.EventHandler(this.txtbPassword_TextChanged);
            this.txtbPassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbPassword_KeyPress);
            this.txtbPassword.Leave += new System.EventHandler(this.txtbPassword_Leave);
            this.txtbPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtbPassword_Validating);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblPassword.Location = new System.Drawing.Point(19, 158);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(0);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(74, 18);
            this.lblPassword.TabIndex = 65;
            this.lblPassword.Text = "Password:";
            // 
            // txtbEmail
            // 
            this.txtbEmail.Location = new System.Drawing.Point(91, 251);
            this.txtbEmail.MaxLength = 50;
            this.txtbEmail.Name = "txtbEmail";
            this.txtbEmail.Size = new System.Drawing.Size(302, 24);
            this.txtbEmail.TabIndex = 3;
            this.txtbEmail.TextChanged += new System.EventHandler(this.txtbEmail_TextChanged);
            this.txtbEmail.Leave += new System.EventHandler(this.txtbEmail_Leave);
            this.txtbEmail.Validating += new System.ComponentModel.CancelEventHandler(this.txtbEmail_Validating);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblEmail.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEmail.ImageKey = "(none)";
            this.lblEmail.Location = new System.Drawing.Point(47, 254);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(46, 18);
            this.lblEmail.TabIndex = 64;
            this.lblEmail.Text = "Email:";
            // 
            // lnklblRemove
            // 
            this.lnklblRemove.AutoSize = true;
            this.lnklblRemove.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lnklblRemove.Location = new System.Drawing.Point(517, 78);
            this.lnklblRemove.Name = "lnklblRemove";
            this.lnklblRemove.Size = new System.Drawing.Size(68, 18);
            this.lnklblRemove.TabIndex = 58;
            this.lnklblRemove.TabStop = true;
            this.lnklblRemove.Text = "Remove";
            this.lnklblRemove.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnklblRemove.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnklblRemove_LinkClicked);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(91, 523);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 33);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(303, 523);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 33);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lnklblSetImage
            // 
            this.lnklblSetImage.AutoSize = true;
            this.lnklblSetImage.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lnklblSetImage.Location = new System.Drawing.Point(412, 78);
            this.lnklblSetImage.Name = "lnklblSetImage";
            this.lnklblSetImage.Size = new System.Drawing.Size(84, 18);
            this.lnklblSetImage.TabIndex = 57;
            this.lnklblSetImage.TabStop = true;
            this.lnklblSetImage.Text = "Set Image";
            this.lnklblSetImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnklblSetImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnklblSetImage_LinkClicked);
            // 
            // txtbPhone
            // 
            this.txtbPhone.Location = new System.Drawing.Point(91, 299);
            this.txtbPhone.MaxLength = 11;
            this.txtbPhone.Name = "txtbPhone";
            this.txtbPhone.Size = new System.Drawing.Size(302, 24);
            this.txtbPhone.TabIndex = 4;
            this.txtbPhone.TextChanged += new System.EventHandler(this.txtbPhone_TextChanged);
            this.txtbPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbPhone_KeyPress);
            this.txtbPhone.Leave += new System.EventHandler(this.txtbPhone_Leave);
            this.txtbPhone.Validating += new System.ComponentModel.CancelEventHandler(this.txtbPhone_Validating);
            // 
            // txtbName
            // 
            this.txtbName.Location = new System.Drawing.Point(91, 203);
            this.txtbName.MaxLength = 50;
            this.txtbName.Name = "txtbName";
            this.txtbName.Size = new System.Drawing.Size(302, 24);
            this.txtbName.TabIndex = 2;
            this.txtbName.TextChanged += new System.EventHandler(this.txtbName_TextChanged);
            this.txtbName.Leave += new System.EventHandler(this.txtbName_Leave);
            this.txtbName.Validating += new System.ComponentModel.CancelEventHandler(this.txtbName_Validating);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblPhone.Location = new System.Drawing.Point(40, 302);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(53, 18);
            this.lblPhone.TabIndex = 62;
            this.lblPhone.Text = "Phone:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblName.Location = new System.Drawing.Point(41, 206);
            this.lblName.Margin = new System.Windows.Forms.Padding(0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(52, 18);
            this.lblName.TabIndex = 61;
            this.lblName.Text = "Name:";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblUsername.Location = new System.Drawing.Point(5, 110);
            this.lblUsername.Margin = new System.Windows.Forms.Padding(0);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(88, 18);
            this.lblUsername.TabIndex = 60;
            this.lblUsername.Text = "Username:";
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblMode.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblMode.Location = new System.Drawing.Point(186, 27);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(182, 22);
            this.lblMode.TabIndex = 59;
            this.lblMode.Text = "Add New Employee";
            this.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(419, 108);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(157, 170);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 63;
            this.pictureBox1.TabStop = false;
            // 
            // txtbAddress
            // 
            this.txtbAddress.Location = new System.Drawing.Point(91, 395);
            this.txtbAddress.MaxLength = 50;
            this.txtbAddress.Name = "txtbAddress";
            this.txtbAddress.Size = new System.Drawing.Size(302, 24);
            this.txtbAddress.TabIndex = 6;
            this.txtbAddress.TextChanged += new System.EventHandler(this.txtbAddress_TextChanged);
            this.txtbAddress.Leave += new System.EventHandler(this.txtbAddress_Leave);
            this.txtbAddress.Validating += new System.ComponentModel.CancelEventHandler(this.txtbAddress_Validating);
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblAddress.Location = new System.Drawing.Point(28, 398);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(65, 18);
            this.lblAddress.TabIndex = 68;
            this.lblAddress.Text = "Address:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ckbAll);
            this.groupBox1.Controls.Add(this.ckbManageUsers);
            this.groupBox1.Controls.Add(this.ckbTransactions);
            this.groupBox1.Controls.Add(this.ckbFindClient);
            this.groupBox1.Controls.Add(this.ckbUpdateClient);
            this.groupBox1.Controls.Add(this.ckbDeleteClient);
            this.groupBox1.Controls.Add(this.ckbAddNewClien);
            this.groupBox1.Controls.Add(this.ckbClientList);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8F);
            this.groupBox1.Location = new System.Drawing.Point(91, 438);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(485, 52);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            // 
            // ckbAll
            // 
            this.ckbAll.AutoSize = true;
            this.ckbAll.Font = new System.Drawing.Font("Tahoma", 8F);
            this.ckbAll.Location = new System.Drawing.Point(389, 31);
            this.ckbAll.Name = "ckbAll";
            this.ckbAll.Size = new System.Drawing.Size(37, 17);
            this.ckbAll.TabIndex = 7;
            this.ckbAll.Text = "All";
            this.ckbAll.UseVisualStyleBackColor = true;
            this.ckbAll.CheckedChanged += new System.EventHandler(this.ckbAll_CheckedChanged);
            // 
            // ckbManageUsers
            // 
            this.ckbManageUsers.AutoSize = true;
            this.ckbManageUsers.Font = new System.Drawing.Font("Tahoma", 8F);
            this.ckbManageUsers.Location = new System.Drawing.Point(259, 31);
            this.ckbManageUsers.Name = "ckbManageUsers";
            this.ckbManageUsers.Size = new System.Drawing.Size(94, 17);
            this.ckbManageUsers.TabIndex = 6;
            this.ckbManageUsers.Text = "Manage Users";
            this.ckbManageUsers.UseVisualStyleBackColor = true;
            // 
            // ckbTransactions
            // 
            this.ckbTransactions.AutoSize = true;
            this.ckbTransactions.Font = new System.Drawing.Font("Tahoma", 8F);
            this.ckbTransactions.Location = new System.Drawing.Point(121, 31);
            this.ckbTransactions.Name = "ckbTransactions";
            this.ckbTransactions.Size = new System.Drawing.Size(87, 17);
            this.ckbTransactions.TabIndex = 5;
            this.ckbTransactions.Text = "Transactions";
            this.ckbTransactions.UseVisualStyleBackColor = true;
            // 
            // ckbFindClient
            // 
            this.ckbFindClient.AutoSize = true;
            this.ckbFindClient.Font = new System.Drawing.Font("Tahoma", 8F);
            this.ckbFindClient.Location = new System.Drawing.Point(6, 31);
            this.ckbFindClient.Name = "ckbFindClient";
            this.ckbFindClient.Size = new System.Drawing.Size(76, 17);
            this.ckbFindClient.TabIndex = 4;
            this.ckbFindClient.Text = "Find Client";
            this.ckbFindClient.UseVisualStyleBackColor = true;
            // 
            // ckbUpdateClient
            // 
            this.ckbUpdateClient.AutoSize = true;
            this.ckbUpdateClient.Font = new System.Drawing.Font("Tahoma", 8F);
            this.ckbUpdateClient.Location = new System.Drawing.Point(389, 9);
            this.ckbUpdateClient.Name = "ckbUpdateClient";
            this.ckbUpdateClient.Size = new System.Drawing.Size(91, 17);
            this.ckbUpdateClient.TabIndex = 3;
            this.ckbUpdateClient.Text = "Update Client";
            this.ckbUpdateClient.UseVisualStyleBackColor = true;
            // 
            // ckbDeleteClient
            // 
            this.ckbDeleteClient.AutoSize = true;
            this.ckbDeleteClient.Font = new System.Drawing.Font("Tahoma", 8F);
            this.ckbDeleteClient.Location = new System.Drawing.Point(259, 9);
            this.ckbDeleteClient.Name = "ckbDeleteClient";
            this.ckbDeleteClient.Size = new System.Drawing.Size(87, 17);
            this.ckbDeleteClient.TabIndex = 2;
            this.ckbDeleteClient.Text = "Delete Client";
            this.ckbDeleteClient.UseVisualStyleBackColor = true;
            // 
            // ckbAddNewClien
            // 
            this.ckbAddNewClien.AutoSize = true;
            this.ckbAddNewClien.Font = new System.Drawing.Font("Tahoma", 8F);
            this.ckbAddNewClien.Location = new System.Drawing.Point(121, 9);
            this.ckbAddNewClien.Name = "ckbAddNewClien";
            this.ckbAddNewClien.Size = new System.Drawing.Size(95, 17);
            this.ckbAddNewClien.TabIndex = 1;
            this.ckbAddNewClien.Text = "Add New Clien";
            this.ckbAddNewClien.UseVisualStyleBackColor = true;
            // 
            // ckbClientList
            // 
            this.ckbClientList.AutoSize = true;
            this.ckbClientList.Font = new System.Drawing.Font("Tahoma", 8F);
            this.ckbClientList.Location = new System.Drawing.Point(6, 9);
            this.ckbClientList.Name = "ckbClientList";
            this.ckbClientList.Size = new System.Drawing.Size(72, 17);
            this.ckbClientList.TabIndex = 0;
            this.ckbClientList.Text = "Client List";
            this.ckbClientList.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 11F);
            this.label1.Location = new System.Drawing.Point(5, 455);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 18);
            this.label1.TabIndex = 70;
            this.label1.Text = "Permissions:";
            // 
            // cPBar1
            // 
            this.cPBar1.AnimationFunction = WinFormAnimation.KnownAnimationFunctions.Liner;
            this.cPBar1.AnimationSpeed = 500;
            this.cPBar1.BackColor = System.Drawing.Color.Transparent;
            this.cPBar1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.cPBar1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cPBar1.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.cPBar1.InnerMargin = 2;
            this.cPBar1.InnerWidth = -1;
            this.cPBar1.Location = new System.Drawing.Point(451, 326);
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
            this.cPBar1.TabIndex = 72;
            this.cPBar1.TextMargin = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.cPBar1.Value = 68;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmAddNewEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 582);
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
            this.Controls.Add(this.lblMode);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmAddNewEmployee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add/Edit Employee";
            this.Load += new System.EventHandler(this.frmAddNewEmployee_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.TextBox txtbAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox ckbClientList;
        private System.Windows.Forms.CheckBox ckbUpdateClient;
        private System.Windows.Forms.CheckBox ckbDeleteClient;
        private System.Windows.Forms.CheckBox ckbAddNewClien;
        private System.Windows.Forms.CheckBox ckbAll;
        private System.Windows.Forms.CheckBox ckbManageUsers;
        private System.Windows.Forms.CheckBox ckbTransactions;
        private System.Windows.Forms.CheckBox ckbFindClient;
        private System.Windows.Forms.Label label1;
        private CircularProgressBar.CircularProgressBar cPBar1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}