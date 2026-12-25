
using System;
using System.Windows;
using System.Windows.Controls;
using ZOO.Data;
using ZOO.Models.Product;
using ZOO.Services;

namespace ZOO.Views
{
    public partial class ProductsView : UserControl, View
    {
        private ProductService productService;

        public ProductsView()
        {
            InitializeComponent();

            DataStorage storage =
                ((App)Application.Current).Storage;

            productService = new ProductService(storage);

            LoadProducts();
        }

        public void LoadProducts()
        {
            ProductGrid.ItemsSource =
                productService.GetAllProducts();
        }
        // Кнопка «Изменить кол-во» в строке таблицы
        private void EditStock_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            EditStock(button.DataContext as Product);
        }

        // Двойной щелчок по строке тоже открывает изменение количества
        private void ProductGrid_MouseDoubleClick(
            object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            DependencyObject source = e.OriginalSource as DependencyObject;

            while (source != null && !(source is DataGridRow))
                source = System.Windows.Media.VisualTreeHelper.GetParent(source);

            DataGridRow row = source as DataGridRow;

            if (row != null)
                EditStock(row.Item as Product);
        }

        private void EditStock(Product product)
        {
            if (product == null)
                return;

            EditStockWindow window =
                new EditStockWindow(productService, product);

            window.Owner = Window.GetWindow(this);

            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        public void DeleteSelected()
        {
            if (ProductGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар для удаления.");
                return;
            }

            int productId = (int)ProductGrid.SelectedValue;

            try
            {
                productService.DeleteProduct(productId);
                LoadProducts();
            }
            catch (Exception ex)
            {
                if (DataStorage.IsForeignKeyViolation(ex))
                {
                    MessageBox.Show(
                        "Нельзя удалить товар: он указан в оформленных продажах.",
                        "Удаление невозможно",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Не удалось удалить товар. Возможно, он связан с продажами.\n\n" +
                    ex.Message);
                }
            }
        }
    }
}
