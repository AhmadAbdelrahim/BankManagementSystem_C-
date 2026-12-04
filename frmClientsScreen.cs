using BusinessLayer1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace BankManagementSystem
{
    public partial class frmClientsScreen : Form
    {
        private Timer _searchTimer;
        private string AccNum { get; set; }
        private string Name { get; set; }
        private string searchTerm { get; set; } // for radioButton3.Checked

        public clsEmployeesBusiness _CurrentEmployee { get; private set; }

        private void OnFindTextChanged(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void OnSearchTimerTick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            DataTable dt;
            string term = txtbFind.Text.Trim();
            if (radioButton1.Checked)
                dt = clsClientsBusiness.FindClientByAccountNumber(term);
            else if (radioButton2.Checked)
                dt = clsClientsBusiness.FindClientByName(term);
            else // radioButton3
                dt = clsClientsBusiness.FindClientByBalance(term);

            dgvClients.DataSource = dt;
            lblCount.Text = $"[{dgvClients.Rows.Count}] Client(s) Found";
        }

        public frmClientsScreen(clsEmployeesBusiness employee)
        {          
            InitializeComponent();
            _CurrentEmployee = employee ?? throw new ArgumentNullException(nameof(employee));


            txtbFind.TextChanged += txtbFind_TextChanged; // ربط الحدث

            //_searchTimer = new Timer();
            //_searchTimer.Interval = 300; // تأخير 0.3 ثانية
            //_searchTimer.Tick += timer1_Tick;

            SetPlaceholder();

            // إعداد البحث مع تأخير
            _searchTimer = new Timer { Interval = 300 };
            _searchTimer.Tick += OnSearchTimerTick;
            txtbFind.TextChanged += OnFindTextChanged;
        }
        
        private void _ConfigureGridAppearance()
        {
            dgvClients.EnableHeadersVisualStyles = false;
            dgvClients.ColumnHeadersDefaultCellStyle.BackColor = Color.BlueViolet;
            dgvClients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvClients.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);

            dgvClients.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvClients.CellClick += DgvClients_CellClick;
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
            _CountRows();
        }        

        private void frmClientsScreen_Load(object sender, EventArgs e)
        {
            //if (!_CurrentEmployee.CheckAccessPermission(clsEmployeesBusiness.enPermissions.pClientList))
            //{
            //    MessageBox.Show("Access Denied to client list.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            //    this.Close();
            //    return;
            //}


            // استخدامه في أي Form:
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pClientList))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }


            _ConfigureGridAppearance();            
            _RefreshClientsList();
        }

        private void DgvClients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // إعادة تعيين لون جميع رؤوس الأعمدة للون الافتراضي
            foreach (DataGridViewColumn col in dgvClients.Columns)
            {
                col.HeaderCell.Style.BackColor = Color.BlueViolet;
                col.HeaderCell.Style.ForeColor = Color.White;
            }

            // إذا كان هناك خلية حالية صالحة
            if (e.ColumnIndex >= 0)
            {
                // تلوين رأس العمود الذي حُددت إحدى خلاياه
                dgvClients.Columns[e.ColumnIndex].HeaderCell.Style.BackColor = Color.Yellow;
                dgvClients.Columns[e.ColumnIndex].HeaderCell.Style.ForeColor = Color.Black;
            }
        }

        private void txtbFind_TextChanged(object sender, EventArgs e)
        {
           
            //AccNum = txtbFind.Text.Trim();
            //dgvClients.DataSource = clsClientsBusiness.FindClientByAccountNumber(AccNum);

            if (radioButton1.Checked)
            {
                AccNum = txtbFind.Text.Trim();
                dgvClients.DataSource = clsClientsBusiness.FindClientByAccountNumber(AccNum);               
            }
            else if (radioButton2.Checked)
            {
                Name = txtbFind.Text.Trim();
                dgvClients.DataSource = clsClientsBusiness.FindClientByName(Name);                
            }
            else if (radioButton3.Checked)
            {
                searchTerm = txtbFind.Text.Trim();

                // إذا تم الضغط على Backspace وأصبح الحقل فارغًا
                if (string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = ""; // أو تعيينه إلى string.Empty
                }

                // استدعاء الدالة التي تنفذ الاستعلام مع searchTerm
                DataTable results = clsClientsBusiness.FindClientByBalance(searchTerm);
                dgvClients.DataSource = results;
            }
            _CountRows();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            AccNum = txtbFind.Text.Trim();
            dgvClients.DataSource = clsClientsBusiness.FindClientByAccountNumber(AccNum);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = !groupBox1.Visible;            
        }

        private void SetPlaceholder()
        {           
            if (string.IsNullOrEmpty(txtbFind.Text) || radioButton1.Checked)
            {
                txtbFind.ForeColor = Color.Gray;
                txtbFind.Text = "Enter Account Number...";
            }
            else if (radioButton2.Checked)
            {
                txtbFind.Text = "Enter Name...";
            }
            else if (radioButton3.Checked)
            {
                txtbFind.Text = "Enter Balance...";
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            SetPlaceholder();
            _RefreshClientsList();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            SetPlaceholder();
            txtbFind.ForeColor = Color.Gray;
            _RefreshClientsList();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            SetPlaceholder();
            txtbFind.ForeColor = Color.Gray;
            _RefreshClientsList();
        }

        private void txtbFind_Leave(object sender, EventArgs e)
        {
            if (txtbFind.Text == "")
            {              
                radioButton1.Checked = true;                
                SetPlaceholder();
                txtbFind.ForeColor = Color.Gray;                
                _RefreshClientsList();
            }            
        }

        private void txtbFind_Enter(object sender, EventArgs e)
        {
            if (txtbFind.Text != "")
            {
                dgvClients.DataSource = clsClientsBusiness.FindClientByAccountNumber(AccNum);
                txtbFind.ForeColor = Color.Black;                
                _RefreshClientsList();
                txtbFind.Clear();               
            }

            else if (radioButton1.Checked)
            {
                dgvClients.DataSource = clsClientsBusiness.FindClientByAccountNumber(AccNum);
                txtbFind.ForeColor = Color.Black;
                _RefreshClientsList();
                txtbFind.Clear();
            }
            else if (radioButton2.Checked)
            {
                dgvClients.DataSource = clsClientsBusiness.FindClientByName(Name);                
                txtbFind.ForeColor = Color.Black;
                _RefreshClientsList();
                txtbFind.Clear();
            }
            else if (radioButton3.Checked)
            {              
                dgvClients.DataSource = clsClientsBusiness.FindClientByBalance(searchTerm);
                txtbFind.ForeColor = Color.Black;
                _RefreshClientsList();
                txtbFind.Clear();
            }
        }


        // يجب ربط كل radio button بحدث منفصل أو استخدام طريقة واحدة مع تحديد الاتجاه
        /*
        private void radioSort_CheckedChanged(object sender, EventArgs e)
        {
            if (!((RadioButton)sender).Checked) return;

            ListSortDirection direction = (sender == radioAscending)
                ? ListSortDirection.Ascending
                : ListSortDirection.Descending;

            // تحديد العمود بناءً على radioButton المحدد للبحث
        }
        */

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton1.Checked == true)
                dgvClients.Sort(dgvClients.Columns[1], ListSortDirection.Ascending);

            if (radioButton2.Checked == true)
                dgvClients.Sort(dgvClients.Columns[3], ListSortDirection.Ascending);

            if (radioButton3.Checked == true)
                dgvClients.Sort(dgvClients.Columns[6], ListSortDirection.Ascending);
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
                dgvClients.Sort(dgvClients.Columns[1], ListSortDirection.Descending);

            if (radioButton2.Checked == true)
                dgvClients.Sort(dgvClients.Columns[3], ListSortDirection.Descending);

            if (radioButton3.Checked == true)
                dgvClients.Sort(dgvClients.Columns[6], ListSortDirection.Descending);
        }

        private void btnAddNewClient_Click(object sender, EventArgs e)
        {
            frmAddNewClient fAE = new frmAddNewClient(-1);
            fAE.ShowDialog();
            _RefreshClientsList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddNewClient frm = new frmAddNewClient((int)dgvClients.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshClientsList();
        }        

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this client [" + dgvClients.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsClientsBusiness.DeleteClient((int)dgvClients.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Client deleted successfully", "Delete Contact", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshClientsList();
                }
                else
                    MessageBox.Show("Error deleting Client", "Delete Contact", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }           
        }
    }
}