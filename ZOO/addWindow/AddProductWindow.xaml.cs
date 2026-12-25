
using System;
using System.Globalization;
using System.Windows;
using ZOO.Models.Product;
using ZOO.Services;

namespace ZOO
{
    public partial class AddProductWindow : Window
    {
        private ProductService productService;
        private SupplierService supplierService;

        public AddProductWindow(
            ProductService productService,
            SupplierService supplierService)
        {
            InitializeComponent();

            this.productService = productService;
            this.supplierService = supplierService;

            LoadSuppliers();
        }

        // Загружаем поставщиков в выпадающий список
        private void LoadSuppliers()
        {
            SupplierComboBox.ItemsSource =
                supplierService.GetAllSuppliers();

            SupplierComboBox.DisplayMemberPath = "Name";
            SupplierComboBox.SelectedValuePath = "Id";

            SupplierComboBox.SelectedIndex = 0;
        }

        // Сохраняем товар
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();

            decimal purchasePrice;
            decimal price;
            int quantity;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название товара.");
                return;
            }

            if (!decimal.TryParse(
                PurchasePriceTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out purchasePrice) || purchasePrice < 0)
            {
                MessageBox.Show("Введите корректную закупочную цену.");
                return;
            }

            if (!decimal.TryParse(
                PriceTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену продажи.");
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out quantity)
                || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество товара.");
                return;
            }

            if (SupplierComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите поставщика.");
                return;
            }

            int supplierId =
                (int)SupplierComboBox.SelectedValue;

            Product product = new Product(
                name,
                description,
                purchasePrice,
                price,
                quantity,
                supplierId);

            try
            {
                productService.AddProduct(product);

                MessageBox.Show(
                    "Товар успешно добавлен!",
                    "Сохранение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось добавить товар:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
