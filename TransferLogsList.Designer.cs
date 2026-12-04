namespace BankManagementSystem
{
    partial class TransferLogsList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvTransferLogsList = new System.Windows.Forms.DataGridView();
            this.lblCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransferLogsList)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTransferLogsList
            // 
            this.dgvTransferLogsList.AllowDrop = true;
            this.dgvTransferLogsList.AllowUserToAddRows = false;
            this.dgvTransferLogsList.AllowUserToDeleteRows = false;
            this.dgvTransferLogsList.AllowUserToResizeColumns = false;
            this.dgvTransferLogsList.AllowUserToResizeRows = false;
            this.dgvTransferLogsList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTransferLogsList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransferLogsList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvTransferLogsList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvTransferLogsList.ColumnHeadersHeight = 35;
            this.dgvTransferLogsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTransferLogsList.EnableHeadersVisualStyles = false;
            this.dgvTransferLogsList.GridColor = System.Drawing.Color.Maroon;
            this.dgvTransferLogsList.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.dgvTransferLogsList.Location = new System.Drawing.Point(8, 136);
            this.dgvTransferLogsList.Name = "dgvTransferLogsList";
            this.dgvTransferLogsList.ReadOnly = true;
            this.dgvTransferLogsList.RowHeadersVisible = false;
            this.dgvTransferLogsList.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Navy;
            this.dgvTransferLogsList.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTransferLogsList.Size = new System.Drawing.Size(1337, 424);
            this.dgvTransferLogsList.TabIndex = 17;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblCount.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCount.Location = new System.Drawing.Point(12, 110);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(51, 18);
            this.lblCount.TabIndex = 24;
            this.lblCount.Text = "Count";
            // 
            // TransferLogsList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1357, 571);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.dgvTransferLogsList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TransferLogsList";
            this.Text = "Transfer Logs List";
            this.Load += new System.EventHandler(this.TransferLogsList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransferLogsList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTransferLogsList;
        private System.Windows.Forms.Label lblCount;
    }
}