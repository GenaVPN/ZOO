using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ZOO.Data;
using ZOO.Models.Product;
using ZOO.Services;

namespace ZOO.Views
{
    public partial class SalesView : UserControl, View
    {
        private SaleService saleService;
        private ProductService productService;
        private AnimalService animalService;

        public SalesView()
        {
            InitializeComponent();

            DataStorage storage =
                ((App)Application.Current).Storage;

            saleService = new SaleService(storage);
            productService = new ProductService(storage);
            animalService = new AnimalService(storage);

            LoadSales();
        }

        public void LoadSales()
        {
            // Сначала самые новые продажи
            SalesGrid.ItemsSource =
                saleService.GetAllSales()
                .OrderByDescending(s => s.SaleDate)
                .ToList();
        }

        // Удаление выбранной продажи (кнопка «Удалить» в главном окне)
        public void DeleteSelected()
        {
            Sale sale = SalesGrid.SelectedItem as Sale;

            if (sale == null)
            {
                MessageBox.Show("Выберите продажу для удаления.");
                return;
            }

            MessageBoxResult answer = MessageBox.Show(
                "Удалить продажу № " + sale.Id + " от " +
                sale.SaleDate.ToString("dd.MM.yyyy HH:mm") + "?\n\n" +
                "Товары из этой продажи вернутся на склад, " +
                "а проданные животные снова станут доступны для продажи.",
                "Удаление продажи",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                saleService.DeleteSale(sale.Id);
                LoadSales();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить продажу:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Кнопка «Подробнее» в строке
        private void Details_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            ShowDetails(button.DataContext as Sale);
        }

        // Двойной щелчок по строке
        private void SalesGrid_MouseDoubleClick(
            object sender, MouseButtonEventArgs e)
        {
            DependencyObject source = e.OriginalSource as DependencyObject;

            while (source != null && !(source is DataGridRow))
                source = VisualTreeHelper.GetParent(source);

            DataGridRow row = source as DataGridRow;

            if (row != null)
                ShowDetails(row.Item as Sale);
        }

        private void ShowDetails(Sale sale)
        {
            if (sale == null)
                return;

            SaleDetailsWindow window = new SaleDetailsWindow(
                sale, productService, animalService);

            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
        }
    }
}
