using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO.Models.Product
{
    public class Sale
    {
        public int Id { get; set; }

        public DateTime SaleDate { get; set; }

        public int CustomerId { get; set; }

        public Customer Customer { get; set; }

        public List<SaleItem> Items { get; set; }

        public decimal TotalAmount
        {
            get
            {
                return Items.Sum(
                    item => item.UnitPrice * item.Quantity);
            }
        }

        // Создание новой продажи
        public Sale(int customerId)
        {
            CustomerId = customerId;
            SaleDate = DateTime.Now;
            Items = new List<SaleItem>();
        }

        // Создание продажи при чтении из базы
        public Sale(int id, DateTime saleDate, int customerId)
        {
            Id = id;
            SaleDate = saleDate;
            CustomerId = customerId;
            Items = new List<SaleItem>();
        }
    }
}
