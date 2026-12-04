using BusinessLayer1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem
{
    public partial class TransferLogsList : Form
    {
        public clsEmployeesBusiness _CurrentEmployee;

        public TransferLogsList()
        {
            InitializeComponent();
            _CurrentEmployee = new clsEmployeesBusiness();
        }

        private void _CountRows()
        {
            int Count = dgvTransferLogsList.Rows.Count;
            lblCount.Text = $"[{Count.ToString()}] Transfer(s) Found";
        }

        private void _RefreshEmployeesList()
        {
            dgvTransferLogsList.DataSource = clsTransferBusiness.GetAllTransfer();
            dgvTransferLogsList.Columns[0].Visible = false; // إخفاء العمود الأول (ID)
            _CountRows();
        }

        private void _ConfigureGridAppearance()
        {
            dgvTransferLogsList.EnableHeadersVisualStyles = false;
            dgvTransferLogsList.ColumnHeadersDefaultCellStyle.BackColor = Color.BlueViolet;
            dgvTransferLogsList.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvTransferLogsList.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);

            dgvTransferLogsList.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvTransferLogsList.CellClick += DgvTransferLogsList_CellClick;
        }

        private void DgvTransferLogsList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // إعادة تعيين لون جميع رؤوس الأعمدة للون الافتراضي
            foreach (DataGridViewColumn col in dgvTransferLogsList.Columns)
            {
                col.HeaderCell.Style.BackColor = Color.BlueViolet;
                col.HeaderCell.Style.ForeColor = Color.White;
            }

            // إذا كان هناك خلية حالية صالحة
            if (e.ColumnIndex >= 0)
            {
                // تلوين رأس العمود الذي حُددت إحدى خلاياه
                dgvTransferLogsList.Columns[e.ColumnIndex].HeaderCell.Style.BackColor = Color.Yellow;
                dgvTransferLogsList.Columns[e.ColumnIndex].HeaderCell.Style.ForeColor = Color.Black;
            }
        }

        private void TransferLogsList_Load(object sender, EventArgs e)
        {
            // استخدامه في أي Form:
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pTransactions))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }
            _ConfigureGridAppearance();
            _RefreshEmployeesList();
        }
    }
}
