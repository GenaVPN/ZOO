using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO.Models.Product
{
    public class Supplier
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Phone { get; set; }

        public Supplier(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }
        public Supplier(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
        }
    }
}
