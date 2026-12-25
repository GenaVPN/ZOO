using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ZOO.Data;
using ZOO.Models;
using ZOO.Services;
using ZOO.Views;

namespace ZOO
{
    public partial class MainWindow : Window
    {
        private AnimalService animalService;
        private BreedService breedService;
        private SupplierService supplierService;
        private ProductService productService;
        private CustomerService customerService;

        public MainWindow()
        {
            InitializeComponent();

            DataStorage storage = ((App)Application.Current).Storage;

            animalService = new AnimalService(storage);
            breedService = new BreedService(storage);
            supplierService = new SupplierService(storage);
            productService = new ProductService(storage);
            customerService = new CustomerService(storage);

            Animals_Click(null, null);
        }



        // Нажатие кнопки добавления животного

        private void AddAnimal_Click(object sender, RoutedEventArgs e)
        {
            AddAnimalWindow window =
                new AddAnimalWindow(animalService, breedService);

            window.Owner = this;

            bool? result = window.ShowDialog();

            if (result == true)
            {
                AnimalsView view =
                    MainContent.Content as AnimalsView;

                if (view != null)
                {
                    view.LoadAnimals();
                }
            }
        }



        private void AddBreed_Click(object sender, RoutedEventArgs e)
        {
            AddBreedWindow window = new AddBreedWindow(breedService);

            window.Owner = this;

            bool? result = window.ShowDialog();

            if (result == true)
            {
                ReferenceView view = MainContent.Content as ReferenceView;

                if (view != null)
                    view.Reload();
            }
        }

        private void AddSupplier_Click(object sender, RoutedEventArgs e)
        {
            AddSupplierWindow window =
                new AddSupplierWindow(supplierService);

            window.Owner = this;

            bool? result = window.ShowDialog();

            if (result == true)
            {
                ReferenceView view = MainContent.Content as ReferenceView;

                if (view != null)
                    view.Reload();
            }
        }


        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            AddProductWindow window =
    new AddProductWindow(productService, supplierService);

            window.Owner = this;

            bool? result = window.ShowDialog();

            if (result == true)
            {
                ProductsView view =
                    MainContent.Content as ProductsView;

                if (view != null)
                {
                    view.LoadProducts();
                }
            }
        }

        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            AddCustomerWindow window =
                new AddCustomerWindow(customerService);

            window.Owner = this;
            bool? result = window.ShowDialog();

            if (result == true)
            {
                ReferenceView view = MainContent.Content as ReferenceView;

                if (view != null)
                    view.Reload();
            }
        }


        private void AddSale_Click(object sender, RoutedEventArgs e)
        {
            AddSaleWindow window = new AddSaleWindow();

            window.Owner = this;

            bool? result = window.ShowDialog();

            if (result == true)
            {
                SalesView view =
                    MainContent.Content as SalesView;

                if (view != null)
                    view.LoadSales();
            }
        }


        private void Delete_Click(object sender, RoutedEventArgs e)
        {


            View deletable = MainContent.Content as View;

            if (deletable != null)
            {
                deletable.DeleteSelected();
            }
        }




        // Разделы бокового меню


        private void Animals_Click(object sender, RoutedEventArgs e)
        {
            SetActiveMenu(MenuAnimalsButton);

            ShowSection(
                "Животные",
                "Список зарегистрированных животных");


            AddAnimalButton.Visibility = Visibility.Visible;
            DeleteButton.Visibility = Visibility.Visible;

            MainContent.Content = new ZOO.Views.AnimalsView();
            MainContent.Visibility = Visibility.Visible;
        }


        private void Breeds_Click(object sender, RoutedEventArgs e)
        {
            SetActiveMenu(MenuBreedsButton);

            ShowSection(
                "Породы",
                "Раздел управления породами животных");

            AddBreedButton.Visibility = Visibility.Visible;
            DeleteButton.Visibility = Visibility.Visible;

            MainContent.Content = new ReferenceView(
                () => breedService.GetAllBreeds(),
                breedService.DeleteBreed,
                "Выберите породу для удаления.",
                "Нельзя удалить породу: в базе есть животные этой породы.\nСначала удалите этих животных.",
                ReferenceView.CreateColumn("Название породы", "Name", new DataGridLength(2, DataGridLengthUnitType.Star)),
                ReferenceView.CreateColumn("Вид животного", "AnimalType", new DataGridLength(1, DataGridLengthUnitType.Star)));
            MainContent.Visibility = Visibility.Visible;
        }


        private void Products_Click(object sender, RoutedEventArgs e)
        {
            SetActiveMenu(MenuProductsButton);

            ShowSection(
                "Товары",
                "Список товаров в наличии");


            AddProductButton.Visibility = Visibility.Visible;
            DeleteButton.Visibility = Visibility.Visible;

            MainContent.Content = new ZOO.Views.ProductsView();
            MainContent.Visibility = Visibility.Visible;
        }


        private void Suppliers_Click(object sender, RoutedEventArgs e)
        {
            SetActiveMenu(MenuSuppliersButton);

            ShowSection(
                "Поставщики",
                "Список зарегистрированных поставщиков");



            AddSupplierButton.Visibility = Visibility.Visible;
            DeleteButton.Visibility = Visibility.Visible;

            MainContent.Content = new ReferenceView(
                () => supplierService.GetAllSuppliers(),
                supplierService.DeleteSupplier,
                "Выберите поставщика для удаления.",
                "Нельзя удалить поставщика: в базе есть его товары.\nСначала удалите эти товары.",
                ReferenceView.CreateColumn("Название поставщика", "Name", new DataGridLength(1, DataGridLengthUnitType.Star)),
                ReferenceView.CreateColumn("Телефон", "Phone", new DataGridLength(200)));
            MainContent.Visibility = Visibility.Visible;
        }

        private void Customers_Click(object sender, RoutedEventArgs e)
        {
            SetActiveMenu(MenuCustomersButton);

            ShowSection(
                "Покупатели",
                "Список зарегистрированных покупателей");

            AddCustomerButton.Visibility = Visibility.Visible;
            DeleteButton.Visibility = Visibility.Visible;

            MainContent.Content = new ReferenceView(
                () => customerService.GetAllCustomers(),
                customerService.DeleteCustomer,
                "Выберите покупателя для удаления.",
                "Нельзя удалить покупателя: у него есть оформленные продажи.",
                ReferenceView.CreateColumn("Имя покупателя", "Name", new DataGridLength(1, DataGridLengthUnitType.Star)),
                ReferenceView.CreateColumn("Телефон", "Phone", new DataGridLength(200)));
            MainContent.Visibility = Visibility.Visible;
        }



        private void Sales_Click(object sender, RoutedEventArgs e)
        {
            SetActiveMenu(MenuSalesButton);

            ShowSection(
                "Продажи",
                "Список оформленных продаж");

            AddSaleButton.Visibility = Visibility.Visible;
            DeleteButton.Visibility = Visibility.Visible;

            MainContent.Content = new SalesView();
            MainContent.Visibility = Visibility.Visible;
        }




        private void Analytics_Click(object sender, RoutedEventArgs e)
        {
            SetActiveMenu(MenuAnalyticsButton);

            ShowSection(
                "Аналитика",
                "Запросы и статистика работы зоомагазина");

            MainContent.Content = new AnalyticsView();
            MainContent.Visibility = Visibility.Visible;
        }


        private void About_Click(object sender, RoutedEventArgs e)
        {
            SetActiveMenu(MenuAboutButton);

            ShowSection("О программе",
                "Информационная система зоомагазина и питомника");
        }

        // Подсветка активной кнопки бокового меню
        private void SetActiveMenu(Button active)
        {
            Button[] menuButtons =
            {
                MenuAnimalsButton, MenuBreedsButton, MenuProductsButton,
                MenuSuppliersButton, MenuCustomersButton, MenuSalesButton,
                MenuAnalyticsButton, MenuAboutButton
            };

            foreach (Button button in menuButtons)
                button.Tag = null;

            active.Tag = "Selected";
        }

        private void ShowSection(string title, string description)
        {
            PageTitle.Text = title;
            PageDescription.Text = description;
            MainContent.Content = null;
            MainContent.Visibility = Visibility.Collapsed;


            DeleteButton.Visibility = Visibility.Collapsed;

            AddProductButton.Visibility = Visibility.Collapsed;
            AddSupplierButton.Visibility = Visibility.Collapsed;
            AddAnimalButton.Visibility = Visibility.Collapsed;
            AddBreedButton.Visibility = Visibility.Collapsed;
            AddCustomerButton.Visibility = Visibility.Collapsed;
            AddSaleButton.Visibility = Visibility.Collapsed;
        }
    }
}