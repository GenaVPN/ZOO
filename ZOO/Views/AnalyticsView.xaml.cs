using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using ZOO.Data;
using ZOO.Models;
using ZOO.Services;

namespace ZOO.Views
{
    public partial class AnalyticsView : UserControl
    {
        private AnalyticsService analyticsService;
        private BreedService breedService;
        private DataStorage storage;

        public AnalyticsView()
        {
            InitializeComponent();

            storage = ((App)Application.Current).Storage;

            analyticsService = new AnalyticsService(storage);
            breedService = new BreedService(storage);
        }

        private void OpenQueryWindow_Click(
            object sender, RoutedEventArgs e)
        {
            AnalyticsQueryWindow window =
                new AnalyticsQueryWindow(storage);

            window.Owner = Window.GetWindow(this);

            bool? result = window.ShowDialog();

            if (result != true)
                return;

            switch (window.SelectedQueryIndex)
            {
                case 0:
                    ShowAnimals(
                        analyticsService.GetAnimalsByBreed(
                            window.SelectedBreedId));
                    break;

                case 1:
                    ShowAnimals(
                        analyticsService.GetAnimalsByAge(
                            window.SelectedAge));
                    break;

                case 2:
                    ShowAnimals(
                        analyticsService.GetAvailableAnimals());
                    break;

                case 3:
                    ShowAnimals(
                        analyticsService.GetMostExpensiveAnimals(
                            window.SelectedCount));
                    break;

                case 4:
                    ShowOutOfStockProducts();
                    break;

                case 5:
                    ShowSales(
                        window.SelectedStartDate,
                        window.SelectedEndDate);
                    break;

                case 6:
                    ShowProfit(
                        window.SelectedProfitStartDate,
                        window.SelectedProfitEndDate);
                    break;
            }
        }

        // Запросы 1–4: список животных
        private void ShowAnimals(List<Animal> animals)
        {
            ResetColumns();

            AddColumn("№", "Id", null, 60);
            AddColumn("Имя", "Name");
            AddColumn("Вид", "AnimalType");
            AddColumn("Порода", "Breed");
            AddColumn("Дата рождения", "BirthDate", "dd.MM.yyyy");
            AddColumn("Цена", "Price", "{0:N2} ₽");
            AddColumn("В продаже", "Availability", null, 100);

            ResultGrid.ItemsSource = animals
                .Select(a => new
                {
                    a.Id,
                    a.Name,
                    a.AnimalType,
                    Breed = a.Breed != null ? a.Breed.Name : "—",
                    a.BirthDate,
                    a.Price,
                    Availability = a.IsAvailableForSale ? "Да" : "Нет"
                }).ToList();
        }

        // Запрос 5: товары, которых нет на складе
        private void ShowOutOfStockProducts()
        {
            ResetColumns();

            AddColumn("Название", "Name");
            AddColumn("Описание", "Description", null, 0, 2);
            AddColumn("Поставщик", "Supplier", null, 150);
            AddColumn("Закупочная цена", "PurchasePrice", "{0:N2} ₽");
            AddColumn("Цена продажи", "Price", "{0:N2} ₽");
            AddColumn("На складе", "StockQuantity", null, 100);

            ResultGrid.ItemsSource = analyticsService
                .GetOutOfStockProducts()
                .Select(p => new
                {
                    p.Name,
                    p.Description,
                    Supplier = p.Supplier != null ? p.Supplier.Name : "—",
                    p.PurchasePrice,
                    p.Price,
                    p.StockQuantity
                }).ToList();
        }

        // Запрос 6: продажи за период
        private void ShowSales(System.DateTime start, System.DateTime end)
        {
            ResetColumns();

            AddColumn("№ продажи", "Id", null, 100);
            AddColumn("Дата и время", "SaleDate", "dd.MM.yyyy HH:mm", 160);
            AddColumn("Покупатель", "Customer");
            AddColumn("Позиций", "ItemsCount", null, 90);
            AddColumn("Сумма", "TotalAmount", "{0:N2} ₽", 130);

            ResultGrid.ItemsSource = analyticsService
                .GetSalesByPeriod(start, end)
                .Select(s => new
                {
                    s.Id,
                    s.SaleDate,
                    Customer = s.Customer != null ? s.Customer.Name : "—",
                    ItemsCount = s.Items.Count,
                    s.TotalAmount
                }).ToList();
        }

        private void ShowProfit(System.DateTime start, System.DateTime end)
        {
            ResetColumns();

            AddColumn("Период", "Period", null, 0, 1);
            AddColumn("Прибыль магазина", "Profit", "{0:N2} ₽", 0, 1);

            decimal profit = analyticsService.GetProfit(start, end);

            ResultGrid.ItemsSource = new[]
            {
                new
                {
                    Period = start.ToString("dd.MM.yyyy") + " – " +
                             end.ToString("dd.MM.yyyy"),
                    Profit = profit
                }
            };
        }

        private void ResetColumns()
        {
            ResultGrid.ItemsSource = null;
            ResultGrid.Columns.Clear();
        }

        // Добавление колонки с русским заголовком.
        // width = 0 — растягиваемая колонка (weight — её доля)
        private void AddColumn(
            string header,
            string path,
            string format = null,
            double width = 0,
            double weight = 1)
        {
            Binding binding = new Binding(path);

            if (format != null)
                binding.StringFormat = format;

            ResultGrid.Columns.Add(new DataGridTextColumn
            {
                Header = header,
                Binding = binding,
                Width = width > 0
                    ? new DataGridLength(width)
                    : new DataGridLength(weight, DataGridLengthUnitType.Star)
            });
        }
    }
}
