
using System;
using System.Windows;
using ZOO.Models.Product;
using ZOO.Services;

namespace ZOO
{
    public partial class AddCustomerWindow : Window
    {
        private CustomerService customerService;

        public AddCustomerWindow(CustomerService customerService)
        {
            InitializeComponent();

            this.customerService = customerService;
        }

        // Сохранение покупателя
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите имя покупателя.");
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Введите номер телефона.");
                return;
            }

            Customer customer = new Customer(name, phone);

            try
            {
                customerService.AddCustomer(customer);

                MessageBox.Show(
                    "Покупатель успешно добавлен!",
                    "Сохранение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось добавить покупателя:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Закрытие окна
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
