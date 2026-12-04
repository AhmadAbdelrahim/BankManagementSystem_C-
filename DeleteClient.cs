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
    public partial class DeleteClient : Form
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

        private string _AccNum = "";

        private bool _isClientExistByAccNum = false;

        clsClientsBusiness _CurrentClient;

    
        public DeleteClient(string AccNum)
        {
            InitializeComponent();
            TopLevel = false;
            splitContainer1.Visible = false;
            btnDelete.Visible = false;

            _AccNum = AccNum;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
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
            _AccNum = textBox1.Text;

            _isClientExistByAccNum = clsClientsBusiness.IsClientExistByAccNum(_AccNum);

            if (!_isClientExistByAccNum)
            {
                MessageBox.Show("Client Not Found");
                this.Hide();
                return;
            }
            else
            {
                splitContainer1.Visible = true;
                btnDelete.Visible = true;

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
        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = ShowCustomMessage("Are you sure you want to delete account number [" + _AccNum + "]", "Confirm Delete", MessageBoxIcon.Question);

            if (result == DialogResult.OK)
            {
                if (clsClientsBusiness.DeleteClient(_AccNum))
                {
                    MessageBox.Show("Client deleted successfully", "Delete Client", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("Error deleting Client", "Delete Client", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            /*
            if (MessageBox.Show("Are you sure you want to delete account number [" +_AccNum + "]", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsClientsBusiness.DeleteClient(_AccNum))
                {
                    MessageBox.Show("Client deleted successfully", "Delete Client", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("Error deleting Client", "Delete Client", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            */
        }
        private void btnShowData_Click_1(object sender, EventArgs e)
        {
            _LoadData();
        }
    }
}
