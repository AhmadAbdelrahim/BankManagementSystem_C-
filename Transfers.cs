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
    public partial class Transfers : Form
    {
        public enum enMode { AddNewMode = 1, UpdateMode = 2 }

        enMode _Mode;

        int _transID;

        private string _SCAccNum = "";

        private string _DCAccNum = "";

        private bool _isClientExistByAccNum = false;

        private double _amount = 0;

        clsTransferBusiness _CurrentTransfer;

        private clsClientsBusiness _SourceClient;

        private clsClientsBusiness _DestinationClient;

        public clsEmployeesBusiness _CurrentEmployee { get; private set; }


        public Transfers(int TransID, clsEmployeesBusiness currentEmployee)
        {
            InitializeComponent();
            TopLevel = false;
            splitContainer1.Visible = false;
            splitContainer2.Visible = false;

            _transID = TransID;

            if (_transID == -1)
                _Mode = enMode.AddNewMode;
            else
                _Mode = enMode.UpdateMode;

            _CurrentTransfer = new clsTransferBusiness(); // تهيئة كائن clsTransferBusiness

            _CurrentEmployee = currentEmployee; // تهيئة _CurrentEmployee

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

        public bool Transfer()
        {
            _amount = Convert.ToDouble(textBox3.Text);

            if (_amount > _SourceClient.Balance)
            {
                return false;
            }

            _SourceClient.Withdraw(_amount); // سحب

            _DestinationClient.Deposit(_amount); // ايداع للعميل 

            return true;
        }

        private void _LoadDataSourceClient()
        {
            _SCAccNum = textBox1.Text;

            _isClientExistByAccNum = clsClientsBusiness.IsClientExistByAccNum(_SCAccNum);

            if (!_isClientExistByAccNum)
            {
                MessageBox.Show("Client Not Found");
                return;
            }
            else
            {
                _SourceClient = clsClientsBusiness.FindByAccountNumber(_SCAccNum);

                splitContainer1.Visible = true;
                               
                label14.Text = _SourceClient.Name;

                lblANSC.Text = _SCAccNum;
                lblPincodeSC.Text = _SourceClient.Pincode;
                lblNameSC.Text = _SourceClient.Name;
                lblEmailSC.Text = _SourceClient.Email;
                lblPhoneSC.Text = _SourceClient.Phone;
                lblBalanceSC.Text = _SourceClient.Balance.ToString();
            }
        }

        private void _LoadDataDestinationClient()
        {
            _DCAccNum = textBox2.Text;

            _isClientExistByAccNum = clsClientsBusiness.IsClientExistByAccNum(_DCAccNum);

            if (!_isClientExistByAccNum)
            {
                MessageBox.Show("Client Not Found");
                return;
            }
            else
            {
                _DestinationClient = clsClientsBusiness.FindByAccountNumber(_DCAccNum);

                splitContainer2.Visible = true;

                label2.Text = _DestinationClient.Name;

                lblANDC.Text = _DCAccNum;
                lblPincodeDC.Text = _DestinationClient.Pincode;
                lblNameDC.Text = _DestinationClient.Name;
                lblEmailDC.Text = _DestinationClient.Email;
                lblPhoneDC.Text = _DestinationClient.Phone;
                lblBalanceDC.Text = _DestinationClient.Balance.ToString();
            }
        }

        private void btnShowDataFrom_Click(object sender, EventArgs e)
        {
            _LoadDataSourceClient();
        }

        private void btnShowDataTo_Click(object sender, EventArgs e)
        {
            _LoadDataDestinationClient();
        }

        private void _Transfer()
        {
            if (!(double.TryParse(textBox3.Text, out _amount)))
            {
                MessageBox.Show("Please enter a valid amount.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //_amount = Convert.ToInt32(textBox3.Text);

            _CurrentTransfer.Date_Time = DateTime.Now;
            _CurrentTransfer.S_Account = _SourceClient.AccountNumber;
            _CurrentTransfer.D_Account = _DestinationClient.AccountNumber;
            _CurrentTransfer.Amount = _amount;
            _CurrentTransfer.S_Balance = _SourceClient.Balance;
            _CurrentTransfer.D_Balance = _DestinationClient.Balance;
            _CurrentTransfer.Username = _CurrentEmployee.Username;

            DialogResult result = ShowCustomMessage("Do you want perform this transaction?", "Confirm Transaction", MessageBoxIcon.Question);
         
            if (result == DialogResult.OK)
            {
                if (!Transfer())
                {
                    MessageBox.Show("Amount exceeds the available balance, Enter Another Amount: ", "Transfer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
                    if (_CurrentTransfer.Save())
                    {
                        MessageBox.Show("Transfer Done Successfully...", "Transfer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // إعادة تعيين الحقول بعد النجاح
                        ResetFields();
                    }
                    else
                    {
                        MessageBox.Show("Error saving Employee", "Save Employee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    _Mode = enMode.UpdateMode;
                }
            }
            else
            {
                MessageBox.Show("Operation was cancelled", "Cancel Transaction", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
        }

        private void ResetFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            splitContainer1.Visible = false;
            splitContainer2.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _Transfer();
        }
    }
}