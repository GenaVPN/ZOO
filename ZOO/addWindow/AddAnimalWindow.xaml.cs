
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ZOO.Models;
using ZOO.Services;

namespace ZOO
{
    public partial class AddAnimalWindow : Window
    {
        private AnimalService animalService;
        private BreedService breedService;

        private List<Breed> allBreeds;

        public AddAnimalWindow(
            AnimalService animalService,
            BreedService breedService)
        {
            InitializeComponent();

            this.animalService = animalService;
            this.breedService = breedService;

            allBreeds = breedService.GetAllBreeds();

            BirthDatePicker.SelectedDate = DateTime.Today;

            LoadBreeds();
        }

        // Получение выбранного вида животного
        private string GetSelectedAnimalType()
        {
            ComboBoxItem selectedItem =
                AnimalTypeComboBox.SelectedItem as ComboBoxItem;

            if (selectedItem == null)
                return "";

            return selectedItem.Content.ToString();
        }

        // Загрузка пород выбранного вида
        private void LoadBreeds()
        {
            string animalType = GetSelectedAnimalType();

            List<Breed> filteredBreeds = allBreeds
                .Where(b => b.AnimalType == animalType)
                .ToList();

            BreedComboBox.ItemsSource = filteredBreeds;

            if (filteredBreeds.Count > 0)
                BreedComboBox.SelectedIndex = 0;
        }

        // Изменение вида животного
        private void AnimalTypeComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (animalService == null)
                return;

            string animalType = GetSelectedAnimalType();

            if (animalType == "Собака")
            {
                DetailsLabel.Text = "Уровень дрессировки:";
                DetailsLabel.Visibility = Visibility.Visible;
                DetailsTextBox.Visibility = Visibility.Visible;
                CanFlyCheckBox.Visibility = Visibility.Collapsed;
            }
            else if (animalType == "Кошка")
            {
                DetailsLabel.Text = "Тип шерсти:";
                DetailsLabel.Visibility = Visibility.Visible;
                DetailsTextBox.Visibility = Visibility.Visible;
                CanFlyCheckBox.Visibility = Visibility.Collapsed;
            }
            else if (animalType == "Птица")
            {
                DetailsLabel.Visibility = Visibility.Collapsed;
                DetailsTextBox.Visibility = Visibility.Collapsed;
                CanFlyCheckBox.Visibility = Visibility.Visible;
            }

            LoadBreeds();
        }

        // Сохранение животного
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string animalType = GetSelectedAnimalType();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите имя животного.");
                return;
            }

            if (BreedComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите породу животного.");
                return;
            }

            if (BirthDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату рождения.");
                return;
            }

            DateTime birthDate = BirthDatePicker.SelectedDate.Value;

            if (birthDate.Date > DateTime.Today)
            {
                MessageBox.Show("Дата рождения не может быть в будущем.");
                return;
            }

            decimal price;

            bool priceIsValid = decimal.TryParse(
                PriceTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out price);

            if (!priceIsValid)
            {
                priceIsValid = decimal.TryParse(
                    PriceTextBox.Text,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out price);
            }

            if (!priceIsValid || price < 0)
            {
                MessageBox.Show("Введите корректную цену.");
                return;
            }

            int breedId = (int)BreedComboBox.SelectedValue;

            string details = DetailsTextBox.Text.Trim();

            if (animalType != "Птица" &&
                string.IsNullOrWhiteSpace(details))
            {
                MessageBox.Show("Заполните особенности животного.");
                return;
            }

            Animal animal;

            if (animalType == "Собака")
            {
                animal = new Dog(
                    name,
                    birthDate,
                    breedId,
                    price,
                    details);
            }
            else if (animalType == "Кошка")
            {
                animal = new Cat(
                    name,
                    birthDate,
                    breedId,
                    price,
                    details);
            }
            else
            {
                animal = new Bird(
                    name,
                    birthDate,
                    breedId,
                    price,
                    CanFlyCheckBox.IsChecked == true);
            }

            animal.IsAvailableForSale =
                AvailableCheckBox.IsChecked == true;

            try
            {
                animalService.AddAnimal(animal);

                MessageBox.Show(
                    "Животное успешно добавлено!",
                    "Сохранение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось добавить животное:\n" + ex.Message,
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
