using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO.Data
{
    public class DataStorage
    {
        private readonly string connectionString;

        public DataStorage()
        {
            string databasePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "PetStore.db"
            );

            connectionString =
                "Data Source=" + databasePath + ";Version=3;Foreign Keys=True;";
        }

        // Создание базы данных и необходимых таблиц
        public void InitializeDatabase()
        {
            using (var connection =
                new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        PRAGMA foreign_keys = ON;

                        CREATE TABLE IF NOT EXISTS Breeds (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            AnimalType TEXT NOT NULL
                        );

                        CREATE TABLE IF NOT EXISTS Animals (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            BirthDate TEXT NOT NULL,
                            BreedId INTEGER NOT NULL,
                            Price NUMERIC NOT NULL,
                            IsAvailableForSale INTEGER NOT NULL,
                            AnimalType TEXT NOT NULL,
                            TrainingLevel TEXT,
                            FurType TEXT,
                            CanFly INTEGER,
                            FOREIGN KEY (BreedId) REFERENCES Breeds(Id)
                        );

                        CREATE TABLE IF NOT EXISTS Suppliers (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            Phone TEXT
                        );

                        CREATE TABLE IF NOT EXISTS Products (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            Description TEXT,
                            PurchasePrice NUMERIC NOT NULL,
                            Price NUMERIC NOT NULL,
                            StockQuantity INTEGER NOT NULL,
                            SupplierId INTEGER NOT NULL,
                            FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
                        );

                        CREATE TABLE IF NOT EXISTS Customers (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            Phone TEXT
                        );

                        CREATE TABLE IF NOT EXISTS Sales (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            SaleDate TEXT NOT NULL,
                            CustomerId INTEGER NOT NULL,
                            FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
                        );

                        CREATE TABLE IF NOT EXISTS SaleItems (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            SaleId INTEGER NOT NULL,
                            ProductId INTEGER,
                            AnimalId INTEGER,
                            UnitPrice NUMERIC NOT NULL,
                            Quantity INTEGER NOT NULL,
                            CHECK (Quantity > 0),
                            CHECK (
                                (ProductId IS NOT NULL AND AnimalId IS NULL)
                                OR
                                (ProductId IS NULL AND AnimalId IS NOT NULL)
                            ),
                            FOREIGN KEY (SaleId) REFERENCES Sales(Id),
                            FOREIGN KEY (ProductId) REFERENCES Products(Id),
                            FOREIGN KEY (AnimalId) REFERENCES Animals(Id)
                        );
                    ";

                    command.ExecuteNonQuery();
                }
            }
        }

        public static bool IsForeignKeyViolation(Exception ex)
        {
            while (ex != null)
            {
                SQLiteException sqlEx = ex as SQLiteException;

                if (sqlEx != null &&
                    sqlEx.ResultCode == SQLiteErrorCode.Constraint &&
                    sqlEx.Message.IndexOf(
                        "FOREIGN KEY",
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }

                ex = ex.InnerException;
            }

            return false;
        }

        public SQLiteConnection GetConnection()
        {
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            return connection;
        }
    }
}
