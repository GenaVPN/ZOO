
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using ZOO.Data;
using ZOO.Models;
using ZOO.Models.Product;

namespace ZOO.Services
{
    public class AnalyticsService
    {
        private readonly DataStorage storage;
        private readonly AnimalService animalService;
        private readonly ProductService productService;

        public AnalyticsService(DataStorage storage)
        {
            this.storage = storage;
            animalService = new AnimalService(storage);
            productService = new ProductService(storage);
        }

        // 1. Животные заданной породы
        public List<Animal> GetAnimalsByBreed(int breedId)
        {
            return animalService.GetAllAnimals()
                .Where(a => a.BreedId == breedId)
                .ToList();
        }

        // 2. Животные определённого возраста (в полных годах)
        public List<Animal> GetAnimalsByAge(int age)
        {
            if (age < 0)
                throw new ArgumentException("Возраст не может быть отрицательным.");

            DateTime today = DateTime.Today;

            return animalService.GetAllAnimals()
                .Where(a => a.BirthDate.Date <= today)
                .Where(a =>
                {
                    int years = today.Year - a.BirthDate.Year;

                    if (a.BirthDate.Month > today.Month ||
                        (a.BirthDate.Month == today.Month &&
                         a.BirthDate.Day > today.Day))
                    {
                        years--;
                    }

                    return years == age;
                })
                .ToList();
        }

        // 3. Животные, доступные для продажи
        public List<Animal> GetAvailableAnimals()
        {
            return animalService.GetAllAnimals()
                .Where(a => a.IsAvailableForSale)
                .ToList();
        }

        // 4. Самые дорогие животные
        public List<Animal> GetMostExpensiveAnimals(int count)
        {
            if (count <= 0)
                throw new ArgumentException("Количество должно быть больше нуля.");

            return animalService.GetAllAnimals()
                .OrderByDescending(a => a.Price)
                .Take(count)
                .ToList();
        }

        // 5. Товары, отсутствующие на складе
        public List<Product> GetOutOfStockProducts()
        {
            return productService.GetAllProducts()
                .Where(p => p.StockQuantity == 0)
                .ToList();
        }

        // 6. Продажи за указанный период
        public List<Sale> GetSalesByPeriod(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
                throw new ArgumentException("Начальная дата больше конечной.");

            SaleService saleService = new SaleService(storage);

            return saleService.GetAllSales()
                .Where(s => s.SaleDate >= startDate.Date &&
                            s.SaleDate < endDate.Date.AddDays(1))
                .ToList();
        }

        public decimal GetProfit(
            DateTime startDate,
            DateTime endDate)
        {
            if (startDate > endDate)
                throw new ArgumentException("Начальная дата больше конечной.");

            using (var connection = storage.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COALESCE(
                        SUM(
                            CASE
                                WHEN SI.AnimalId IS NOT NULL
                                    THEN SI.UnitPrice * SI.Quantity
                                ELSE (SI.UnitPrice - P.PurchasePrice)
                                    * SI.Quantity
                            END
                        ), 0)
                    FROM SaleItems SI
                    LEFT JOIN Products P
                        ON SI.ProductId = P.Id
                    INNER JOIN Sales S
                        ON SI.SaleId = S.Id
                    WHERE S.SaleDate >= @StartDate
                    AND S.SaleDate < @EndDate";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@StartDate",
                        startDate.Date.ToString("yyyy-MM-dd HH:mm:ss"));

                    command.Parameters.AddWithValue(
                        "@EndDate",
                        endDate.Date.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss"));

                    return Convert.ToDecimal(command.ExecuteScalar());
                }
            }
        }
    }
}
