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
    public partial class FindUser : Form
    {
    
        private string _Username = "";

        private bool _isUserExistByUsername = false;

        clsEmployeesBusiness _CurrentUser;

        enPermissions permission;

        public FindUser(string username)
        {
            InitializeComponent();
            TopLevel = false;
            splitContainer1.Visible = false;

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
                    pictureBox1.Load(_CurrentUser.ImagePath);
                }

                //lnklblRemove.Visible = (_Contact.ImagePath != "");

                // this will select the country in the Combobox
                //cbCountry.SelectedIndex = cbCountry.FindString(clsCountry.Find(_Contact.CountryID).CountryName);
            }
        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            _LoadData();
        }
    }
}
