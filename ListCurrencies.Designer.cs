namespace BankManagementSystem
{
    partial class ListCurrencies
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
            this.dgvListCurrencies = new System.Windows.Forms.DataGridView();
            this.lblCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListCurrencies)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvListCurrencies
            // 
            this.dgvListCurrencies.AllowDrop = true;
            this.dgvListCurrencies.AllowUserToAddRows = false;
            this.dgvListCurrencies.AllowUserToDeleteRows = false;
            this.dgvListCurrencies.AllowUserToResizeColumns = false;
            this.dgvListCurrencies.AllowUserToResizeRows = false;
            this.dgvListCurrencies.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvListCurrencies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListCurrencies.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvListCurrencies.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvListCurrencies.ColumnHeadersHeight = 35;
            this.dgvListCurrencies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvListCurrencies.EnableHeadersVisualStyles = false;
            this.dgvListCurrencies.GridColor = System.Drawing.Color.Maroon;
            this.dgvListCurrencies.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.dgvListCurrencies.Location = new System.Drawing.Point(12, 153);
            this.dgvListCurrencies.Name = "dgvListCurrencies";
            this.dgvListCurrencies.ReadOnly = true;
            this.dgvListCurrencies.RowHeadersVisible = false;
            this.dgvListCurrencies.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Navy;
            this.dgvListCurrencies.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvListCurrencies.Size = new System.Drawing.Size(1150, 646);
            this.dgvListCurrencies.TabIndex = 19;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblCount.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCount.Location = new System.Drawing.Point(12, 132);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(51, 18);
            this.lblCount.TabIndex = 24;
            this.lblCount.Text = "Count";
            // 
            // ListCurrencies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1174, 810);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.dgvListCurrencies);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ListCurrencies";
            this.Text = "List Currencies";
            this.Load += new System.EventHandler(this.ListCurrencies_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListCurrencies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvListCurrencies;
        private System.Windows.Forms.Label lblCount;
    }
}