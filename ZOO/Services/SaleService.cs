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
    public class SaleService
    {
        private readonly DataStorage storage;

        public SaleService(DataStorage storage)
        {
            this.storage = storage;
        }

        // Оформление продажи
        public void AddSale(Sale sale)
        {
            if (sale.Items == null || sale.Items.Count == 0)
                throw new Exception("В продаже нет товаров или животных.");

            using (var connection = storage.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Сохраняем основную информацию о продаже
                        string saleQuery = @"
                            INSERT INTO Sales (SaleDate, CustomerId)
                            VALUES (@SaleDate, @CustomerId);
                            SELECT last_insert_rowid();";

                        int saleId;

                        using (var command = new SQLiteCommand(
                            saleQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@SaleDate",
                                sale.SaleDate.ToString("yyyy-MM-dd HH:mm:ss"));

                            command.Parameters.AddWithValue(
                                "@CustomerId", sale.CustomerId);

                            saleId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        // Сохраняем позиции продажи
                        foreach (SaleItem item in sale.Items)
                        {
                            if (item.Quantity <= 0)
                                throw new Exception("Количество должно быть больше нуля.");
                            if (item.ProductId.HasValue == item.AnimalId.HasValue)
                            {
                                throw new Exception(
                                    "В позиции продажи должен быть указан либо товар, либо животное.");
                            }


                            //ХРЕНЬ КАКАЯ то
                            if (item.AnimalId.HasValue && item.Quantity != 1)
                            {
                                throw new Exception(
                                    "Количество одного животного в продаже должно быть равно 1.");
                            }


                            string itemQuery = @"
                                INSERT INTO SaleItems
                                (SaleId, ProductId, AnimalId, UnitPrice, Quantity)
                                VALUES
                                (@SaleId, @ProductId, @AnimalId, @UnitPrice, @Quantity)";

                            using (var command = new SQLiteCommand(
                                itemQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@SaleId", saleId);

                                command.Parameters.AddWithValue(
                                    "@ProductId",
                                    item.ProductId.HasValue
                                        ? (object)item.ProductId.Value
                                        : DBNull.Value);

                                command.Parameters.AddWithValue(
                                    "@AnimalId",
                                    item.AnimalId.HasValue
                                        ? (object)item.AnimalId.Value
                                        : DBNull.Value);

                                command.Parameters.AddWithValue(
                                    "@UnitPrice", item.UnitPrice);

                                command.Parameters.AddWithValue(
                                    "@Quantity", item.Quantity);

                                command.ExecuteNonQuery();
                            }

                            // Если продаётся товар, уменьшаем остаток
                            if (item.ProductId.HasValue)
                            {
                                string stockQuery = @"
                                    UPDATE Products
                                    SET StockQuantity = StockQuantity - @Quantity
                                    WHERE Id = @Id
                                    AND StockQuantity >= @Quantity";

                                using (var command = new SQLiteCommand(
                                    stockQuery, connection, transaction))
                                {
                                    command.Parameters.AddWithValue(
                                        "@Quantity", item.Quantity);

                                    command.Parameters.AddWithValue(
                                        "@Id", item.ProductId.Value);

                                    int affectedRows = command.ExecuteNonQuery();

                                    if (affectedRows == 0)
                                        throw new Exception(
                                            "Товар отсутствует или недостаточно товара на складе.");
                                }
                            }

                            // Если продаётся животное, меняем его доступность
                            if (item.AnimalId.HasValue)
                            {
                                string animalQuery = @"
                                    UPDATE Animals
                                    SET IsAvailableForSale = 0
                                    WHERE Id = @Id
                                    AND IsAvailableForSale = 1";

                                using (var command = new SQLiteCommand(
                                    animalQuery, connection, transaction))
                                {
                                    command.Parameters.AddWithValue(
                                        "@Id", item.AnimalId.Value);

                                    int affectedRows = command.ExecuteNonQuery();

                                    if (affectedRows == 0)
                                        throw new Exception(
                                            "Животное отсутствует или уже продано.");
                                }
                            }
                        }

                        transaction.Commit();
                        sale.Id = saleId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Удаление (отмена) продажи.
        // Товары возвращаются на склад, проданные животные снова
        // становятся доступными для продажи. Всё выполняется в одной
        // транзакции: либо делается целиком, либо не меняется ничего.
        public void DeleteSale(int saleId)
        {
            using (var connection = storage.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Читаем позиции удаляемой продажи
                        List<SaleItem> items = new List<SaleItem>();

                        using (var command = new SQLiteCommand(
                            @"SELECT Id, SaleId, ProductId, AnimalId,
                                     UnitPrice, Quantity
                              FROM SaleItems
                              WHERE SaleId = @SaleId",
                            connection, transaction))
                        {
                            command.Parameters.AddWithValue("@SaleId", saleId);

                            using (var reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    items.Add(new SaleItem(
                                        Convert.ToInt32(reader["Id"]),
                                        Convert.ToInt32(reader["SaleId"]),
                                        reader["ProductId"] == DBNull.Value
                                            ? (int?)null
                                            : Convert.ToInt32(reader["ProductId"]),
                                        reader["AnimalId"] == DBNull.Value
                                            ? (int?)null
                                            : Convert.ToInt32(reader["AnimalId"]),
                                        Convert.ToDecimal(reader["UnitPrice"]),
                                        Convert.ToInt32(reader["Quantity"])));
                                }
                            }
                        }

                        foreach (SaleItem item in items)
                        {
                            // Возвращаем товар на склад
                            if (item.ProductId.HasValue)
                            {
                                using (var command = new SQLiteCommand(
                                    @"UPDATE Products
                                      SET StockQuantity = StockQuantity + @Quantity
                                      WHERE Id = @Id",
                                    connection, transaction))
                                {
                                    command.Parameters.AddWithValue(
                                        "@Quantity", item.Quantity);
                                    command.Parameters.AddWithValue(
                                        "@Id", item.ProductId.Value);
                                    command.ExecuteNonQuery();
                                }
                            }

                            // Животное снова доступно для продажи
                            if (item.AnimalId.HasValue)
                            {
                                using (var command = new SQLiteCommand(
                                    @"UPDATE Animals
                                      SET IsAvailableForSale = 1
                                      WHERE Id = @Id",
                                    connection, transaction))
                                {
                                    command.Parameters.AddWithValue(
                                        "@Id", item.AnimalId.Value);
                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        // Удаляем позиции, затем саму продажу
                        using (var command = new SQLiteCommand(
                            "DELETE FROM SaleItems WHERE SaleId = @SaleId",
                            connection, transaction))
                        {
                            command.Parameters.AddWithValue("@SaleId", saleId);
                            command.ExecuteNonQuery();
                        }

                        using (var command = new SQLiteCommand(
                            "DELETE FROM Sales WHERE Id = @SaleId",
                            connection, transaction))
                        {
                            command.Parameters.AddWithValue("@SaleId", saleId);
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Получение всех продаж

        public List<Sale> GetAllSales()
        {
            List<Sale> sales = new List<Sale>();

            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT 
                Sales.Id,
                Sales.SaleDate,
                Sales.CustomerId,
                Customers.Name,
                Customers.Phone
            FROM Sales
            INNER JOIN Customers
                ON Sales.CustomerId = Customers.Id";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Sale sale = new Sale(
                            Convert.ToInt32(reader["Id"]),
                            DateTime.Parse(reader["SaleDate"].ToString()),
                            Convert.ToInt32(reader["CustomerId"])
                        );

                        sale.Customer = new Customer(
                            sale.CustomerId,
                            reader["Name"].ToString(),
                            reader["Phone"].ToString()
                        );

                        sales.Add(sale);
                    }
                }

                // Загружаем позиции каждой продажи
                foreach (Sale sale in sales)
                {
                    string itemQuery = @"
                SELECT *
                FROM SaleItems
                WHERE SaleId = @SaleId";

                    using (var command = new SQLiteCommand(itemQuery, connection))
                    {
                        command.Parameters.AddWithValue("@SaleId", sale.Id);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                SaleItem item = new SaleItem(
                                    Convert.ToInt32(reader["Id"]),
                                    Convert.ToInt32(reader["SaleId"]),
                                    reader["ProductId"] == DBNull.Value
                                        ? (int?)null
                                        : Convert.ToInt32(reader["ProductId"]),
                                    reader["AnimalId"] == DBNull.Value
                                        ? (int?)null
                                        : Convert.ToInt32(reader["AnimalId"]),
                                    Convert.ToDecimal(reader["UnitPrice"]),
                                    Convert.ToInt32(reader["Quantity"])
                                );

                                sale.Items.Add(item);
                            }
                        }
                    }
                }
            }

            return sales;
        }

    }
}
