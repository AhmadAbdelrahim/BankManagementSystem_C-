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
    public partial class CustomMessageBoxForm : Form
    {
        
        public CustomMessageBoxForm()
        {
            InitializeComponent();

            //CreateCustomTitleBar();
        }

        private void CreateCustomTitleBar()
        {
            // إخفاء العنوان الأصلي
            this.FormBorderStyle = FormBorderStyle.None;

            // إنشاء لوحة العنوان المخصصة
            Panel titlePanel = new Panel
            {
                Height = 20,
                Dock = DockStyle.Top,
                BackColor = Color.LightGray
            };

            // إضافة نص العنوان
            Label titleLabel = new Label
            {
                Text = "عنوان النموذج المخصص",
                Font = new Font("Arial", 12, FontStyle.Bold), // حجم الخط هنا
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            titlePanel.Controls.Add(titleLabel);

            // إضافة زر الإغلاق
            Button closeButton = new Button
            {
                Text = "X",
                Dock = DockStyle.Right,
                Width = 30
            };
            closeButton.Click += (s, e) => this.Close();
            titlePanel.Controls.Add(closeButton);

            // إضافة اللوحة إلى النموذج
            this.Controls.Add(titlePanel);
        }

        // دالة لتعيين الأيقونة والنص
        public void SetMessage(string message, MessageBoxIcon icon)
        {
            lblMessage.Text = message;

            // تعيين الأيقونة بناءً على النوع
            switch (icon)
            {
                case MessageBoxIcon.Information:
                    pictureBoxIcon.Image = SystemIcons.Information.ToBitmap();
                    break;
                case MessageBoxIcon.Warning:
                    pictureBoxIcon.Image = SystemIcons.Warning.ToBitmap();
                    break;
                case MessageBoxIcon.Error:
                    pictureBoxIcon.Image = SystemIcons.Error.ToBitmap();
                    break;
                case MessageBoxIcon.Question:
                    pictureBoxIcon.Image = SystemIcons.Question.ToBitmap();
                    break;
                default:
                    pictureBoxIcon.Image = null;
                    break;
            }
        }

        // أحداث الأزرار
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
