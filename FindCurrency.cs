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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace BankManagementSystem
{
    public partial class FindCurrency : Form
    {

        private string _Code = "";        

        private bool _isCurrencyCodeExist = false;

        private bool _isCountryNameExist = false;

        clsCurrenciesBusiness _Currency;

        public FindCurrency()
        {
            InitializeComponent();
            TopLevel = false;
            splitContainer1.Visible = false;

            _Currency = new clsCurrenciesBusiness();

            rbCode.Checked = true; // Default to Code search

        }

        private void _SetTextBoxFontBold(TextBox textBox, bool isBold)
        {
            // الحصول على الخط الحالي
            Font currentFont = textBox1.Font;

            // إنشاء خط جديد بناءً على الخط الحالي مع تعيين خاصية Bold
            Font newFont = new Font(currentFont.FontFamily, currentFont.Size, isBold ? FontStyle.Bold : FontStyle.Regular);

            // تعيين الخط الجديد لعنصر TextBox
            textBox1.Font = newFont;
        }

        private void rbCode_CheckedChanged(object sender, EventArgs e)
        {
            // تعيين خاصية Bold إلى false لعنصر TextBox
            _SetTextBoxFontBold(textBox1, false);
            textBox1.ForeColor = Color.Gray;

            textBox1.Text = "Enter Currency Code...";

        }

        private void rbCountry_CheckedChanged(object sender, EventArgs e)
        {
            // تعيين خاصية Bold إلى false لعنصر TextBox
            _SetTextBoxFontBold(textBox1, false);
            textBox1.ForeColor = Color.Gray;

            textBox1.Text = "Enter Country Name...";
        }

        private void _CharacterCasing()
        {
            if(rbCode.Checked)
            {
                textBox1.CharacterCasing = CharacterCasing.Upper;
            }
            else if(rbCountry.Checked)
            {
                textBox1.CharacterCasing = CharacterCasing.Normal;
            }
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Enter Currency Code..." || textBox1.Text == "Enter Country Name...")
            {
                //_CharacterCasing();

                textBox1.Clear();
                textBox1.ForeColor = Color.Black;
                // تعيين خاصية Bold إلى false لعنصر TextBox
                _SetTextBoxFontBold(textBox1, true);
            }
        }

        private void _LoadData(string code)
        {
            if (rbCode.Checked)            
            {
                _isCurrencyCodeExist = clsCurrenciesBusiness.IsCurrencyCodeExist(code);

                if (!_isCurrencyCodeExist)
                {
                    MessageBox.Show("Currency Code Not Found");
                    return;
                }
                else
                {
                    splitContainer1.Visible = true;

                    _Currency = clsCurrenciesBusiness.FindByCode(code);

                    label14.Text = _Currency.Code;

                    lblCountry.Text = _Currency.CountryName;
                    lblCode.Text = _Currency.Code;
                    lblName.Text = _Currency.CurrencyName;
                    lblRate.Text = _Currency.Rate.ToString("F2"); // Format to 2 decimal places
                }
            }
            else if (rbCountry.Checked)
            {
                _isCountryNameExist = clsCurrenciesBusiness.IsCountryNameExist(code);

                if (!_isCountryNameExist)
                {
                    MessageBox.Show("Country Name Not Found");
                    return;
                }
                else
                {
                    splitContainer1.Visible = true;

                    _Currency = clsCurrenciesBusiness.FindByCountryName(code);

                    label14.Text = _Currency.CountryName;

                    lblCountry.Text = _Currency.CountryName;
                    lblCode.Text = _Currency.Code;
                    lblName.Text = _Currency.CurrencyName;
                    lblRate.Text = _Currency.Rate.ToString("F2"); // Format to 2 decimal places
                }
            }
            else
            {
                MessageBox.Show("Please select Code or Country");
            }
        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            _Code = textBox1.Text.Trim();
            _LoadData(_Code);
        }

      






        /*    
        private void DgvClients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // إعادة تعيين لون جميع رؤوس الأعمدة للون الافتراضي
            foreach (DataGridViewColumn col in dgvClients.Columns)
            {
                col.HeaderCell.Style.BackColor = Color.BlueViolet;
                col.HeaderCell.Style.ForeColor = Color.White;
            }

            // إذا كان هناك خلية حالية صالحة
            if (e.ColumnIndex >= 0)
            {
                // تلوين رأس العمود الذي حُددت إحدى خلاياه
                dgvClients.Columns[e.ColumnIndex].HeaderCell.Style.BackColor = Color.Yellow;
                dgvClients.Columns[e.ColumnIndex].HeaderCell.Style.ForeColor = Color.Black;
            }
        }

        private void txtbFind_TextChanged(object sender, EventArgs e)
        {

            //AccNum = txtbFind.Text.Trim();
            //dgvClients.DataSource = clsClientsBusiness.FindClientByAccountNumber(AccNum);

            if (radioButton1.Checked)
            {
                AccNum = txtbFind.Text.Trim();
                dgvClients.DataSource = clsClientsBusiness.FindClientByAccountNumber(AccNum);
            }
            else if (radioButton2.Checked)
            {
                Name = txtbFind.Text.Trim();
                dgvClients.DataSource = clsClientsBusiness.FindClientByName(Name);
            }
            else if (radioButton3.Checked)
            {
                searchTerm = txtbFind.Text.Trim();

                // إذا تم الضغط على Backspace وأصبح الحقل فارغًا
                if (string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = ""; // أو تعيينه إلى string.Empty
                }

                // استدعاء الدالة التي تنفذ الاستعلام مع searchTerm
                DataTable results = clsClientsBusiness.FindClientByBalance(searchTerm);
                dgvClients.DataSource = results;
            }
            _CountRows();
        }  

        private void button1_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = !groupBox1.Visible;
        }

        private void SetPlaceholder()
        {
            if (string.IsNullOrEmpty(txtbFind.Text) || radioButton1.Checked)
            {
                txtbFind.ForeColor = Color.Gray;
                txtbFind.Text = "Enter Account Number...";
            }
            else if (radioButton2.Checked)
            {
                txtbFind.Text = "Enter Name...";
            }
            else if (radioButton3.Checked)
            {
                txtbFind.Text = "Enter Balance...";
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            SetPlaceholder();
            _RefreshClientsList();
        }
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            SetPlaceholder();
            txtbFind.ForeColor = Color.Gray;
            _RefreshClientsList();
        }
        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            SetPlaceholder();
            txtbFind.ForeColor = Color.Gray;
            _RefreshClientsList();
        }
        private void txtbFind_Leave(object sender, EventArgs e)
        {
            if (txtbFind.Text == "")
            {
                radioButton1.Checked = true;
                SetPlaceholder();
                txtbFind.ForeColor = Color.Gray;
                _RefreshClientsList();
            }
        }
        private void txtbFind_Enter(object sender, EventArgs e)
        {
            if (txtbFind.Text != "")
            {
                dgvClients.DataSource = clsClientsBusiness.FindClientByAccountNumber(AccNum);
                txtbFind.ForeColor = Color.Black;
                _RefreshClientsList();
                txtbFind.Clear();
            }

            else if (radioButton1.Checked)
            {
                dgvClients.DataSource = clsClientsBusiness.FindClientByAccountNumber(AccNum);
                txtbFind.ForeColor = Color.Black;
                _RefreshClientsList();
                txtbFind.Clear();
            }
            else if (radioButton2.Checked)
            {
                dgvClients.DataSource = clsClientsBusiness.FindClientByName(Name);
                txtbFind.ForeColor = Color.Black;
                _RefreshClientsList();
                txtbFind.Clear();
            }
            else if (radioButton3.Checked)
            {
                dgvClients.DataSource = clsClientsBusiness.FindClientByBalance(searchTerm);
                txtbFind.ForeColor = Color.Black;
                _RefreshClientsList();
                txtbFind.Clear();
            }
        }

        // يجب ربط كل radio button بحدث منفصل أو استخدام طريقة واحدة مع تحديد الاتجاه
        /*
        private void radioSort_CheckedChanged(object sender, EventArgs e)
        {
            if (!((RadioButton)sender).Checked) return;

            ListSortDirection direction = (sender == radioAscending)
                ? ListSortDirection.Ascending
                : ListSortDirection.Descending;

            // تحديد العمود بناءً على radioButton المحدد للبحث
        }
        */

        /*
        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
                dgvClients.Sort(dgvClients.Columns[1], ListSortDirection.Ascending);

            if (radioButton2.Checked == true)
                dgvClients.Sort(dgvClients.Columns[3], ListSortDirection.Ascending);

            if (radioButton3.Checked == true)
                dgvClients.Sort(dgvClients.Columns[6], ListSortDirection.Ascending);
        }
        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
                dgvClients.Sort(dgvClients.Columns[1], ListSortDirection.Descending);

            if (radioButton2.Checked == true)
                dgvClients.Sort(dgvClients.Columns[3], ListSortDirection.Descending);

            if (radioButton3.Checked == true)
                dgvClients.Sort(dgvClients.Columns[6], ListSortDirection.Descending);
        }


        private void btnAddNewClient_Click(object sender, EventArgs e)
        {
            frmAddNewClient fAE = new frmAddNewClient(-1);
            fAE.ShowDialog();
            _RefreshClientsList();
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddNewClient frm = new frmAddNewClient((int)dgvClients.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshClientsList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this client [" + dgvClients.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsClientsBusiness.DeleteClient((int)dgvClients.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Client deleted successfully", "Delete Contact", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshClientsList();
                }
                else
                    MessageBox.Show("Error deleting Client", "Delete Contact", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        */
    }
}
