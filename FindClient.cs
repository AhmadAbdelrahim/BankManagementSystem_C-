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
    public partial class FindClient : Form
    {

        private string _AccNum = "";

        private bool _isClientExistByAccNum = false;

        clsClientsBusiness _CurrentClient;


        public FindClient()
        {
            InitializeComponent();
            splitContainer1.Visible = false;
        }

        public FindClient(string AccNum)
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
                //this.Close();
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
