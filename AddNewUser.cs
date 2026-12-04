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
    public partial class AddNewUser : Form
    {
        public enum enMode { AddNewMode = 1, UpdateMode = 2 }

        enMode _Mode;
        int _EmployeeID;

        clsEncryptionDecryption _encryption;

        clsEmployeesBusiness _employee;

        clsEmployeesBusiness.enPermissions _Permissions = clsEmployeesBusiness.enPermissions.eAll;
        clsEmployeesBusiness.enPermissions _ClientList = clsEmployeesBusiness.enPermissions.pClientList;
        clsEmployeesBusiness.enPermissions _AddNewClient = clsEmployeesBusiness.enPermissions.pAddNewClient;
        clsEmployeesBusiness.enPermissions _DeleteClient = clsEmployeesBusiness.enPermissions.pDeleteClient;
        clsEmployeesBusiness.enPermissions _UpdateClient = clsEmployeesBusiness.enPermissions.pUpdateClient;
        clsEmployeesBusiness.enPermissions _FindClient = clsEmployeesBusiness.enPermissions.pFindClient;
        clsEmployeesBusiness.enPermissions _Transactions = clsEmployeesBusiness.enPermissions.pTransactions;
        clsEmployeesBusiness.enPermissions _ManageUsers = clsEmployeesBusiness.enPermissions.pManageUsers;
        clsEmployeesBusiness.enPermissions _LoginRegisters = clsEmployeesBusiness.enPermissions.pLoginRegisters;
        clsEmployeesBusiness.enPermissions _Currencies = clsEmployeesBusiness.enPermissions.pCurrencies;

        private void ckbAll_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbAll.Checked)
            {
                ckbClientList.Checked = true;
                ckbAddNewClien.Checked = true;
                ckbDeleteClient.Checked = true;
                ckbUpdateClient.Checked = true;
                ckbFindClient.Checked = true;
                ckbTransactions.Checked = true;
                ckbManageUsers.Checked = true;
                ckbLoginRegisters.Checked = true;
                ckbCurrencies.Checked = true;
            }
            else
            {
                ckbClientList.Checked = false;
                ckbAddNewClien.Checked = false;
                ckbDeleteClient.Checked = false;
                ckbUpdateClient.Checked = false;
                ckbFindClient.Checked = false;
                ckbTransactions.Checked = false;
                ckbManageUsers.Checked = false;
                ckbLoginRegisters.Checked = false;
                ckbCurrencies.Checked = false;
            }
        }
        private int _ReadPermissionsToSet() // مــــهـــــم جـــــــداً
        {
            int Permissions = 0;

            if (ckbAll.Checked)
            {
                return -1;
            }
            if (ckbClientList.Checked)
            {
                Permissions += (int)_ClientList;
            }
            if (ckbAddNewClien.Checked)
            {
                Permissions += (int)_AddNewClient;
            }
            if (ckbDeleteClient.Checked)
            {
                Permissions += (int)_DeleteClient;
            }
            if (ckbUpdateClient.Checked)
            {
                Permissions += (int)_UpdateClient;
            }
            if (ckbFindClient.Checked)
            {
                Permissions += (int)_FindClient;
            }
            if (ckbTransactions.Checked)
            {
                Permissions += (int)_Transactions;
            }
            if (ckbManageUsers.Checked)
            {
                Permissions += (int)_ManageUsers;
            }
            if (ckbLoginRegisters.Checked)
            {
                Permissions += (int)_LoginRegisters;
            }
            if (ckbCurrencies.Checked)
            {
                Permissions += (int)_Currencies;
            }
            return Permissions;
        }

        public AddNewUser(int employeeID)
        {
            InitializeComponent();            
            TopLevel = false;

            // تعيين التركيز إلى زر الإغلاق أو أي عنصر آخر
            this.ActiveControl = pictureBox1; // استبدل btnClose باسم العنصر الذي تريد التركيز عليه

            _EmployeeID = employeeID;

            _encryption = new clsEncryptionDecryption();

            if (_EmployeeID == -1)
                _Mode = enMode.AddNewMode;
            else
                _Mode = enMode.UpdateMode;
        }

        private void EnabledTxtBoxes()
        {
            txtbUsername.Font = new Font("", 8, FontStyle.Bold);
            txtbPassword.Font = new Font("", 8, FontStyle.Bold);
            txtbPhone.Font = new Font("", 8, FontStyle.Bold);
            txtbUsername.Enabled = false;
            txtbPassword.Enabled = false;
            txtbPhone.Enabled = false;
        }

        private void _LoadData()
        {
            btnSave.Enabled = false;

            if (_Mode == enMode.AddNewMode)
            {
                _employee = new clsEmployeesBusiness();
                return;
            }

            _employee = clsEmployeesBusiness.Find(_EmployeeID);

            if (_employee == null)
            {
                MessageBox.Show("Employee Not Found");
                this.Close();
                return;
            }

            txtbUsername.Text = _employee.Username;
            txtbPassword.Text = _employee.Password;
            txtbName.Text = _employee.Name;
            txtbEmail.Text = _employee.Email;
            txtbPhone.Text = _employee.Phone;
            txtbSalary.Text = _employee.Salary.ToString();
            txtbAddress.Text = _employee.Address;

            EnabledTxtBoxes();

            if (_employee.ImagePath != "")
            {
                pictureBox1.Load(_employee.ImagePath);
            }

            lnklblRemove.Visible = (_employee.ImagePath != "");
        }

        private void Form12_Load(object sender, EventArgs e)
        {
            _LoadData();
            cPBar1.Value = 0;
            btnSave.Enabled = false;
        }

        private void lnklblRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            lnklblRemove.Visible = false;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            _employee.Username = txtbUsername.Text.Trim();
            _employee.Password =  _encryption.EncryptText(txtbPassword.Text.Trim());
            _employee.Name = txtbName.Text.Trim();
            _employee.Email = txtbEmail.Text.Trim();
            _employee.Phone = txtbPhone.Text.Trim();
            _employee.Salary = Convert.ToInt32(txtbSalary.Text.Trim());
            _employee.Address = txtbAddress.Text.Trim();

            _employee.Permission = (clsEmployeesBusiness.enPermissions)_ReadPermissionsToSet();

            if (pictureBox1.ImageLocation != null)
            {
                _employee.ImagePath = pictureBox1.ImageLocation;
            }
            else
            {
                _employee.ImagePath = "";
            }

            if (_employee.Save())
            {
                MessageBox.Show("Employee saved successfully", "Save Employee", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error saving Employee", "Save Employee", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _Mode = enMode.UpdateMode;

            EnabledTxtBoxes();
        }
        private void txtbUsername_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbUsername.Text.Trim()))
            {
                e.Cancel = true; // يظل في التيكست بوكس
                txtbUsername.Focus();
                errorProvider1.SetError(txtbUsername, "Required...");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbUsername, "");
            }
        }
        private void txtbPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbPassword.Text.Trim()))
            {
                e.Cancel = true;
                txtbPassword.Focus();
                errorProvider1.SetError(txtbPassword, "Required..., Just 4 of Digits");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbPassword, "");
            }
        }
        private void txtbName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbName.Text.Trim()))
            {
                e.Cancel = true;
                txtbName.Focus();
                errorProvider1.SetError(txtbName, "Required...");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbName, "");
            }
        }
        private void txtbEmail_Validating(object sender, CancelEventArgs e)
        {
            string email = txtbEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) | !IsValidEmail(email))
            {
                e.Cancel = true;
                txtbEmail.Focus();
                errorProvider1.SetError(txtbEmail, "Required..., Must be like this: user@example.com");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbEmail, "");
            }
        }
        private void txtbPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbPhone.Text.Trim()))
            {
                e.Cancel = true;
                txtbPhone.Focus();
                errorProvider1.SetError(txtbPhone, "Required..., Just 11 of Digits");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbPhone, "");
            }
        }
        private void txtbSalary_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbSalary.Text.Trim()))
            {
                e.Cancel = true;
                txtbSalary.Focus();
                errorProvider1.SetError(txtbSalary, "Required...");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbSalary, "");
            }
        }
        private void txtbAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbAddress.Text.Trim()))
            {
                e.Cancel = true;
                txtbAddress.Focus();
                errorProvider1.SetError(txtbAddress, "Required...");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbAddress, "");
            }
        }
        private void CheckAllFields()
        {
            bool isEmailValid = IsValidEmail(txtbEmail.Text.Trim());

            bool usernameValid = txtbUsername.Text.Length >= 5 && !string.IsNullOrWhiteSpace(txtbUsername.Text);
            bool passwordValid = txtbPassword.Text.Length == 4;
            bool nameValid = !string.IsNullOrEmpty(txtbName.Text);
            bool emailValid = !string.IsNullOrEmpty(txtbEmail.Text) && isEmailValid;
            bool phoneValid = txtbPhone.Text.Length == 11;
            bool salaryValid = !string.IsNullOrEmpty(txtbSalary.Text);
            bool addressValid = !string.IsNullOrEmpty(txtbAddress.Text);

            btnSave.Enabled = usernameValid && passwordValid && phoneValid && nameValid && emailValid && salaryValid && addressValid;
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        private void UpdateFieldValidity()
        {
            txtbUsername.BackColor = (txtbUsername.Text.Length >= 5 && !string.IsNullOrEmpty(txtbUsername.Text)) ? Color.White : Color.LightPink;
            txtbPassword.BackColor = (txtbPassword.Text.Length == 4 && txtbPassword.Text.All(char.IsDigit)) ? Color.White : Color.LightPink;
            txtbPhone.BackColor = (txtbPhone.Text.Length == 11 && txtbPhone.Text.All(char.IsDigit)) ? Color.White : Color.LightPink;
        }

        /*
        MaxLength و Input Validation: الفرق بين
        MaxLength: يتحكم فقط في عدد الأحرف المسموح بها، لكنه لا يمنع إدخال أنواع خاطئة مثال: أحرف في حقل رقمي
        KeyPress: لفرض إدخال أرقام فقط، استخدم حدث
        */

        private void UpdateProgress()
        {
            int filledFields = 0;
            int totalFields = 7;

            if (!string.IsNullOrWhiteSpace(txtbUsername.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbPassword.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbName.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbEmail.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbPhone.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbSalary.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbAddress.Text)) filledFields++;

            // حساب النسبة
            int percentage = (int)((filledFields / (double)totalFields) * 100);
            cPBar1.Value = percentage;
            cPBar1.Text = percentage + "%";

            // تفعيل زر الحفظ إذا تم تعبئة كل الحقول
            btnSave.Enabled = (percentage == 100);
        }

        // Username
        private void txtbUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأحرف والأرقام فقط
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("يجب إدخال أحرف أو أرقام فقط!");
            }
        }
        private void txtbUsername_TextChanged(object sender, EventArgs e)
        {
            CheckAllFields();       // تحديث حالة الزر

            UpdateFieldValidity(); // تحديث لون الخلفية بناءً على صحة الحقول
        }
        private void txtbUsername_Leave(object sender, EventArgs e)
        {
            if (clsEmployeesBusiness.IsEmployeeExistByUsername(txtbUsername.Text))
            {
                MessageBox.Show("اسم المستخدم موجود مسبقًا!");
                txtbUsername.Focus();
            }

            UpdateProgress();
        }

        // Password
        private void txtbPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام فقط
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("يجب إدخال أرقام فقط!");
            }
        }
        private void txtbPassword_TextChanged(object sender, EventArgs e)
        {
            CheckAllFields();       // تحديث حالة الزر
            UpdateFieldValidity(); // تحديث لون الخلفية بناءً على صحة الحقول
        }
        private void txtbPassword_Leave(object sender, EventArgs e)
        {          
            UpdateProgress();
        }

        // Name
        private void txtbName_TextChanged(object sender, EventArgs e)
        {
            CheckAllFields();       // تحديث حالة الزر
            UpdateFieldValidity(); // تحديث لون الخلفية بناءً على صحة الحقول
        }
        private void txtbName_Leave(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        // Email
        private void txtbEmail_TextChanged(object sender, EventArgs e)
        {
            CheckAllFields();       // تحديث حالة الزر
            UpdateFieldValidity(); // تحديث لون الخلفية بناءً على صحة الحقول
        }
        private void txtbEmail_Leave(object sender, EventArgs e)
        {
            if (clsEmployeesBusiness.IsEmployeeExistByEmail(txtbEmail.Text))
            {
                MessageBox.Show("البريد الإلكتروني موجود مسبقًا!");
                txtbEmail.Focus();
            }
            UpdateProgress();
        }

        // Phone
        private void txtbPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام فقط
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("يجب إدخال أرقام فقط!");
            }
        }
        private void txtbPhone_TextChanged(object sender, EventArgs e)
        {
            CheckAllFields();       // تحديث حالة الزر
            UpdateFieldValidity(); // تحديث لون الخلفية بناءً على صحة الحقول
        }
        private void txtbPhone_Leave(object sender, EventArgs e)
        {
            if (clsEmployeesBusiness.IsEmployeeExistByPhone(txtbPhone.Text))
            {
                MessageBox.Show("رقم الهاتف موجود مسبقًا!");
                txtbPhone.Focus();
            }
            UpdateProgress();
        }

        // Salary
        private void txtbSalary_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام فقط
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("يجب إدخال أرقام فقط!");
            }
        }
        private void txtbSalary_TextChanged(object sender, EventArgs e)
        {
            CheckAllFields();       // تحديث حالة الزر
            UpdateFieldValidity(); // تحديث لون الخلفية بناءً على صحة الحقول
        }
        private void txtbSalary_Leave(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        // Address
        private void txtbAddress_TextChanged(object sender, EventArgs e)
        {
            CheckAllFields();       // تحديث حالة الزر
            UpdateFieldValidity(); // تحديث لون الخلفية بناءً على صحة الحقول
        }
        private void txtbAddress_Leave(object sender, EventArgs e)
        {
            UpdateProgress();
        }
        private void lnklblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Image Files|*.jpg; *.jpeg; *.png; *.gif; *.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;

                pictureBox1.Load(selectedFilePath);
            }
        }       
    }
}