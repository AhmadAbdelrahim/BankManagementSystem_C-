namespace BankManagementSystem
{
    partial class frmAddNewClient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddNewClient));
            this.lnklblRemove = new System.Windows.Forms.LinkLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lnklblSetImage = new System.Windows.Forms.LinkLabel();
            this.txtbPhone = new System.Windows.Forms.TextBox();
            this.txtbName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblContactID = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.txtbEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtbPincode = new System.Windows.Forms.TextBox();
            this.lblPincode = new System.Windows.Forms.Label();
            this.txtbBalance = new System.Windows.Forms.TextBox();
            this.lblBalance = new System.Windows.Forms.Label();
            this.txtbAccountNumber = new System.Windows.Forms.TextBox();
            this.erPAccNo = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.erPAccNo)).BeginInit();
            this.SuspendLayout();
            // 
            // lnklblRemove
            // 
            this.lnklblRemove.AutoSize = true;
            this.lnklblRemove.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lnklblRemove.Location = new System.Drawing.Point(516, 78);
            this.lnklblRemove.Name = "lnklblRemove";
            this.lnklblRemove.Size = new System.Drawing.Size(68, 18);
            this.lnklblRemove.TabIndex = 9;
            this.lnklblRemove.TabStop = true;
            this.lnklblRemove.Text = "Remove";
            this.lnklblRemove.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnklblRemove.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnklblRemove_LinkClicked);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(125, 426);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 33);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(277, 426);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 33);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(418, 108);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(157, 170);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 40;
            this.pictureBox1.TabStop = false;
            // 
            // lnklblSetImage
            // 
            this.lnklblSetImage.AutoSize = true;
            this.lnklblSetImage.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lnklblSetImage.Location = new System.Drawing.Point(411, 78);
            this.lnklblSetImage.Name = "lnklblSetImage";
            this.lnklblSetImage.Size = new System.Drawing.Size(84, 18);
            this.lnklblSetImage.TabIndex = 8;
            this.lnklblSetImage.TabStop = true;
            this.lnklblSetImage.Text = "Set Image";
            this.lnklblSetImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnklblSetImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnklblSetImage_LinkClicked);
            // 
            // txtbPhone
            // 
            this.txtbPhone.Location = new System.Drawing.Point(125, 316);
            this.txtbPhone.MaxLength = 11;
            this.txtbPhone.Name = "txtbPhone";
            this.txtbPhone.Size = new System.Drawing.Size(242, 24);
            this.txtbPhone.TabIndex = 4;
            this.txtbPhone.TextChanged += new System.EventHandler(this.txtbPhone_TextChanged);
            this.txtbPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbPhone_KeyPress);
            this.txtbPhone.Leave += new System.EventHandler(this.txtbPhone_Leave);
            this.txtbPhone.Validating += new System.ComponentModel.CancelEventHandler(this.txtbPhone_Validating);
            // 
            // txtbName
            // 
            this.txtbName.Location = new System.Drawing.Point(125, 212);
            this.txtbName.Name = "txtbName";
            this.txtbName.Size = new System.Drawing.Size(242, 24);
            this.txtbName.TabIndex = 2;
            this.txtbName.TextChanged += new System.EventHandler(this.txtbName_TextChanged);
            this.txtbName.Leave += new System.EventHandler(this.txtbName_Leave);
            this.txtbName.Validating += new System.ComponentModel.CancelEventHandler(this.txtbName_Validating);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblPhone.Location = new System.Drawing.Point(19, 318);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(48, 18);
            this.lblPhone.TabIndex = 27;
            this.lblPhone.Text = "Phone";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblName.Location = new System.Drawing.Point(19, 214);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(47, 18);
            this.lblName.TabIndex = 24;
            this.lblName.Text = "Name";
            // 
            // lblContactID
            // 
            this.lblContactID.AutoSize = true;
            this.lblContactID.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblContactID.Location = new System.Drawing.Point(19, 110);
            this.lblContactID.Name = "lblContactID";
            this.lblContactID.Size = new System.Drawing.Size(88, 18);
            this.lblContactID.TabIndex = 23;
            this.lblContactID.Text = "AccountNo";
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblMode.Location = new System.Drawing.Point(211, 22);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(147, 22);
            this.lblMode.TabIndex = 22;
            this.lblMode.Text = "Add New Client";
            this.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtbEmail
            // 
            this.txtbEmail.Location = new System.Drawing.Point(125, 264);
            this.txtbEmail.Name = "txtbEmail";
            this.txtbEmail.Size = new System.Drawing.Size(242, 24);
            this.txtbEmail.TabIndex = 3;
            this.txtbEmail.TextChanged += new System.EventHandler(this.txtbEmail_TextChanged);
            this.txtbEmail.Leave += new System.EventHandler(this.txtbEmail_Leave);
            this.txtbEmail.Validating += new System.ComponentModel.CancelEventHandler(this.txtbEmail_Validating);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblEmail.Location = new System.Drawing.Point(19, 266);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(41, 18);
            this.lblEmail.TabIndex = 44;
            this.lblEmail.Text = "Email";
            // 
            // txtbPincode
            // 
            this.txtbPincode.Location = new System.Drawing.Point(125, 160);
            this.txtbPincode.MaxLength = 4;
            this.txtbPincode.Name = "txtbPincode";
            this.txtbPincode.Size = new System.Drawing.Size(242, 24);
            this.txtbPincode.TabIndex = 1;
            this.txtbPincode.TextChanged += new System.EventHandler(this.txtbPincode_TextChanged);
            this.txtbPincode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbPincode_KeyPress);
            this.txtbPincode.Leave += new System.EventHandler(this.txtbPincode_Leave);
            this.txtbPincode.Validating += new System.ComponentModel.CancelEventHandler(this.txtbPincode_Validating);
            // 
            // lblPincode
            // 
            this.lblPincode.AutoSize = true;
            this.lblPincode.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblPincode.Location = new System.Drawing.Point(19, 162);
            this.lblPincode.Name = "lblPincode";
            this.lblPincode.Size = new System.Drawing.Size(57, 18);
            this.lblPincode.TabIndex = 46;
            this.lblPincode.Text = "Pincode";
            // 
            // txtbBalance
            // 
            this.txtbBalance.Location = new System.Drawing.Point(125, 368);
            this.txtbBalance.Name = "txtbBalance";
            this.txtbBalance.Size = new System.Drawing.Size(242, 24);
            this.txtbBalance.TabIndex = 5;
            this.txtbBalance.TextChanged += new System.EventHandler(this.txtbBalance_TextChanged);
            this.txtbBalance.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbBalance_KeyPress);
            this.txtbBalance.Validating += new System.ComponentModel.CancelEventHandler(this.txtbBalance_Validating);
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblBalance.Location = new System.Drawing.Point(21, 370);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(58, 18);
            this.lblBalance.TabIndex = 48;
            this.lblBalance.Text = "Balance";
            // 
            // txtbAccountNumber
            // 
            this.txtbAccountNumber.Location = new System.Drawing.Point(125, 108);
            this.txtbAccountNumber.MaxLength = 4;
            this.txtbAccountNumber.Name = "txtbAccountNumber";
            this.txtbAccountNumber.Size = new System.Drawing.Size(242, 24);
            this.txtbAccountNumber.TabIndex = 0;
            this.txtbAccountNumber.TextChanged += new System.EventHandler(this.txtbAccountNumber_TextChanged);
            this.txtbAccountNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbAccountNumber_KeyPress);
            this.txtbAccountNumber.Leave += new System.EventHandler(this.txtbAccountNumber_Leave);
            this.txtbAccountNumber.Validating += new System.ComponentModel.CancelEventHandler(this.txtbAccountNumber_Validating);
            // 
            // erPAccNo
            // 
            this.erPAccNo.ContainerControl = this;
            // 
            // frmAddNewClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 509);
            this.Controls.Add(this.txtbAccountNumber);
            this.Controls.Add(this.txtbBalance);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.txtbPincode);
            this.Controls.Add(this.lblPincode);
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
            this.Controls.Add(this.lblContactID);
            this.Controls.Add(this.lblMode);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmAddNewClient";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add/Edit Client";
            this.Load += new System.EventHandler(this.frmAddNewClient_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.erPAccNo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel lnklblRemove;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.LinkLabel lnklblSetImage;
        private System.Windows.Forms.TextBox txtbPhone;
        private System.Windows.Forms.TextBox txtbName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblContactID;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.TextBox txtbEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtbPincode;
        private System.Windows.Forms.Label lblPincode;
        private System.Windows.Forms.TextBox txtbBalance;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.TextBox txtbAccountNumber;
        private System.Windows.Forms.ErrorProvider erPAccNo;
    }
}