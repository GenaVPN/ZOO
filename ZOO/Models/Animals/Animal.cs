using System;
using ZOO.Interfaces;

namespace ZOO.Models
{
    // Базовый класс всех животных питомника.
    // Данные хранятся в закрытых полях, изменить их можно только через
    // свойства, которые проверяют значения (инкапсуляция).
    public abstract class Animal : ISellable
    {
        private string name = "";
        private decimal price;

        public int Id { get; set; }

        // Имя животного (null превращается в пустую строку, пробелы по краям убираются)
        public string Name
        {
            get { return name; }
            set { name = value == null ? "" : value.Trim(); }
        }

        public DateTime BirthDate { get; set; }

        // Идентификатор породы
        public int BreedId { get; set; }

        // Связь с объектом породы
        public Breed Breed { get; set; }

        // Цена животного (не может быть отрицательной)
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(
                        "value", "Цена не может быть отрицательной.");

                price = value;
            }
        }

        // Доступно ли животное для продажи
        public bool IsAvailableForSale { get; set; } = true;

        // Каждый наследник должен указать свой вид животного
        public abstract string AnimalType { get; }

        public Animal(
            string name,
            DateTime birthDate,
            int breedId,
            decimal price)
        {
            Name = name;
            BirthDate = birthDate;
            BreedId = breedId;
            Price = price;
            IsAvailableForSale = true;
        }

        // Общее описание животного. Наследники дополняют его
        // своими особенностями (полиморфизм).
        public virtual string GetDescription()
        {
            string breedName =
                Breed != null && !string.IsNullOrWhiteSpace(Breed.Name)
                    ? Breed.Name
                    : "порода не указана";

            return AnimalType + ", " + breedName +
                   ", род. " + BirthDate.ToString("dd.MM.yyyy");
        }
    }
}
