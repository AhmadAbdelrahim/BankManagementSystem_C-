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
    public partial class AddNewClient : Form
    {
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;  // WS_EX_COMPOSITED
                return cp;
            }
        }

        public enum enMode { AddNewMode = 1, UpdateMode = 2 }

        enMode _Mode;

        int _ClientID;

        clsClientsBusiness _client;

        public AddNewClient(int ClientID)
        {
            InitializeComponent();
            TopLevel = false;

            // تعيين التركيز إلى زر الإغلاق أو أي عنصر آخر
            this.ActiveControl = pictureBox1; // استبدل btnClose باسم العنصر الذي تريد التركيز عليه

            _ClientID = ClientID;

            if (_ClientID == -1)
                _Mode = enMode.AddNewMode;
            else
                _Mode = enMode.UpdateMode;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        }

        private void EnabledTxtBoxes()
        {
            txtbAccountNumber.Font = new Font("", 8, FontStyle.Bold);
            txtbPincode.Font = new Font("", 8, FontStyle.Bold);
            txtbPhone.Font = new Font("", 8, FontStyle.Bold);
            txtbAccountNumber.Enabled = false;
            txtbPincode.Enabled = false;
            txtbPhone.Enabled = false;
        }

        private void _LoadData()
        {
            btnSave.Enabled = false;

            if (_Mode == enMode.AddNewMode)
            {
                _client = new clsClientsBusiness();
                return;
            }

            _client = clsClientsBusiness.Find(_ClientID);

            if (_client == null)
            {
                MessageBox.Show("Client Not Found");
                this.Close();
                return;
            }

            txtbAccountNumber.Text = _client.AccountNumber;
            txtbPincode.Text = _client.Pincode;
            txtbName.Text = _client.Name;
            txtbEmail.Text = _client.Email;
            txtbPhone.Text = _client.Phone;
            txtbBalance.Text = _client.Balance.ToString();

            EnabledTxtBoxes();

            if (_client.ImagePath != "")
            {
                pictureBox1.Load(_client.ImagePath);
            }

            lnklblRemove.Visible = (_client.ImagePath != "");
        }

        private void AddNewClient_Load(object sender, EventArgs e)
        { 
            _LoadData();
            cPBar1.Value = 0;
            btnSave.Enabled = false;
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
        private void lnklblRemove_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            lnklblRemove.Visible = false;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ClearFields()
        {
            txtbAccountNumber.Clear();
            txtbPincode.Clear();
            txtbName.Clear();
            txtbEmail.Clear();
            txtbPhone.Clear();
            txtbBalance.Clear();
            btnSave.Enabled = false;
        }
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            _client.AccountNumber = txtbAccountNumber.Text.Trim();
            _client.Pincode = txtbPincode.Text.Trim();
            _client.Name = txtbName.Text.Trim();
            _client.Email = txtbEmail.Text.Trim();
            _client.Phone = txtbPhone.Text.Trim();
            _client.Balance = Convert.ToDouble(txtbBalance.Text.Trim());
          
            if (pictureBox1.ImageLocation != null)
            {
                _client.ImagePath = pictureBox1.ImageLocation;
            }
            else
            {
                _client.ImagePath = "";
            }

            if (_client.Save())
            {
                MessageBox.Show("Client saved successfully", "Save Client", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error saving Client", "Save Client", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _Mode = enMode.UpdateMode;

            EnabledTxtBoxes();
        }
        private void txtbAccountNumber_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbAccountNumber.Text.Trim()))
            {
                e.Cancel = true;
                txtbAccountNumber.Focus();
                errorProvider1.SetError(txtbAccountNumber, "Required, Like this A000)");
                MessageBox.Show("Account Number مطلوب");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbAccountNumber, "");
            }
        }
        private void txtbPincode_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbPincode.Text.Trim()))
            {
                e.Cancel = true;
                txtbPincode.Focus();
                errorProvider1.SetError(txtbPincode, "Required, Just 4 of Digits");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbPincode, "");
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
                errorProvider1.SetError(txtbPhone, "Required, 11 of Digits");
                MessageBox.Show("مطلوب رقم موبايل");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbPhone, "");
            }
        }
        private void txtbBalance_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbBalance.Text.Trim()))
            {
                e.Cancel = true;
                txtbBalance.Focus();
                errorProvider1.SetError(txtbBalance, "Required...");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbBalance, "");
            }
        }
        private void CheckAllFields()
        {
            bool isEmailValid = IsValidEmail(txtbEmail.Text.Trim());

            bool accountValid = txtbAccountNumber.Text.Length >= 5 && !string.IsNullOrWhiteSpace(txtbAccountNumber.Text);
            bool pincodeValid = txtbPincode.Text.Length == 4;
            bool nameValid = !string.IsNullOrEmpty(txtbName.Text);
            bool emailValid = !string.IsNullOrEmpty(txtbEmail.Text) && isEmailValid;
            bool phoneValid = txtbPhone.Text.Length == 11;
            bool balanceValid = !string.IsNullOrEmpty(txtbBalance.Text);

            btnSave.Enabled = accountValid && pincodeValid && phoneValid && nameValid && emailValid && balanceValid;
        }
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }
        private void UpdateFieldValidity()
        {
            txtbAccountNumber.BackColor = txtbAccountNumber.Text.Length == 4 ? Color.White : Color.LightPink;
            txtbPincode.BackColor = (txtbPincode.Text.Length == 4 && txtbPincode.Text.All(char.IsDigit)) ? Color.White : Color.LightPink;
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
            int totalFields = 6;

            if (!string.IsNullOrWhiteSpace(txtbAccountNumber.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbPincode.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbName.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbEmail.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbPhone.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(txtbBalance.Text)) filledFields++;
            //if (!string.IsNullOrWhiteSpace(txtbAddress.Text)) filledFields++;

            // حساب النسبة
            int percentage = (int)((filledFields / (double)totalFields) * 100);
            cPBar1.Value = percentage;
            cPBar1.Text = percentage + "%";

            // تفعيل زر الحفظ إذا تم تعبئة كل الحقول
            btnSave.Enabled = (percentage == 100);
        }

        // Account Number
        private void txtbAccountNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأحرف والأرقام فقط
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("يجب إدخال أحرف أو أرقام فقط!");
            }
        }
        private void txtbAccountNumber_TextChanged(object sender, EventArgs e)
        {
            CheckAllFields();       // تحديث حالة الزر

            UpdateFieldValidity(); // تحديث لون الخلفية بناءً على صحة الحقول
        }
        private void txtbAccountNumber_Leave(object sender, EventArgs e)
        {
            if (clsClientsBusiness.IsClientExistByAccNum(txtbAccountNumber.Text))
            {
                MessageBox.Show("رقم الحساب موجود مسبقًا!");
                txtbAccountNumber.Focus();
            }
            UpdateProgress();
        }
        // Pincode
        private void txtbPincode_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام فقط
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("يجب إدخال أرقام فقط!");
            }
        }
        private void txtbPincode_TextChanged(object sender, EventArgs e)
        {
            CheckAllFields();       // تحديث حالة الزر
            UpdateFieldValidity(); // تحديث لون الخلفية بناءً على صحة الحقول
        }
        private void txtbPincode_Leave(object sender, EventArgs e)
        {
            if (clsClientsBusiness.IsClientExistByPincode(txtbPincode.Text))
            {
                MessageBox.Show("رمز PIN موجود مسبقًا!");
                txtbPincode.Focus();
            }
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
            if (clsClientsBusiness.IsClientExistByPhone(txtbPhone.Text))
            {
                MessageBox.Show("رقم الهاتف موجود مسبقًا!");
                txtbPhone.Focus();
            }
            UpdateProgress();
        }

        // Balance
        private void txtbBalance_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام فقط
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("يجب إدخال أرقام فقط!");
            }
        }
        private void txtbBalance_TextChanged(object sender, EventArgs e)
        {
            CheckAllFields();       // تحديث حالة الزر
            UpdateFieldValidity(); // تحديث لون الخلفية بناءً على صحة الحقول
        }
        private void txtbBalance_Leave(object sender, EventArgs e)
        {
            UpdateProgress();
        }
    }
}