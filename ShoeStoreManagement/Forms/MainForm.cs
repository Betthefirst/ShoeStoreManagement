using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShoeStoreManagement.Services;

namespace ShoeStoreManagement.Forms
{
    public partial class MainForm : Form
    {
        private readonly AuthService _authService;

        public MainForm(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
            ApplyStyles();
            UpdateUserInfo();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.White;
            this.Font = new Font("Times New Roman", 10);
            this.StartPosition = FormStartPosition.CenterScreen;

            btnProducts.BackColor = ColorTranslator.FromHtml("#00FA9A");
            btnOrders.BackColor = ColorTranslator.FromHtml("#00FA9A");
            btnLogout.BackColor = ColorTranslator.FromHtml("#7FFF00");

            try
            {
                var logoPath = Path.Combine("Resources", "logo.png");
                if (File.Exists(logoPath))
                {
                    logoPictureBox.Image = Image.FromFile(logoPath);
                }
                else
                {
                    logoPictureBox.Image = CreateDefaultLogo();
                }
            }
            catch
            {
                logoPictureBox.Image = CreateDefaultLogo();
            }
        }

        private Image CreateDefaultLogo()
        {
            Bitmap bmp = new Bitmap(150, 80);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.DrawString("ООО Обувь", new Font("Times New Roman", 14), Brushes.Black, 10, 30);
            }
            return bmp;
        }

        private void UpdateUserInfo()
        {
            lblUserName.Text = _authService.CurrentUser?.FullName ?? "Гость";
            btnProducts.Enabled = _authService.CanViewProducts;
            btnOrders.Enabled = _authService.CanViewOrders;
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            var productsForm = new ProductsForm(_authService, _authService.CanManageProducts);
            productsForm.Show();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            var ordersForm = new OrdersForm(_authService);
            ordersForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _authService.Logout();
            var loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}
