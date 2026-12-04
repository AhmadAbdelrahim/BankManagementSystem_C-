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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BankManagementSystem
{
    public partial class LoginRegisters : Form
    {
        public enum enMode { AddNewMode = 1, UpdateMode = 2 }

        enMode _Mode;
        int _regID;
        clsRegistersBusiness _currentRegister;
        public clsEmployeesBusiness _CurrentEmployee { get; private set; }

        public LoginRegisters(int RegID, clsEmployeesBusiness currentEmployee)
        {
            InitializeComponent();
            TopLevel = false;

            _regID = RegID;

            if (_regID == -1)
                _Mode = enMode.AddNewMode;
            else
                _Mode = enMode.UpdateMode;

            _currentRegister = new clsRegistersBusiness(); // تهيئة كائن clsRegistersBusiness
            _CurrentEmployee = currentEmployee; // تهيئة _CurrentEmployee
        }

        private void _CountRows()
        {
            int Count = dgvLoginRegisters.Rows.Count;
            lblCount.Text = $"[{Count.ToString()}] Transfer(s) Found";
        }

        private void _RefreshEmployeesList()
        {
            dgvLoginRegisters.DataSource = clsRegistersBusiness.GetAllRegisters();
            dgvLoginRegisters.Columns[0].Visible = false; // إخفاء العمود الأول (ID)
            _CountRows();
        }

        private void _register()
        {
            if (_CurrentEmployee == null)
            {
                MessageBox.Show("Current employee is not set.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _currentRegister.Date_Time = DateTime.Now;
            _currentRegister.Username = _CurrentEmployee.Username;
            _currentRegister.Password = _CurrentEmployee.Password;
            _currentRegister.Permission = (clsRegistersBusiness.enPermissions)_CurrentEmployee.Permission;

            // تحقق من نجاح عملية التسجيل
            if (!_currentRegister.Save())
                MessageBox.Show("Error saving registration.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);          
        }

        private void _ConfigureGridAppearance()
        {
            dgvLoginRegisters.EnableHeadersVisualStyles = false;
            dgvLoginRegisters.ColumnHeadersDefaultCellStyle.BackColor = Color.BlueViolet;
            dgvLoginRegisters.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvLoginRegisters.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);

            dgvLoginRegisters.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvLoginRegisters.CellClick += DgvLoginRegisters_CellClick;
        }

        private void DgvLoginRegisters_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // إعادة تعيين لون جميع رؤوس الأعمدة للون الافتراضي
            foreach (DataGridViewColumn col in dgvLoginRegisters.Columns)
            {
                col.HeaderCell.Style.BackColor = Color.BlueViolet;
                col.HeaderCell.Style.ForeColor = Color.White;
            }

            // إذا كان هناك خلية حالية صالحة
            if (e.ColumnIndex >= 0)
            {
                // تلوين رأس العمود الذي حُددت إحدى خلاياه
                dgvLoginRegisters.Columns[e.ColumnIndex].HeaderCell.Style.BackColor = Color.Yellow;
                dgvLoginRegisters.Columns[e.ColumnIndex].HeaderCell.Style.ForeColor = Color.Black;
            }
        }

        private void LoginRegisters_Load(object sender, EventArgs e)
        {
            // استخدامه في أي Form:
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pLoginRegisters))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }
            _register();
            _ConfigureGridAppearance();
            _RefreshEmployeesList();
        }
    }
}