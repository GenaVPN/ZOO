using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZOO.Data;
using ZOO.Models;

namespace ZOO.Services
{
    public class BreedService
    {
        private readonly DataStorage storage;

        public BreedService(DataStorage storage)
        {
            this.storage = storage;
        }

        // Добавление новой породы
        public void AddBreed(Breed breed)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Breeds
                    (Name, AnimalType)
                    VALUES
                    (@Name, @AnimalType)";

                using (var command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Name", breed.Name);

                    command.Parameters.AddWithValue(
                        "@AnimalType", breed.AnimalType);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Получение всех пород
        public List<Breed> GetAllBreeds()
        {
            List<Breed> breeds = new List<Breed>();

            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Breeds";

                using (var command =
                    new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Создаём объект с пустым конструктором
                        Breed breed = new Breed("", "");

                        // Заполняем его данными из базы
                        breed.Id =
                            Convert.ToInt32(reader["Id"]);

                        breed.Name =
                            reader["Name"].ToString();

                        breed.AnimalType =
                            reader["AnimalType"].ToString();

                        breeds.Add(breed);
                    }
                }
            }

            return breeds;
        }

        // Получение ID породы по названию
        public int GetBreedId(string name)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "SELECT Id FROM Breeds WHERE Name = @Name";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);

                    object result = command.ExecuteScalar();

                    if (result == null)
                        return -1;

                    return Convert.ToInt32(result);
                }
            }
        }

        public void DeleteBreed(int breedId)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM Breeds WHERE Id = @Id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", breedId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
