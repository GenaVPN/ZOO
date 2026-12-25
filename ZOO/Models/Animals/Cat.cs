using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO.Models
{
    public class Cat : Animal
    {
        public string FurType { get; set; } = "";

        public override string AnimalType => "Кошка";

        public override string GetDescription()
        {
            return base.GetDescription() + ", шерсть: " +
                   (string.IsNullOrWhiteSpace(FurType)
                       ? "не указана"
                       : FurType);
        }

        public Cat(
            string name,
            DateTime birthDate,
            int breedId,
            decimal price,
            string furType)
            : base(name, birthDate, breedId, price)
        {
            FurType = furType;
        }
        public Cat()
    : base("", DateTime.Now, 0, 0)
        {
        }
    }
}
