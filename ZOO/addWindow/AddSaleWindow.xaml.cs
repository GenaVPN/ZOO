using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ZOO.Data;
using ZOO.Models;
using ZOO.Models.Product;
using ZOO.Services;

namespace ZOO
{
    public partial class AddSaleWindow : Window
    {
        private CustomerService customerService;
        private ProductService productService;
        private AnimalService animalService;
        private SaleService saleService;

        private List<SaleItem> saleItems;

        // Животные, доступные для продажи (без тех, что уже добавлены в продажу)
        private List<Animal> availableAnimals;

        public AddSaleWindow()
        {
            InitializeComponent();

            DataStorage storage =
                ((App)Application.Current).Storage;

            customerService = new CustomerService(storage);
            productService = new ProductService(storage);
            animalService = new AnimalService(storage);
            saleService = new SaleService(storage);

            saleItems = new List<SaleItem>();

            LoadData();
        }

        // Загрузка покупателей, товаров и животных
        private void LoadData()
        {
            CustomerComboBox.ItemsSource =
                customerService.GetAllCustomers();

            ProductComboBox.ItemsSource =
                productService.GetAllProducts()
                .Where(p => p.StockQuantity > 0)
                .ToList();

            availableAnimals = animalService.GetAllAnimals()
                .Where(a => a.IsAvailableForSale)
                .ToList();

            if (CustomerComboBox.Items.Count > 0)
                CustomerComboBox.SelectedIndex = 0;

            if (ProductComboBox.Items.Count > 0)
                ProductComboBox.SelectedIndex = 0;

            RefreshAnimalList();
            UpdateStockInfo();
        }

        // Количество товара, уже добавленное в текущую продажу
        private int GetQuantityInSale(int productId)
        {
            return saleItems
                .Where(i => i.Product != null && i.Product.Id == productId)
                .Sum(i => i.Quantity);
        }

        // Обновление списка животных: уже добавленные в продажу скрываем
        private void RefreshAnimalList()
        {
            AnimalComboBox.ItemsSource = availableAnimals
                .Where(a => !saleItems.Any(
                    i => i.Animal != null && i.Animal.Id == a.Id))
                .ToList();

            if (AnimalComboBox.Items.Count > 0)
                AnimalComboBox.SelectedIndex = 0;
        }

        // Строка с остатками под выбором товара
        private void UpdateStockInfo()
        {
            if (StockInfoTextBlock == null)
                return;

            Product product =
                ProductComboBox.SelectedItem as Product;

            if (product == null)
            {
                StockInfoTextBlock.Text = "На складе: —";
                StockInfoTextBlock.Foreground =
                    (Brush)FindResource("MutedTextBrush");
                return;
            }

            int inSale = GetQuantityInSale(product.Id);
            int available = product.StockQuantity - inSale;

            StockInfoTextBlock.Text =
                "На складе: " + product.StockQuantity + " шт.   |   " +
                "уже в продаже: " + inSale + " шт.   |   " +
                "можно добавить: " + available + " шт.";

            StockInfoTextBlock.Foreground = available <= 0
                ? (Brush)FindResource("DangerTextBrush")
                : (Brush)FindResource("MutedTextBrush");
        }

        private void ProductComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            UpdateStockInfo();
        }

        // В поле количества разрешены только цифры
        private void QuantityTextBox_PreviewTextInput(
            object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        // Добавление товара в продажу
        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            Product product =
                ProductComboBox.SelectedItem as Product;

            if (product == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            int quantity;

            if (!int.TryParse(QuantityTextBox.Text, out quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество.");
                return;
            }

            int inSale = GetQuantityInSale(product.Id);

            if (inSale + quantity > product.StockQuantity)
            {
                int available = product.StockQuantity - inSale;

                MessageBox.Show(
                    "Недостаточно товара на складе.\n" +
                    "На складе: " + product.StockQuantity + " шт.\n" +
                    "Уже в продаже: " + inSale + " шт.\n" +
                    "Можно добавить: " + available + " шт.",
                    "Остаток на складе",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Если такой товар уже есть в таблице — объединяем в одну строку
            SaleItem existing = saleItems.FirstOrDefault(
                i => i.Product != null && i.Product.Id == product.Id);

            if (existing != null)
            {
                quantity += existing.Quantity;
                saleItems.Remove(existing);
            }

            SaleItem item = new SaleItem(
                product.Id,
                null,
                product.Price,
                quantity);

            item.Product = product;

            saleItems.Add(item);

            QuantityTextBox.Text = "1";

            UpdateSaleItems();
        }

        // Добавление животного в продажу
        private void AddAnimal_Click(object sender, RoutedEventArgs e)
        {
            Animal animal =
                AnimalComboBox.SelectedItem as Animal;

            if (animal == null)
            {
                MessageBox.Show("Выберите животное.");
                return;
            }

            SaleItem item = new SaleItem(
                null,
                animal.Id,
                animal.Price,
                1);

            item.Animal = animal;

            saleItems.Add(item);

            UpdateSaleItems();
        }

        // Удаление позиции из таблицы продажи
        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            SaleItem item = button.DataContext as SaleItem;

            if (item == null)
                return;

            saleItems.Remove(item);

            UpdateSaleItems();
        }

        // Обновление таблицы, итоговой суммы, остатков и списка животных
        private void UpdateSaleItems()
        {
            SaleItemsGrid.ItemsSource = null;
            SaleItemsGrid.ItemsSource = saleItems;

            decimal total = saleItems.Sum(
                item => item.UnitPrice * item.Quantity);

            TotalTextBlock.Text =
                "Итого: " + total.ToString("N2") + " ₽";

            RefreshAnimalList();
            UpdateStockInfo();
        }

        // Сохранение продажи
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (CustomerComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите покупателя.");
                return;
            }

            if (saleItems.Count == 0)
            {
                MessageBox.Show("Добавьте товары или животных в продажу.");
                return;
            }

            // Повторная проверка по актуальным остаткам перед сохранением
            List<Product> currentProducts =
                productService.GetAllProducts();

            foreach (var group in saleItems
                .Where(i => i.Product != null)
                .GroupBy(i => i.Product.Id))
            {
                Product current = currentProducts
                    .FirstOrDefault(p => p.Id == group.Key);

                int requested = group.Sum(i => i.Quantity);

                if (current == null || requested > current.StockQuantity)
                {
                    string name = current != null
                        ? current.Name
                        : group.First().Product.Name;

                    int inStock = current != null
                        ? current.StockQuantity
                        : 0;

                    MessageBox.Show(
                        "Недостаточно товара «" + name + "» на складе.\n" +
                        "В продаже: " + requested + " шт., на складе: " +
                        inStock + " шт.",
                        "Остаток на складе",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }

            int customerId =
                (int)CustomerComboBox.SelectedValue;

            Sale sale = new Sale(customerId);

            sale.Items = saleItems;

            try
            {
                saleService.AddSale(sale);

                MessageBox.Show(
                    "Продажа успешно оформлена!",
                    "Сохранение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    "Не удалось оформить продажу:\n" + ex.Message,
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
