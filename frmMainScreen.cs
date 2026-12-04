using BusinessLayer1;
using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;


namespace BankManagementSystem
{
    public partial class frmMainScreen : Form
    {
        private Panel _pnlContainer;

        private string _client = "";
        private string _user = "";

        public clsEmployeesBusiness _CurrentEmployee { get; private set; }
        public clsClientsBusiness _CurrentClient { get; private set; }

        // متغير لتتبع النموذج الفرعي الحالي
        private Form activeChildForm = null;

        private void CenterChildForm(Form form)
        {
            form.Location = new Point(
                (_pnlContainer.Width - form.Width) / 2,
                (_pnlContainer.Height - form.Height) / 2
            );
        }

        // دالة لفتح نموذج فرعي
        private void OpenChildForm(Form childForm)
        {
            this.SuspendLayout();
            _pnlContainer.SuspendLayout();
                     
            if (activeChildForm != null && activeChildForm != childForm)
            {
                _pnlContainer.Controls.Remove(activeChildForm);
                if (!activeChildForm.IsDisposed)
                {
                    activeChildForm.Dispose(); // تحرير الموارد
                }
            }

            // تهيئة الفورم الجديد
            childForm.TopLevel = false;
            childForm.Dock = DockStyle.None;
            childForm.FormBorderStyle = FormBorderStyle.None;
           
            _pnlContainer.Controls.Add(childForm);
            childForm.SuspendLayout(); // إضافة                                       
            childForm.ResumeLayout();  // إعدادات childForm

            // تحديد حجم وموقع الفورم الفرعي ليكون في المنتصف
            childForm.Size = new Size(_pnlContainer.Width - 20, _pnlContainer.Height - 20); // مع هامش صغير

            CenterChildForm(childForm);         

            childForm.BringToFront();
            childForm.Show();

            activeChildForm = childForm;

            _pnlContainer.ResumeLayout(false);

            this.ResumeLayout(true);
        }      
   
        public frmMainScreen(clsEmployeesBusiness employee)
        {
            InitializeComponent();

            _CurrentEmployee = employee ?? throw new ArgumentNullException(nameof(employee));

            _pnlContainer = new clsDoubleBufferedPanel();

            _pnlContainer.Dock = DockStyle.Fill;
            this.Controls.Add(_pnlContainer);

            // إضافة معالج حدث لتغيير الحجم
            _pnlContainer.SizeChanged += (sender, e) =>
            {
                if (activeChildForm != null)
                {
                    CenterChildForm(activeChildForm);
                }
            };
        }
    
        private void frmMainScreen_Load(object sender, EventArgs e)
        {
            lblShowUsername.Text = _CurrentEmployee.Username;
            lblShowDate2.Text = DateTime.Now.ToString("dd/MM/yyyy");
            timer1.Start();
        }

        private void _HideHomeUIElements()
        {
            pictureBox1.Visible = false;         
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblShowTime2.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // إذا كان هناك نموذج فرعي مفتوح، قم بإغلاقه
            if (activeChildForm != null)
            {
                activeChildForm.Hide();

                activeChildForm = null; // إعادة تعيين المتغير
            }

            _pnlContainer.Controls.Clear();

            // إعادة تعيين عنوان النموذج الرئيسي إلى الافتراضي
            this.Text = "Home"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            // إظهار عناصر الصفحة الرئيسية
            pictureBox1.Visible = true;
        }
        private void showClientsListToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pClientList))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Clients Screen"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            ClientsScreen clientScreen = new ClientsScreen(_CurrentEmployee);
            OpenChildForm(clientScreen);
            _HideHomeUIElements();
        }
        private void addNewClientToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pAddNewClient))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Add New Client"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            AddNewClient addNewClient = new AddNewClient(-1);
            OpenChildForm(addNewClient);
            _HideHomeUIElements();
        }
        private void deleteClientToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pDeleteClient))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Delete Client"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            DeleteClient deleteClient = new DeleteClient(_client);
            OpenChildForm(deleteClient);
            _HideHomeUIElements();
        }
        private void updateClientToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pUpdateClient))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Update Client"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            UpdateClient updateClient = new UpdateClient(_client);
            OpenChildForm(updateClient);
            _HideHomeUIElements();
        }
        private void findClientToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pFindClient))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Find Client"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            FindClient findClient = new FindClient();
            OpenChildForm(findClient);
            _HideHomeUIElements();
        }
        private void depositToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pTransactions))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Deposit"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            Deposit deposit = new Deposit(_client);
            OpenChildForm(deposit);
            _HideHomeUIElements();
        }
        private void withdrawToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pTransactions))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Withdraw"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            Withdraw withdraw = new Withdraw(_client);
            OpenChildForm(withdraw);
            _HideHomeUIElements();
        }
        private void totalBalancesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pTransactions))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Total Balances"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            TotalBalances totalBalances = new TotalBalances();
            OpenChildForm(totalBalances);
            _HideHomeUIElements();
        }
        private void transferToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pTransactions))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Transfers"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            Transfers transfers = new Transfers(-1, _CurrentEmployee);
            OpenChildForm(transfers);
            _HideHomeUIElements();
        }
        private void transferLogsListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pTransactions))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Transfer Logs List"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            TransferLogsList transferLogsList = new TransferLogsList();
            OpenChildForm(transferLogsList);
            _HideHomeUIElements();
        }
        private void listCurrenciesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pCurrencies))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "List Currencies"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            ListCurrencies listCurrencies = new ListCurrencies();
            OpenChildForm(listCurrencies);
            _HideHomeUIElements();
        }
        private void findCurrencyToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pCurrencies))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Find Currency"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            FindCurrency findCurrency = new FindCurrency();
            OpenChildForm(findCurrency);
            _HideHomeUIElements();
        }
        private void updateRateToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pCurrencies))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Update Currency Rate"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            UpdateCurrencyRate updateCurrencyRate = new UpdateCurrencyRate();
            OpenChildForm(updateCurrencyRate);
            _HideHomeUIElements();
        }
        private void currencyCalculatorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pCurrencies))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Currency Calculator"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            CurrencyCalculator currencyCalculator = new CurrencyCalculator();
            OpenChildForm(currencyCalculator);
            _HideHomeUIElements();
        }
        private void showUsersListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pManageUsers))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Users List"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            UsersList usersList = new UsersList();
            OpenChildForm(usersList);
            _HideHomeUIElements();
        }
        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pManageUsers))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Add New User"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            AddNewUser addNewUser = new AddNewUser(-1);
            OpenChildForm(addNewUser);
            _HideHomeUIElements();
        }
        private void deleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pManageUsers))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Delete User"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            DeleteUser deleteUser = new DeleteUser(_user, _CurrentEmployee);
            OpenChildForm(deleteUser);
            _HideHomeUIElements();
        }
        private void updateUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pManageUsers))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Update User"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            UpdateUser updateUser = new UpdateUser(_user);
            OpenChildForm(updateUser);
            _HideHomeUIElements();
        }
        private void findUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pManageUsers))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Find User"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            FindUser findUser = new FindUser(_user);
            OpenChildForm(findUser);
            _HideHomeUIElements();
        }
        private void loginRegistersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPermissionHelper.CheckPermission(_CurrentEmployee, clsEmployeesBusiness.enPermissions.pLoginRegisters))
            {
                clsPermissionHelper.ShowAccessDeniedMessage();
                return;
            }

            this.Text = "Login Registers"; // يمكنك تغيير هذا إلى العنوان الذي تريده

            LoginRegisters loginRegisters = new LoginRegisters(-1, _CurrentEmployee);
            OpenChildForm(loginRegisters);
            _HideHomeUIElements();
        }
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.DefaultDesktopOnly, false) == DialogResult.No)
            {
                return;
            }
            else
            {
                this.Hide();
                frmLoginScreen LoginScreen = new frmLoginScreen();
                LoginScreen.ShowDialog();
            }
        }
    }
}