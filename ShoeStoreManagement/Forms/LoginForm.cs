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
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();
            ApplyStyles();
        }

        private void ApplyStyles()
        {
            // Применение стилей согласно руководству
            this.BackColor = Color.White;
            this.Font = new Font("Times New Roman", 10);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Установка цветов согласно руководству
            btnLogin.BackColor = ColorTranslator.FromHtml("#00FA9A");
            btnGuest.BackColor = ColorTranslator.FromHtml("#7FFF00");

            // Загрузка логотипа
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
            Bitmap bmp = new Bitmap(200, 100);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.DrawString("ООО Обувь", new Font("Times New Roman", 16), Brushes.Black, 10, 40);
            }
            return bmp;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLogin.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_authService.Login(txtLogin.Text, txtPassword.Text))
            {
                var mainForm = new MainForm(_authService);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            var productsForm = new ProductsForm(_authService, false);
            productsForm.Show();
            this.Hide();
        }
    }
}

