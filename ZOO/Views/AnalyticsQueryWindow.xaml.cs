
using System;
using System.Windows;
using System.Windows.Controls;
using ZOO.Data;
using ZOO.Services;

namespace ZOO.Views
{
    public partial class AnalyticsQueryWindow : Window
    {
        private BreedService breedService;
        public int SelectedQueryIndex { get; private set; }
        public int SelectedBreedId { get; private set; }

        public int SelectedAge { get; private set; }

        public int SelectedCount { get; private set; }

        public DateTime SelectedStartDate { get; private set; }
        public DateTime SelectedEndDate { get; private set; }


        public DateTime SelectedProfitStartDate { get; private set; }
        public DateTime SelectedProfitEndDate { get; private set; }

        public AnalyticsQueryWindow(DataStorage storage)
        {
            InitializeComponent();

            breedService = new BreedService(storage);

            BreedComboBox.ItemsSource =
                breedService.GetAllBreeds();

            if (BreedComboBox.Items.Count > 0)
                BreedComboBox.SelectedIndex = 0;

            QueryComboBox.SelectedIndex = 0;
        }

        private void QueryComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            BreedPanel.Visibility = Visibility.Collapsed;
            AgePanel.Visibility = Visibility.Collapsed;
            AvailablePanel.Visibility = Visibility.Collapsed;
            ExpensivePanel.Visibility = Visibility.Collapsed;
            OutOfStockPanel.Visibility = Visibility.Collapsed;
            SalesPanel.Visibility = Visibility.Collapsed;
            ProfitPanel.Visibility = Visibility.Collapsed;

            switch (QueryComboBox.SelectedIndex)
            {
                case 0:
                    BreedPanel.Visibility = Visibility.Visible;
                    break;

                case 1:
                    AgePanel.Visibility = Visibility.Visible;
                    break;

                case 2:
                    AvailablePanel.Visibility = Visibility.Visible;
                    break;

                case 3:
                    ExpensivePanel.Visibility = Visibility.Visible;
                    break;

                case 4:
                    OutOfStockPanel.Visibility = Visibility.Visible;
                    break;

                case 5:
                    SalesPanel.Visibility = Visibility.Visible;
                    break;

                case 6:
                    ProfitPanel.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void Run_Click(object sender, RoutedEventArgs e)
        {
            // Запрос 1: животные заданной породы
            if (QueryComboBox.SelectedIndex == 0)
            {
                if (BreedComboBox.SelectedValue == null)
                {
                    MessageBox.Show("Выберите породу.");
                    return;
                }

                SelectedBreedId = (int)BreedComboBox.SelectedValue;
            }

            // Запрос 2: животные определённого возраста
            if (QueryComboBox.SelectedIndex == 1)
            {
                int age;

                if (!int.TryParse(AgeTextBox.Text, out age) ||
                    age < 0 || age > DateTime.Today.Year - 1)
                {
                    MessageBox.Show(
                        "Введите возраст от 0 до " +
                        (DateTime.Today.Year - 1) + " лет.");
                    return;
                }

                SelectedAge = age;
            }
            // Запрос 4: самые дорогие животные
            if (QueryComboBox.SelectedIndex == 3)
            {
                int count;

                if (!int.TryParse(CountTextBox.Text, out count) || count <= 0)
                {
                    MessageBox.Show("Введите корректное количество.");
                    return;
                }

                SelectedCount = count;
            }

            // Запрос 6: продажи за период
            if (QueryComboBox.SelectedIndex == 5)
            {
                if (StartDatePicker.SelectedDate == null ||
                    EndDatePicker.SelectedDate == null)
                {
                    MessageBox.Show("Выберите начальную и конечную даты.");
                    return;
                }

                if (StartDatePicker.SelectedDate > EndDatePicker.SelectedDate)
                {
                    MessageBox.Show("Начальная дата не может быть позже конечной.");
                    return;
                }

                SelectedStartDate = StartDatePicker.SelectedDate.Value;
                SelectedEndDate = EndDatePicker.SelectedDate.Value;
            }

            // Запрос 7: прибыль магазина
            if (QueryComboBox.SelectedIndex == 6)
            {
                if (ProfitStartDatePicker.SelectedDate == null ||
                    ProfitEndDatePicker.SelectedDate == null)
                {
                    MessageBox.Show("Выберите начальную и конечную даты.");
                    return;
                }

                if (ProfitStartDatePicker.SelectedDate >
                    ProfitEndDatePicker.SelectedDate)
                {
                    MessageBox.Show("Начальная дата не может быть позже конечной.");
                    return;
                }

                SelectedProfitStartDate =
                    ProfitStartDatePicker.SelectedDate.Value;

                SelectedProfitEndDate =
                    ProfitEndDatePicker.SelectedDate.Value;
            }
            SelectedQueryIndex = QueryComboBox.SelectedIndex;


            DialogResult = true;
        }
    }
}
