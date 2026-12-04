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
using static BusinessLayer1.clsEmployeesBusiness;

namespace BankManagementSystem
{
    public partial class DeleteUser : Form
    {
       private string _Username = "";

        private bool _isUserExistByUsername = false;

        public clsEmployeesBusiness _CurrentEmployee { get; private set; }
        
        clsEmployeesBusiness _CurrentUser;

        enPermissions permission;

        public DeleteUser(string username, clsEmployeesBusiness _CurrentEmployee)
        {
            InitializeComponent();

            this._CurrentEmployee = _CurrentEmployee;

            /*
             الخطأ: TopLevel يستخدم فقط إذا كنت تعرض Form داخل MDI Parent أو كمكون داخل Panel. وجوده هنا دون سبب قد يسبب مشاكل.
            الحل: احذفه إذا لم تكن تضيف هذا الفورم داخل Panel أو MDI.
            */
            //TopLevel = false;
            
            splitContainer1.Visible = false;
            btnDelete.Visible = false;

            _Username = username;
        }

        // دالة لعرض الرسالة المخصصة
        public static DialogResult ShowCustomMessage(string message, string caption, MessageBoxIcon icon)
        {
            using (CustomMessageBoxForm form = new CustomMessageBoxForm())
            {
                form.Text = caption; // عنوان النموذج
                form.SetMessage(message, icon);
                return form.ShowDialog();
            }
        }

        private void _LoadData()
        {
            _Username = textBox1.Text;

            _isUserExistByUsername = clsEmployeesBusiness.IsEmployeeExistByUsername(_Username);

            if (!_isUserExistByUsername)
            {
                MessageBox.Show("Username Not Found");
                this.Hide();
                return;
            }
            else
            {
                splitContainer1.Visible = true;
                btnDelete.Visible = true;

                _CurrentUser = clsEmployeesBusiness.FindByUsername(_Username);

                label14.Text = _CurrentUser.Name;

                lblAN.Text = _Username;
                lblPassword.Text = _CurrentUser.Password;
                lblName.Text = _CurrentUser.Name;
                lblEmail.Text = _CurrentUser.Email;
                lblPhone.Text = _CurrentUser.Phone;

                // تحويل النص إلى قيمة enum
                if (Enum.TryParse(_CurrentUser.Permission.ToString(), out permission))
                {
                    int numericValue = (int)permission;
                    lblPermission.Text = numericValue.ToString();
                }
                else
                {
                    lblPermission.Text = "Unknow";
                }

                if (_CurrentUser.ImagePath != "")
                {
                    pictureBox1.LoadAsync(_CurrentUser.ImagePath);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = ShowCustomMessage("Are you sure you want to delete this User [" + _Username + "]", "Confirm Delete", MessageBoxIcon.Question);
           
            if (result == DialogResult.OK)
            {
                if (_CurrentEmployee.Username == _Username)
                {
                    MessageBox.Show("You Can't Delete Admin", "Delete User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (clsEmployeesBusiness.DeleteEmployee(_Username))
                {
                    MessageBox.Show("User deleted successfully", "Delete User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("Error deleting User", "Delete User", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            _LoadData();
        }
    }
}