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
    public partial class ctrPersonCardWithFilter : UserControl
    {
        private string AccNum { get; set; }
        private string Name { get; set; }

        clsClientsBusiness _CurrentClient;

        public ctrPersonCardWithFilter()
        {
            InitializeComponent();
            _CurrentClient = new clsClientsBusiness();
        }

        private void ctrPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0; // Set default selection to the first item in the combo box
        }

        public void LoadDataWithFilter()
        {
            string InputData = txtbFind.Text.Trim();

            if (comboBox1.SelectedIndex == 0)
            {                
                _CurrentClient = clsClientsBusiness.FindByAccountNumber(InputData);
                ctrPersonCard1.LoadClientInfoByAccNum(InputData);
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                _CurrentClient = clsClientsBusiness.FindByName(InputData);
                ctrPersonCard1.LoadClientInfoByName(InputData);
            }        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadDataWithFilter();
        }
    }
}
