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
    public partial class UpdateCurrencyRate : Form
    {
        public enum enMode { AddNewMode = 1, UpdateMode = 2 }

        enMode _Mode;

        private string _Code = "";

        private bool _isCurrencyCodeExist = false;

        clsCurrenciesBusiness _Currency;

        public UpdateCurrencyRate()
        {
            InitializeComponent();
            TopLevel = false;
            splitContainer1.Visible = false;
            splitContainer2.Visible = false;


            //btnUpdate.Visible = false;

            _Currency = new clsCurrenciesBusiness();

            textBox1.CharacterCasing = CharacterCasing.Upper;

        }

        private void _LoadData()
        {
            _Code = textBox1.Text.Trim();

            _isCurrencyCodeExist = clsCurrenciesBusiness.IsCurrencyCodeExist(_Code);

            if (!_isCurrencyCodeExist)
            {
                MessageBox.Show("Currency Code Not Found");
                return;
            }
            else
            {
                splitContainer1.Visible = true;
                splitContainer2.Visible = true;


                _Currency = clsCurrenciesBusiness.FindByCode(_Code);

                label14.Text = _Currency.Code;

                lblCountry.Text = _Currency.CountryName;
                lblCode.Text = _Currency.Code;
                lblName.Text = _Currency.CurrencyName;
                lblRate.Text = _Currency.Rate.ToString("F4"); // Format to 2 decimal places
            }
        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void _RefershData()
        {
            lblCountry.Text = _Currency.CountryName;
            lblCode.Text = _Currency.Code;
            lblName.Text = _Currency.CurrencyName;
            lblRate.Text = _Currency.Rate.ToString("F4"); // Format to 2 decimal places
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            _Currency.Rate = textBox2.Text.Trim().ToString() == "" ? 0.0f : Convert.ToSingle(textBox2.Text.Trim());

            if (_Currency.Save())
            {
                MessageBox.Show("Currency Rate Update successfully", "Update Rate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //ClearFields();            
            }
            else
            {
                MessageBox.Show("Error updating Rate", "Update Rate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _RefershData();
            _Mode = enMode.UpdateMode;
        }
    }
}
