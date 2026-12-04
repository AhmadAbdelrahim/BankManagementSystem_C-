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
    public partial class Deposit : Form
    {  
        private int _DepositAmount = 0;

        private string _AccNum = "";

        private bool _isClientExistByAccNum = false;

        clsClientsBusiness _CurrentClient;

        clsTransferBusiness _CurrentTransfer;

        public Deposit(string AccNum)
        {
            InitializeComponent();
            TopLevel = false;
            splitContainer1.Visible = false;
            _AccNum = AccNum;
        }

        private void _LoadData()
        {
            _AccNum = textBox1.Text;

            _isClientExistByAccNum = clsClientsBusiness.IsClientExistByAccNum(_AccNum);

            if (!_isClientExistByAccNum)
            {
                MessageBox.Show("Client Not Found");
                return;
            }
            else
            {
                splitContainer1.Visible = true;

                _CurrentClient = clsClientsBusiness.FindByAccountNumber(_AccNum);

                label14.Text = _CurrentClient.Name;

                lblAN.Text = _AccNum;
                lblPincode.Text = _CurrentClient.Pincode;
                lblName.Text = _CurrentClient.Name;
                lblEmail.Text = _CurrentClient.Email;
                lblPhone.Text = _CurrentClient.Phone;
                lblBalance.Text = _CurrentClient.Balance.ToString();

                if (_CurrentClient.ImagePath != "")
                {
                    pictureBox1.Load(_CurrentClient.ImagePath);
                }            
            }
        }      

        private void txtbAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام فقط
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Only numbers are required");
            }
        }
       
        private void btnShowData_Click(object sender, EventArgs e)
        {
            _LoadData();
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

        private void _Deposit() // إيداع
        {
            _DepositAmount = Convert.ToInt32(txtbAmount.Text.Trim());

            DialogResult result = ShowCustomMessage("Do you want perform this transaction?", "Confirm Transaction", MessageBoxIcon.Question);

            if (result == DialogResult.OK)
            {
                _CurrentClient.Deposit(_DepositAmount); // إيداع للعميل
                
                MessageBox.Show("Amount Deposited Successfully", "Amount Deposited", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }        
            else
            {
                MessageBox.Show("Operation was cancelled", "Cancel Transaction", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            _Deposit();
        }      
    }
}