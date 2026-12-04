using BusinessLayer1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem
{
    public partial class ListCurrencies : Form
    {
        private clsEmployeesBusiness _CurrentEmployee;
        public ListCurrencies()
        {
            InitializeComponent();
            _CurrentEmployee = new clsEmployeesBusiness();
        }

        private void _CountRows()
        {
            int Count = dgvListCurrencies.Rows.Count;
            lblCount.Text = $"[{Count.ToString()}] Currency(s) Found";
        }

        private void _RefreshEmployeesList()
        {
            dgvListCurrencies.DataSource = clsCurrenciesBusiness.GetAllCurrencies();
            dgvListCurrencies.Columns[0].Visible = false; // إخفاء العمود الأول (ID)
            _CountRows();
        }

        private void _ConfigureGridAppearance()
        {
            dgvListCurrencies.EnableHeadersVisualStyles = false;
            dgvListCurrencies.ColumnHeadersDefaultCellStyle.BackColor = Color.BlueViolet;
            dgvListCurrencies.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvListCurrencies.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);

            dgvListCurrencies.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvListCurrencies.CellClick += DgvListCurrencies_CellClick;
        }

        private void DgvListCurrencies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // إعادة تعيين لون جميع رؤوس الأعمدة للون الافتراضي
            foreach (DataGridViewColumn col in dgvListCurrencies.Columns)
            {
                col.HeaderCell.Style.BackColor = Color.BlueViolet;
                col.HeaderCell.Style.ForeColor = Color.White;
            }

            // إذا كان هناك خلية حالية صالحة
            if (e.ColumnIndex >= 0)
            {
                // تلوين رأس العمود الذي حُددت إحدى خلاياه
                dgvListCurrencies.Columns[e.ColumnIndex].HeaderCell.Style.BackColor = Color.Yellow;
                dgvListCurrencies.Columns[e.ColumnIndex].HeaderCell.Style.ForeColor = Color.Black;
            }
        }

        private void ListCurrencies_Load(object sender, EventArgs e)
        {
            // استخدامه في أي Form:
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pCurrencies))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }
            _ConfigureGridAppearance();
            _RefreshEmployeesList();
        }
    }
}
