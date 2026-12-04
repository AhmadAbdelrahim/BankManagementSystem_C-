using BusinessLayer1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem
{
    public partial class frmEmployeesScreen : Form
    {
        private Timer _searchTimer;
        private string Username { get; set; }
        private string Name { get; set; }
        private string Address { get; set; }
        private string searchTerm { get; set; } // for radioButton3.Checked

        private clsEmployeesBusiness _currentEmployee;

        private void CountRows()
        {
            int Count = dgvEmployees.Rows.Count;
            lblCount.Text = $"[{Count.ToString()}] Employee(s) Found";
        }

        public frmEmployeesScreen(clsEmployeesBusiness Employee)
        {
            InitializeComponent();
            _currentEmployee = Employee;
            // تهيئة واجهة المستخدم حسب دور المستخدم
        }

        public frmEmployeesScreen()
        {
            InitializeComponent();
            //label2.Text = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();

            SetPlaceholder();
        }

        private void _RefreshEmployeesList()
        {
            dgvEmployees.DataSource = clsEmployeesBusiness.GetAllEmployees();
            dgvEmployees.Columns[0].Visible = false; // إخفاء العمود الأول (ID)
            CountRows();
        }

        private void SetPlaceholder()
        {
            if (txtbFind.Text == "" | radioButton1.Checked)
            {
                txtbFind.ForeColor = Color.Gray;
                txtbFind.Text = "Enter Username...";
            }
            else if (radioButton2.Checked)
            {
                txtbFind.Text = "Enter Name...";
            }
            else if (radioButton3.Checked)
            {
                txtbFind.Text = "Enter Address...";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvEmployees.EnableHeadersVisualStyles = false;
            dgvEmployees.ColumnHeadersDefaultCellStyle.BackColor = Color.BlueViolet;
            dgvEmployees.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvEmployees.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);

            dgvEmployees.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvEmployees.CellClick += dgvEmployees_CellClick;


            _RefreshEmployeesList();
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // إعادة تعيين لون جميع رؤوس الأعمدة للون الافتراضي
            foreach (DataGridViewColumn col in dgvEmployees.Columns)
            {
                col.HeaderCell.Style.BackColor = Color.BlueViolet;
                col.HeaderCell.Style.ForeColor = Color.White;
            }

            // إذا كان هناك خلية حالية صالحة
            if (e.ColumnIndex >= 0)
            {
                // تلوين رأس العمود الذي حُددت إحدى خلاياه
                dgvEmployees.Columns[e.ColumnIndex].HeaderCell.Style.BackColor = Color.Yellow;
                dgvEmployees.Columns[e.ColumnIndex].HeaderCell.Style.ForeColor = Color.Black;
            }
        }

        private void txtbFind_TextChanged(object sender, EventArgs e)
        {
            CountRows();

            Username = txtbFind.Text.Trim();
            dgvEmployees.DataSource = clsEmployeesBusiness.FindEmployeeByUsername(Username);

            if (radioButton1.Checked)
            {
                Username = txtbFind.Text.Trim();
                dgvEmployees.DataSource = clsEmployeesBusiness.FindEmployeeByUsername(Username);
            }
            else if (radioButton2.Checked)
            {
                Name = txtbFind.Text.Trim();
                dgvEmployees.DataSource = clsEmployeesBusiness.FindEmployeeByName(Name);
            }
            else if (radioButton3.Checked)
            {
                Address = txtbFind.Text.Trim();
                dgvEmployees.DataSource = clsEmployeesBusiness.FindEmployeeByAddress(Address);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = !groupBox1.Visible;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            SetPlaceholder();
            _RefreshEmployeesList();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            SetPlaceholder();
            txtbFind.ForeColor = Color.Gray;
            _RefreshEmployeesList();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            SetPlaceholder();
            txtbFind.ForeColor = Color.Gray;
            _RefreshEmployeesList();
        }

        private void txtbFind_Leave(object sender, EventArgs e)
        {
            if (txtbFind.Text == "")
            {
                radioButton1.Checked = true;
                SetPlaceholder();
                txtbFind.ForeColor = Color.Gray;
                _RefreshEmployeesList();
            }
        }

        private void txtbFind_Enter(object sender, EventArgs e)
        {
            if (txtbFind.Text != "")
            {
                dgvEmployees.DataSource = clsEmployeesBusiness.FindEmployeeByUsername(Username);
                txtbFind.ForeColor = Color.Black;
                _RefreshEmployeesList();
                txtbFind.Clear();
            }

            else if (radioButton1.Checked)
            {
                dgvEmployees.DataSource = clsEmployeesBusiness.FindEmployeeByUsername(Username);
                txtbFind.ForeColor = Color.Black;
                _RefreshEmployeesList();
                txtbFind.Clear();
            }
            else if (radioButton2.Checked)
            {
                dgvEmployees.DataSource = clsEmployeesBusiness.FindEmployeeByName(Name);
                txtbFind.ForeColor = Color.Black;
                _RefreshEmployeesList();
                txtbFind.Clear();
            }
            else if (radioButton3.Checked)
            {
                dgvEmployees.DataSource = clsEmployeesBusiness.FindEmployeeByAddress(Address);
                txtbFind.ForeColor = Color.Black;
                _RefreshEmployeesList();
                txtbFind.Clear();
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
                dgvEmployees.Sort(dgvEmployees.Columns[2], ListSortDirection.Ascending);

            if (radioButton2.Checked == true)
                dgvEmployees.Sort(dgvEmployees.Columns[1], ListSortDirection.Ascending);

            if (radioButton3.Checked == true)
                dgvEmployees.Sort(dgvEmployees.Columns[6], ListSortDirection.Ascending);
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
                dgvEmployees.Sort(dgvEmployees.Columns[2], ListSortDirection.Descending);

            if (radioButton2.Checked == true)
                dgvEmployees.Sort(dgvEmployees.Columns[1], ListSortDirection.Descending);

            if (radioButton3.Checked == true)
                dgvEmployees.Sort(dgvEmployees.Columns[6], ListSortDirection.Descending);
        }

        private void btnAddNewEmployee_Click(object sender, EventArgs e)
        {
            frmAddNewEmployee fAE = new frmAddNewEmployee(-1);
            fAE.ShowDialog();
            _RefreshEmployeesList();
        }
    }
}
