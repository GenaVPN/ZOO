using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZOO.Data;
using ZOO.Models.Product;

namespace ZOO.Services
{
    public class SupplierService
    {
        private readonly DataStorage storage;

        public SupplierService(DataStorage storage)
        {
            this.storage = storage;
        }

        // Добавление поставщика
        public void AddSupplier(Supplier supplier)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Suppliers (Name, Phone)
                    VALUES (@Name, @Phone)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", supplier.Name);
                    command.Parameters.AddWithValue("@Phone", supplier.Phone);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Получение всех поставщиков
        public List<Supplier> GetAllSuppliers()
        {
            List<Supplier> suppliers = new List<Supplier>();

            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Suppliers";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Supplier supplier = new Supplier(
                                        Convert.ToInt32(reader["Id"]),
                                        reader["Name"].ToString(),
                                        reader["Phone"].ToString()
                                    );

                        suppliers.Add(supplier);
                    }
                }
            }

            return suppliers;
        }

        // Получение ID поставщика по имени
        public int GetSupplierId(string name)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "SELECT Id FROM Suppliers WHERE Name = @Name";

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

        public void DeleteSupplier(int supplierId)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM Suppliers WHERE Id = @Id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", supplierId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
