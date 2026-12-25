using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.Data.SQLite;
using ZOO.Data;
using ZOO.Models;

namespace ZOO.Services
{
    public class AnimalService
    {
        private readonly DataStorage storage;

        public AnimalService(DataStorage storage)
        {
            this.storage = storage;
        }

        // Добавление нового животного
        public void AddAnimal(Animal animal)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Animals
                    (
                        Name,
                        BirthDate,
                        BreedId,
                        Price,
                        IsAvailableForSale,
                        AnimalType,
                        TrainingLevel,
                        FurType,
                        CanFly
                    )
                    VALUES
                    (
                        @Name,
                        @BirthDate,
                        @BreedId,
                        @Price,
                        @Available,
                        @AnimalType,
                        @TrainingLevel,
                        @FurType,
                        @CanFly
                    )";

                using (var command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Name", animal.Name);

                    command.Parameters.AddWithValue(
                        "@BirthDate",
                        animal.BirthDate.ToString("yyyy-MM-dd"));

                    command.Parameters.AddWithValue(
                        "@BreedId", animal.BreedId);

                    command.Parameters.AddWithValue(
                        "@Price", animal.Price);

                    command.Parameters.AddWithValue(
                        "@Available",
                        animal.IsAvailableForSale ? 1 : 0);

                    command.Parameters.AddWithValue(
                        "@AnimalType", animal.AnimalType);

                    Dog dog = animal as Dog;
                    Cat cat = animal as Cat;
                    Bird bird = animal as Bird;

                    command.Parameters.AddWithValue(
                        "@TrainingLevel",
                        dog != null
                            ? (object)dog.TrainingLevel
                            : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@FurType",
                        cat != null
                            ? (object)cat.FurType
                            : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@CanFly",
                        bird != null
                            ? (object)(bird.CanFly ? 1 : 0)
                            : DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Получение всех животных
        public List<Animal> GetAllAnimals()
        {
            List<Animal> animals = new List<Animal>();

            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = @"
    SELECT Animals.*, Breeds.Name AS BreedName
    FROM Animals
    LEFT JOIN Breeds ON Animals.BreedId = Breeds.Id";

                using (var command =
                    new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string type =
                            reader["AnimalType"].ToString();

                        Animal animal = null;

                        //Можно переделать создание объектов через фабрику или рефлексию, чтобы не использовать if-else

                        // Создаём объект нужного типа
                        if (type == "Собака")
                        {
                            animal = new Dog();
                        }
                        else if (type == "Кошка")
                        {
                            animal = new Cat();
                        }
                        else if (type == "Птица")
                        {
                            animal = new Bird();
                        }

                        if (animal == null)
                            continue;

                        // Заполняем общие свойства
                        animal.Id =
                            Convert.ToInt32(reader["Id"]);

                        animal.Name =
                            reader["Name"].ToString();

                        animal.BirthDate =
                            DateTime.Parse(
                                reader["BirthDate"].ToString());

                        animal.BreedId =
                            Convert.ToInt32(reader["BreedId"]);

                        animal.Breed = new Breed
                        {
                            Id = animal.BreedId,
                            Name = reader["BreedName"].ToString(),
                            AnimalType = animal.AnimalType
                        };

                        animal.Price =
                            Convert.ToDecimal(reader["Price"]);

                        animal.IsAvailableForSale =
                            Convert.ToInt32(
                                reader["IsAvailableForSale"]) == 1;

                        // Заполняем свойства конкретного вида
                        Dog dog = animal as Dog;
                        Cat cat = animal as Cat;
                        Bird bird = animal as Bird;

                        if (dog != null &&
                            reader["TrainingLevel"] != DBNull.Value)
                        {
                            dog.TrainingLevel =
                                reader["TrainingLevel"].ToString();
                        }

                        if (cat != null &&
                            reader["FurType"] != DBNull.Value)
                        {
                            cat.FurType =
                                reader["FurType"].ToString();
                        }

                        if (bird != null &&
                            reader["CanFly"] != DBNull.Value)
                        {
                            bird.CanFly =
                                Convert.ToInt32(reader["CanFly"]) == 1;
                        }

                        animals.Add(animal);
                    }
                }
            }

            return animals;
        }


        public void DeleteAnimal(int animalId)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM Animals WHERE Id = @Id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", animalId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
