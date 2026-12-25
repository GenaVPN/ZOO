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
    public class ProductService
    {
        private readonly DataStorage storage;

        public ProductService(DataStorage storage)
        {
            this.storage = storage;
        }

        // Добавление товара
        public void AddProduct(Product product)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Products
                    (Name, Description, PurchasePrice, Price,
                     StockQuantity, SupplierId)
                    VALUES
                    (@Name, @Description, @PurchasePrice, @Price,
                     @StockQuantity, @SupplierId)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Description", product.Description);
                    command.Parameters.AddWithValue("@PurchasePrice", product.PurchasePrice);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
                    command.Parameters.AddWithValue("@SupplierId", product.SupplierId);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Получение всех товаров
        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT p.*, s.Name AS SupplierName, s.Phone AS SupplierPhone
                    FROM Products p
                    LEFT JOIN Suppliers s ON s.Id = p.SupplierId";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Product product = new Product(
                            Convert.ToInt32(reader["Id"]),
                            reader["Name"].ToString(),
                            reader["Description"].ToString(),
                            Convert.ToDecimal(reader["PurchasePrice"]),
                            Convert.ToDecimal(reader["Price"]),
                            Convert.ToInt32(reader["StockQuantity"]),
                            Convert.ToInt32(reader["SupplierId"])
                            );

                        if (reader["SupplierName"] != DBNull.Value)
                        {
                            product.Supplier = new Supplier(
                                product.SupplierId,
                                reader["SupplierName"].ToString(),
                                reader["SupplierPhone"] == DBNull.Value
                                    ? ""
                                    : reader["SupplierPhone"].ToString());
                        }

                        products.Add(product);
                    }
                }
            }

            return products;
        }

        // Удаление товара
        public void DeleteProduct(int productId)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM Products WHERE Id = @Id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", productId);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Изменение складского остатка
        public void UpdateStock(int productId, int newQuantity)
        {
            if (newQuantity < 0)
                throw new ArgumentException("Количество товара не может быть отрицательным.");

            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE Products
                    SET StockQuantity = @Quantity
                    WHERE Id = @Id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Quantity", newQuantity);
                    command.Parameters.AddWithValue("@Id", productId);

                    command.ExecuteNonQuery();
                }
            }
        }


    }
}
