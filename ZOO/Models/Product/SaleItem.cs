using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO.Models.Product
{
    public class SaleItem
    {
        public int Id { get; set; }

        public int SaleId { get; set; }

        public int? ProductId { get; set; }

        public int? AnimalId { get; set; }

        public Product Product { get; set; }

        public Animal Animal { get; set; }

        private decimal unitPrice;
        private int quantity;

        // Цена за единицу на момент продажи (не может быть отрицательной)
        public decimal UnitPrice
        {
            get { return unitPrice; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(
                        "value", "Цена не может быть отрицательной.");

                unitPrice = value;
            }
        }

        // Количество (не может быть отрицательным)
        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(
                        "value", "Количество не может быть отрицательным.");

                quantity = value;
            }
        }

        public SaleItem(
            int? productId,
            int? animalId,
            decimal unitPrice,
            int quantity)
        {
            ProductId = productId;
            AnimalId = animalId;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public SaleItem(
            int id,
            int saleId,
            int? productId,
            int? animalId,
            decimal unitPrice,
            int quantity)
        {
            Id = id;
            SaleId = saleId;
            ProductId = productId;
            AnimalId = animalId;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
}
