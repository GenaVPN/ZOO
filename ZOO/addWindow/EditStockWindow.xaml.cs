using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ZOO.Models.Product;
using ZOO.Services;

namespace ZOO
{
    public partial class EditStockWindow : Window
    {
        private ProductService productService;
        private Product product;

        public EditStockWindow(ProductService productService, Product product)
        {
            InitializeComponent();

            this.productService = productService;
            this.product = product;

            ProductNameTextBlock.Text = product.Name;
            CurrentQuantityTextBlock.Text = product.StockQuantity + " шт.";

            QuantityTextBox.Text = product.StockQuantity.ToString();
            QuantityTextBox.Focus();
            QuantityTextBox.SelectAll();
        }

        // В поле разрешены только цифры
        private void QuantityTextBox_PreviewTextInput(
            object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            int quantity;

            if (!int.TryParse(QuantityTextBox.Text, out quantity) ||
                quantity < 0)
            {
                MessageBox.Show(
                    "Введите целое число, не меньше нуля.",
                    "Некорректное количество",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                productService.UpdateStock(product.Id, quantity);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось изменить количество:\n" + ex.Message,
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
