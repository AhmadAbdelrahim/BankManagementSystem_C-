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
    public partial class CurrencyCalculator : Form
    {
        private string _Code1 = "";

        private string _Code2 = "";

        private float _Amount = 0.0f;

        private bool _isCurrencyCodeExist1 = false;
        private bool _isCurrencyCodeExist2 = false;

        clsCurrenciesBusiness _Currency1;

        clsCurrenciesBusiness _Currency2;


        public CurrencyCalculator()
        {
            InitializeComponent();

            _Currency1 = new clsCurrenciesBusiness();
            _Currency2 = new clsCurrenciesBusiness();


            splitContainer1.Visible = false;
            splitContainer2.Visible = false;
            splitContainer3.Visible = false;
            splitContainer4.Visible = false;

        }

        // تحويل دينار للدولار
        float ConvertToUSD(float Amount)
        {
            return (float)(Amount / _Currency1.Rate);  //الـ Rate اللي ان اواقف عليه حالياً
        }

        // بنحول دينار للدولار ثم نحول الدولار للجنيه .. تحويل دنيار للجنيه
        float ConvertToOtherCurrencty(float Amount)
        {
            float AmountInUSD = ConvertToUSD(Amount);  // دي بتحول اي عملة للدولار

            if (_Currency2.Code == "USD")
            {
                return AmountInUSD;             //ودي بتخلص هنا لو بدي تحويل اي عملة للدولار
            }

            return (float)(AmountInUSD * _Currency2.Rate);   // ودي بتحول الدولار للعملة اللي عاوزها
        }

        private void _PrintCurrencyCard1()
        {
            lblNameCard1.Text = _Currency1.Code;

            lblCountry1.Text = _Currency1.CountryName;
            lblCode1.Text = _Currency1.Code;
            lblName1.Text = _Currency1.CurrencyName;
            lblRate1.Text = _Currency1.Rate.ToString("F4"); // Format to 2 decimal places
        }

        private void _PrintCurrencyCard2()
        {
            lblNameCard2.Text = _Currency2.Code;

            lblCountry2.Text = _Currency2.CountryName;
            lblCode2.Text = _Currency2.Code;
            lblName2.Text = _Currency2.CurrencyName;
            lblRate2.Text = _Currency2.Rate.ToString("F4"); // Format to 2 decimal places
        }


        private void _Load()
        {
            _Currency1.Code = txtbCode1.Text.Trim();
         
            _Currency2.Code = txtbCode2.Text.Trim();
           
            _Amount = Convert.ToInt16(txtbAmount.Text.Trim());

            splitContainer3.Visible = true;
            splitContainer4.Visible = true;

            _Currency1 = clsCurrenciesBusiness.FindByCode(_Currency1.Code);
            _Currency2 = clsCurrenciesBusiness.FindByCode(_Currency2.Code);

          
            if(!(_Currency1.Code == "USD"))
            {
                splitContainer1.Visible = true;
                splitContainer2.Visible = true;

                _PrintCurrencyCard1();

                label1.Text = $"Convert From {_Currency1.Code} To USD";

                float AmountInUSD = ConvertToUSD(_Amount);

                label11.Text = $"{_Amount} {_Currency1.Code} = {AmountInUSD} USD";
            }

            if (_Currency2.Code == "USD")
            {
                return;
            }

            _PrintCurrencyCard2();

            label10.Text = $"Convert From {_Currency1.Code} To {_Currency2.Code}";

            float AmountInCurrency2 = ConvertToOtherCurrencty(_Amount);

            label13.Text = $" {_Amount} {_Currency1.Code} = {AmountInCurrency2} {_Currency2.Code} ";

           

            /*
            _isCurrencyCodeExist = clsCurrenciesBusiness.IsCurrencyCodeExist(_Currency1.Code);

            if (!_isCurrencyCodeExist)
            {
                MessageBox.Show("Currency Code Not Found");
                return;
            }
            else
            {
                label14.Text = _Currency1.Code;

                lblCountry.Text = _Currency1.CountryName;
                lblCode.Text = _Currency1.Code;
                lblName.Text = _Currency1.CurrencyName;
                lblRate.Text = _Currency1.Rate.ToString("F4"); // Format to 2 decimal places
            }
            */
        }

        private void btnExchange_Click(object sender, EventArgs e)
        {
            _Load();
        }

    }
}
