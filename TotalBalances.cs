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
    public partial class TotalBalances : Form
    {
        private double _totalBalance = 0.00;

        public TotalBalances()
        {
            InitializeComponent();
        }

        private void _CountRows()
        {
            int Count = dgvClients.Rows.Count;
            lblCount.Text = $"[{Count.ToString()}] Client(s) Found";
        }

        private void _RefreshClientsList()
        {
            dgvClients.DataSource = clsClientsBusiness.GetAllClients();
            dgvClients.Columns[0].Visible = false; // إخفاء العمود الأول (ID)
            dgvClients.Columns[2].Visible = false; // إخفاء العمود الثالث (ID)
            dgvClients.Columns[4].Visible = false; // إخفاء العمود الخامس (ID)
            dgvClients.Columns[5].Visible = false; // إخفاء العمود السادس (ID)
            dgvClients.Columns[7].Visible = false; // إخفاء العمود الثامن (ID)

            _CountRows();
        }

        private void TotalBalances_Load(object sender, EventArgs e)
        {
            _RefreshClientsList();

            // حساب المجموع الكلي للأرصدة
            foreach (DataGridViewRow row in dgvClients.Rows)
            {
                if (row.Cells["Balance"].Value != null && double.TryParse(row.Cells["Balance"].Value.ToString(), out double balance))
                {
                    _totalBalance += balance;
                }
            }

            lblTotalBalances.Text = $"Total Balances: {_totalBalance}";
        }
    }
}
