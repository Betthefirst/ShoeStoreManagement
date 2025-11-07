using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShoeStoreManagement.Models;
using ShoeStoreManagement.Services;
using ShoeStoreManagement.Data;


namespace ShoeStoreManagement.Forms
{
    public partial class ProductsForm : Form
    {
        private readonly AuthService _authService;
        private readonly Repository _repository;
        private readonly bool _canManage;
        private List<Product> _products;

        public ProductsForm(AuthService authService, bool canManage)
        {
            InitializeComponent();
            _authService = authService;
            _repository = new Repository();
            _canManage = canManage;
            ApplyStyles();
            SetupFilters();
            LoadProducts();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.White;
            this.Font = new Font("Times New Roman", 10);
            this.StartPosition = FormStartPosition.CenterScreen;

            btnAddProduct.BackColor = ColorTranslator.FromHtml("#00FA9A");
            btnAddProduct.Visible = _canManage;
        }

        private void SetupFilters()
        {
            // Настройка выпадающих списков
            cmbSort.Items.AddRange(new object[] {
                "По умолчанию",
                "Количество по возрастанию",
                "Количество по убыванию",
                "Цена по возрастанию",
                "Цена по убыванию"
            });
            cmbSort.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            try
            {
                _products = _repository.GetAllProducts();
                DisplayProducts(_products);
                SetupSupplierFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupSupplierFilter()
        {
            var suppliers = _products.Select(p => p.Supplier).Distinct().ToList();
            cmbSupplier.Items.Clear();
            cmbSupplier.Items.Add("Все поставщики");
            cmbSupplier.Items.AddRange(suppliers.ToArray());
            cmbSupplier.SelectedIndex = 0;
        }

        private void DisplayProducts(List<Product> products)
        {
            flowLayoutPanelProducts.Controls.Clear();

            foreach (var product in products)
            {
                var productPanel = CreateProductPanel(product);
                flowLayoutPanelProducts.Controls.Add(productPanel);
            }
        }

        private Panel CreateProductPanel(Product product)
        {
            var panel = new Panel
            {
                Width = 850,
                Height = 150,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5),
                Tag = product // Сохраняем продукт в Tag для доступа
            };

            // Применяем стили в зависимости от условий
            if (product.HasHighDiscount)
                panel.BackColor = ColorTranslator.FromHtml("#2E8B57");
            else if (product.IsOutOfStock)
                panel.BackColor = Color.LightBlue;
            else
                panel.BackColor = Color.White;

            // Создаем элементы управления для отображения товара
            CreateProductControls(panel, product);

            // Добавляем обработчик клика для редактирования (только для администратора)
            if (_canManage)
            {
                panel.Click += (s, e) => EditProduct(product);
            }

            return panel;
        }

        private void CreateProductControls(Panel panel, Product product)
        {
            // PictureBox для изображения
            var pictureBox = new PictureBox
            {
                Location = new Point(10, 10),
                Size = new Size(130, 130),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            try
            {
                var imageService = new ImageService();

                // Просто вызываем LoadImage - он сам решит, что загружать
                // Если product.Photo пустое - загрузит случайное из Resources
                pictureBox.Image = imageService.LoadImage(product.Photo);
            }
            catch
            {
                // Если произошла ошибка, создаем простое изображение
                pictureBox.Image = CreateErrorImage();
            }



            // Labels для информации о товаре
            var lblCategoryName = new Label
            {
                Location = new Point(150, 10),
                Size = new Size(400, 20),
                Text = $"{product.Category} | {product.Name}",
                Font = new Font("Times New Roman", 11, FontStyle.Bold)
            };

            var lblDescription = new Label
            {
                Location = new Point(150, 35),
                Size = new Size(400, 30),
                Text = $"Описание: {product.Description}",
                AutoSize = false
            };

            var lblManufacturer = new Label
            {
                Location = new Point(150, 65),
                Size = new Size(200, 20),
                Text = $"Производитель: {product.Manufacturer}"
            };

            var lblSupplier = new Label
            {
                Location = new Point(150, 85),
                Size = new Size(200, 20),
                Text = $"Поставщик: {product.Supplier}"
            };

            // Цена со скидкой
            var priceText = product.Discount > 0 ?
                $"{product.Price:C} → {product.FinalPrice:C}" :
                $"{product.Price:C}";

            var lblPrice = new Label
            {
                Location = new Point(150, 105),
                Size = new Size(200, 20),
                Text = $"Цена: {priceText}",
                Font = new Font("Times New Roman", 10, product.Discount > 0 ? FontStyle.Strikeout : FontStyle.Regular),
                ForeColor = product.Discount > 0 ? Color.Red : Color.Black
            };

            var lblUnit = new Label
            {
                Location = new Point(350, 105),
                Size = new Size(100, 20),
                Text = $"Ед.: {product.Unit}"
            };

            var lblStock = new Label
            {
                Location = new Point(560, 10),
                Size = new Size(150, 20),
                Text = $"На складе: {product.StockQuantity}",
                ForeColor = product.IsOutOfStock ? Color.Red : Color.Black
            };

            var lblDiscount = new Label
            {
                Location = new Point(560, 35),
                Size = new Size(150, 20),
                Text = $"Скидка: {product.Discount}%",
                Font = new Font("Times New Roman", 10, FontStyle.Bold),
                ForeColor = product.HasHighDiscount ? Color.White : Color.Black
            };

            // Добавляем все элементы на панель
            panel.Controls.AddRange(new Control[] {
                pictureBox, lblCategoryName, lblDescription, lblManufacturer,
                lblSupplier, lblPrice, lblUnit, lblStock, lblDiscount
            });
        }

        private Image CreateErrorImage()
        {
            Bitmap bmp = new Bitmap(130, 130);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                g.DrawString("Ошибка\nзагрузки",
                    new Font("Times New Roman", 8),
                    Brushes.Black, 25, 50);
            }
            return bmp;
        }
        
        private void EditProduct(Product product)
        {
            if (_canManage)
            {
                MessageBox.Show($"Редактирование товара: {product.Name}\nЭта функция будет реализована в следующем модуле.",
                    "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_products == null) return;

            var filtered = _products.AsEnumerable();

            // Поиск
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                var searchTerm = txtSearch.Text.ToLower();
                filtered = filtered.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.Category.ToLower().Contains(searchTerm) ||
                    p.Description.ToLower().Contains(searchTerm) ||
                    p.Manufacturer.ToLower().Contains(searchTerm) ||
                    p.Supplier.ToLower().Contains(searchTerm));
            }

            // Фильтрация по поставщику
            if (cmbSupplier.SelectedItem?.ToString() != "Все поставщики")
            {
                filtered = filtered.Where(p => p.Supplier == cmbSupplier.SelectedItem?.ToString());
            }

            // Сортировка
            switch (cmbSort.SelectedItem?.ToString())
            {
                case "Количество по возрастанию":
                    filtered = filtered.OrderBy(p => p.StockQuantity);
                    break;
                case "Количество по убыванию":
                    filtered = filtered.OrderByDescending(p => p.StockQuantity);
                    break;
                case "Цена по возрастанию":
                    filtered = filtered.OrderBy(p => p.Price);
                    break;
                case "Цена по убыванию":
                    filtered = filtered.OrderByDescending(p => p.Price);
                    break;
                default:
                    // Сортировка по умолчанию (по артикулу)
                    filtered = filtered.OrderBy(p => p.Articul);
                    break;
            }

            DisplayProducts(filtered.ToList());
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (_canManage)
            {
                MessageBox.Show("Добавление нового товара\nЭта функция будет реализована в следующем модуле.",
                    "Добавление товара", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}

