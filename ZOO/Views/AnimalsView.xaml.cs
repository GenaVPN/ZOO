
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ZOO.Data;
using ZOO.Models;
using ZOO.Services;

namespace ZOO.Views
{
    public partial class AnimalsView : UserControl, View
    {
        private AnimalService animalService;
        private BreedService breedService;

        public AnimalsView()
        {
            InitializeComponent();

            DataStorage storage =
                ((App)Application.Current).Storage;

            animalService = new AnimalService(storage);
            breedService = new BreedService(storage);

            LoadAnimals();
        }

        public void LoadAnimals()
        {
            List<Animal> animals =
                animalService.GetAllAnimals();

            List<Breed> breeds =
                breedService.GetAllBreeds();

            Dictionary<int, string> breedNames =
                new Dictionary<int, string>();

            foreach (Breed breed in breeds)
            {
                breedNames[breed.Id] = breed.Name;
            }

            List<object> rows = new List<object>();

            foreach (Animal animal in animals)
            {
                string breedName;

                if (!breedNames.TryGetValue(
                    animal.BreedId, out breedName))
                {
                    breedName = "Не указана";
                }

                // Индивидуальные данные: для неподходящего вида показываем «—»
                string trainingLevel = "—";
                string furType = "—";
                string canFly = "—";

                Dog dog = animal as Dog;
                Cat cat = animal as Cat;
                Bird bird = animal as Bird;

                if (dog != null)
                {
                    trainingLevel = string.IsNullOrWhiteSpace(dog.TrainingLevel)
                        ? "не указан"
                        : dog.TrainingLevel;
                }
                else if (cat != null)
                {
                    furType = string.IsNullOrWhiteSpace(cat.FurType)
                        ? "не указан"
                        : cat.FurType;
                }
                else if (bird != null)
                {
                    canFly = bird.CanFly ? "Да" : "Нет";
                }

                rows.Add(new
                {
                    Id = animal.Id,
                    Name = animal.Name,
                    AnimalType = animal.AnimalType,
                    BreedName = breedName,
                    BirthDate = animal.BirthDate,
                    Price = animal.Price,
                    TrainingLevel = trainingLevel,
                    FurType = furType,
                    CanFly = canFly,
                    Availability = animal.IsAvailableForSale
                        ? "Да"
                        : "Нет"
                });
            }

            AnimalGrid.ItemsSource = rows;
        }

        public void DeleteSelected()
        {
            if (AnimalGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите животное для удаления.");
                return;
            }

            int animalId = (int)AnimalGrid.SelectedValue;

            try
            {
                animalService.DeleteAnimal(animalId);
                LoadAnimals();
            }
            catch (Exception ex)
            {
                if (DataStorage.IsForeignKeyViolation(ex))
                {
                    MessageBox.Show(
                        "Нельзя удалить животное: оно уже есть в оформленной продаже.",
                        "Удаление невозможно",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Не удалось удалить животное: " + ex.Message);
                }
            }
        }
    }
}
