
using System;
using System.Windows;
using System.Windows.Controls;
using ZOO.Models;
using ZOO.Services;

namespace ZOO
{
    public partial class AddBreedWindow : Window
    {
        private BreedService breedService;

        public AddBreedWindow(BreedService breedService)
        {
            InitializeComponent();

            this.breedService = breedService;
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

        // Сохранение новой породы
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = BreedNameTextBox.Text.Trim();
            string animalType = GetSelectedAnimalType();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название породы.");
                return;
            }

            if (string.IsNullOrWhiteSpace(animalType))
            {
                MessageBox.Show("Выберите вид животного.");
                return;
            }

            Breed breed = new Breed(name, animalType);

            try
            {
                breedService.AddBreed(breed);

                MessageBox.Show(
                    "Порода успешно добавлена!",
                    "Сохранение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось добавить породу:\n" + ex.Message,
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
