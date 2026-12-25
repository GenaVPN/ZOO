
using System;
using System.Windows;
using ZOO.Models.Product;
using ZOO.Services;

namespace ZOO
{
    public partial class AddSupplierWindow : Window
    {
        private SupplierService supplierService;

        public AddSupplierWindow(SupplierService supplierService)
        {
            InitializeComponent();
            this.supplierService = supplierService;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = SupplierNameTextBox.Text.Trim();
            string phone = SupplierPhoneTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название поставщика.");
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Введите телефон поставщика.");
                return;
            }

            Supplier supplier = new Supplier(name, phone);

            try
            {
                supplierService.AddSupplier(supplier);

                MessageBox.Show(
                    "Поставщик успешно добавлен!",
                    "Сохранение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось добавить поставщика:\n" + ex.Message,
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
