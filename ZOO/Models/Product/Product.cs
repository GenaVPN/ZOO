using System;
using ZOO.Interfaces;

namespace ZOO.Models.Product
{
    // Товар зоомагазина. Поля закрыты, значения проверяются в свойствах.
    public class Product : ISellable
    {
        private string name = "";
        private decimal purchasePrice;
        private decimal price;
        private int stockQuantity;

        public int Id { get; set; }

        public string Name
        {
            get { return name; }
            set { name = value == null ? "" : value.Trim(); }
        }

        public string Description { get; set; }

        // Закупочная цена (не может быть отрицательной)
        public decimal PurchasePrice
        {
            get { return purchasePrice; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(
                        "value", "Закупочная цена не может быть отрицательной.");

                purchasePrice = value;
            }
        }

        // Цена продажи (не может быть отрицательной)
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

        // Остаток на складе (не может быть отрицательным)
        public int StockQuantity
        {
            get { return stockQuantity; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(
                        "value", "Остаток на складе не может быть отрицательным.");

                stockQuantity = value;
            }
        }

        public int SupplierId { get; set; }

        public Supplier Supplier { get; set; }

        public Product(
            int id,
            string name,
            string description,
            decimal purchasePrice,
            decimal price,
            int stockQuantity,
            int supplierId)
        {
            Id = id;
            Name = name;
            Description = description;
            PurchasePrice = purchasePrice;
            Price = price;
            StockQuantity = stockQuantity;
            SupplierId = supplierId;
        }

        public Product(
            string name,
            string description,
            decimal purchasePrice,
            decimal price,
            int stockQuantity,
            int supplierId)
        {
            Name = name;
            Description = description;
            PurchasePrice = purchasePrice;
            Price = price;
            StockQuantity = stockQuantity;
            SupplierId = supplierId;
        }

        // Описание товара (реализация ISellable)
        public string GetDescription()
        {
            return string.IsNullOrWhiteSpace(Description)
                ? "без описания"
                : Description;
        }
    }
}
