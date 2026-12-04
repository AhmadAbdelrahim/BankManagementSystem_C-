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
    public partial class ctrPersonCard : UserControl
    {
        clsClientsBusiness _CurrentClient;

        public ctrPersonCard()
        {
            InitializeComponent();
            _CurrentClient = new clsClientsBusiness();
        }

        public void LoadClientInfoByAccNum(string _accNum)
        {
            _CurrentClient = clsClientsBusiness.FindByAccountNumber(_accNum);

            if (_CurrentClient == null)
            {
                MessageBox.Show("Oops! This Client Not Found...");
            }
            else
            {
                lblAccNum.Text = _CurrentClient.AccountNumber;
                lblPincode.Text = _CurrentClient.Pincode;
                lblName.Text = _CurrentClient.Name;
                lblEmail.Text = _CurrentClient.Email;
                lblPhone.Text = _CurrentClient.Phone;
                lblBalance.Text = _CurrentClient.Balance.ToString();
                if(_CurrentClient.ImagePath != null && _CurrentClient.ImagePath != "")
                {
                    pbImage.Load(_CurrentClient.ImagePath);
                }                
            }
        }

        public void LoadClientInfoByName(string name)
        {
            _CurrentClient = clsClientsBusiness.FindByName(name);

            if (_CurrentClient == null)
            {
                MessageBox.Show("Oops! This Client Not Found...");
            }
            else
            {
                lblAccNum.Text = _CurrentClient.AccountNumber;
                lblPincode.Text = _CurrentClient.Pincode;
                lblName.Text = _CurrentClient.Name;
                lblEmail.Text = _CurrentClient.Email;
                lblPhone.Text = _CurrentClient.Phone;
                lblBalance.Text = _CurrentClient.Balance.ToString();
                if (_CurrentClient.ImagePath != null && _CurrentClient.ImagePath != "")
                {
                    pbImage.Load(_CurrentClient.ImagePath);
                }
            }
        }
    }
}
