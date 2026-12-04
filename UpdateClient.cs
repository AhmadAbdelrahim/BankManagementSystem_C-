using BusinessLayer1;
using System;
using System.Windows.Forms;

namespace BankManagementSystem
{
    public partial class UpdateClient : Form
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

        private string _AccNum = "";

        private bool _isClientExistByAccNum = false;

        clsClientsBusiness _CurrentClient;
      
        public UpdateClient(string AccNum)
        {
            InitializeComponent();
            TopLevel = false;
            splitContainer1.Visible = false;
            splitContainer2.Visible = false;
            btnUpdate.Visible = false;

            _CurrentClient = new clsClientsBusiness();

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
                return;
            }
            else
            {
                splitContainer1.Visible = true;
                splitContainer2.Visible = true;
                btnUpdate.Visible = true;

                _CurrentClient = clsClientsBusiness.FindByAccountNumber(_AccNum);

                label14.Text = _CurrentClient.Name;

                lblAN.Text = _AccNum;
                lblPincode.Text = _CurrentClient.Pincode;
                lblName.Text = _CurrentClient.Name;
                lblEmail.Text = _CurrentClient.Email;
                lblPhone.Text = _CurrentClient.Phone;
                lblBalance.Text = _CurrentClient.Balance.ToString();


                txtbAccountNumber.Text = _AccNum;
                txtbAccountNumber.Enabled = false;

                txtbPincode.Text = _CurrentClient.Pincode;
                txtbName.Text = _CurrentClient.Name;
                txtbEmail.Text = _CurrentClient.Email;
                txtbPhone.Text = _CurrentClient.Phone;
                txtbBalance.Text = _CurrentClient.Balance.ToString();


                if (_CurrentClient.ImagePath != "")
                {
                    pictureBox1.Load(_CurrentClient.ImagePath);
                }

                lnklblRemove.Visible = (_CurrentClient.ImagePath != "");        
            }
        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            _LoadData();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            _CurrentClient.Pincode = txtbPincode.Text.Trim();
            _CurrentClient.Name = txtbName.Text.Trim();
            _CurrentClient.Email = txtbEmail.Text.Trim();
            _CurrentClient.Phone = txtbPhone.Text.Trim();
            _CurrentClient.Balance = Convert.ToDouble(txtbBalance.Text.Trim());

            if (pictureBox1.ImageLocation != null)
            {
                _CurrentClient.ImagePath = pictureBox1.ImageLocation;
            }
            else
            {
                _CurrentClient.ImagePath = "";
            }

            if (_CurrentClient.Save())
            {
                MessageBox.Show("Client Update successfully", "Update Client", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error updating Client", "Update Client", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _Mode = enMode.UpdateMode;

            _LoadData();
        }

        public void ResetControls()
        {
            // إعادة تعيين عناصر التحكم إلى القيم الافتراضية
            textBox1.Text = string.Empty; // إعادة تعيين TextBox
            lblAN.Text = string.Empty;
            lblPincode.Text = string.Empty;
            lblName.Text = string.Empty;
            lblEmail.Text = string.Empty;
            lblPhone.Text = string.Empty;
            lblBalance.Text = string.Empty;
            txtbAccountNumber.Text = string.Empty;
            txtbPincode.Text = string.Empty;
            txtbName.Text = string.Empty;
            txtbEmail.Text = string.Empty;
            txtbPhone.Text = string.Empty;
            txtbBalance.Text = string.Empty;
            pictureBox1.Image = null;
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
        private void lnklblRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            lnklblRemove.Visible = false;
        }
    }
}
