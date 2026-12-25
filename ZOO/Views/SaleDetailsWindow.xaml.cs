using System.Collections.Generic;
using System.Linq;
using System.Windows;
using ZOO.Interfaces;
using ZOO.Models;
using ZOO.Models.Product;
using ZOO.Services;

namespace ZOO.Views
{
    // Карточка с подробным описанием одной продажи
    public partial class SaleDetailsWindow : Window
    {
        public SaleDetailsWindow(
            Sale sale,
            ProductService productService,
            AnimalService animalService)
        {
            InitializeComponent();

            Dictionary<int, Product> products =
                productService.GetAllProducts()
                .ToDictionary(p => p.Id);

            Dictionary<int, Animal> animals =
                animalService.GetAllAnimals()
                .ToDictionary(a => a.Id);

            List<object> rows = new List<object>();

            foreach (SaleItem item in sale.Items)
            {
                // Товар и животное обрабатываются одинаково через ISellable:
                // GetDescription() у каждого вида вернёт своё описание
                ISellable sellable = null;
                string kind;
                string missingText;

                if (item.ProductId.HasValue)
                {
                    kind = "Товар";
                    missingText = "(товар удалён)";

                    Product product;

                    if (products.TryGetValue(item.ProductId.Value, out product))
                        sellable = product;
                }
                else
                {
                    kind = "Животное";
                    missingText = "(животное удалено)";

                    Animal animal;

                    if (item.AnimalId.HasValue &&
                        animals.TryGetValue(item.AnimalId.Value, out animal))
                        sellable = animal;
                }

                string name = sellable != null ? sellable.Name : missingText;
                string details = sellable != null ? sellable.GetDescription() : "—";

                rows.Add(new
                {
                    Kind = kind,
                    Name = name,
                    Details = details,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Sum = item.UnitPrice * item.Quantity
                });
            }

            ItemsGrid.ItemsSource = rows;

            int productCount = sale.Items.Count(i => i.ProductId.HasValue);
            int animalCount = sale.Items.Count - productCount;

            Title = "Продажа № " + sale.Id;
            TitleTextBlock.Text = "Продажа № " + sale.Id;
            SubtitleTextBlock.Text = "Подробная информация об операции";

            CustomerTextBlock.Text = sale.Customer != null
                ? sale.Customer.Name
                : "—";

            PhoneTextBlock.Text = sale.Customer != null &&
                !string.IsNullOrWhiteSpace(sale.Customer.Phone)
                ? sale.Customer.Phone
                : "—";

            DateTextBlock.Text = sale.SaleDate.ToString("dd.MM.yyyy HH:mm");

            CompositionTextBlock.Text =
                "позиций: " + sale.Items.Count +
                " (товаров: " + productCount +
                ", животных: " + animalCount + ")";

            TotalTextBlock.Text =
                "Итого: " + sale.TotalAmount.ToString("N2") + " ₽";
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
