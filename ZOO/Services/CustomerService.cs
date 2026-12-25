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
    public class CustomerService
    {
        private readonly DataStorage storage;

        public CustomerService(DataStorage storage)
        {
            this.storage = storage;
        }

        // Добавление покупателя
        public void AddCustomer(Customer customer)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Customers (Name, Phone)
                    VALUES (@Name, @Phone)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", customer.Name);
                    command.Parameters.AddWithValue("@Phone", customer.Phone);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Получение всех покупателей
        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Customers";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Customer customer = new Customer(
                            Convert.ToInt32(reader["Id"]),
                            reader["Name"].ToString(),
                            reader["Phone"].ToString()
                        );

                        customers.Add(customer);
                    }
                }
            }

            return customers;
        }

        // Получение покупателя по ID
        public Customer GetCustomerById(int customerId)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Customers WHERE Id = @Id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", customerId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Customer(
                                Convert.ToInt32(reader["Id"]),
                                reader["Name"].ToString(),
                                reader["Phone"].ToString()
                            );
                        }
                    }
                }
            }

            return null;
        }
        public void DeleteCustomer(int customerId)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM Customers WHERE Id = @Id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", customerId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
