using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO.Models
{
    public class Bird : Animal
    {
        public bool CanFly { get; set; }

        public override string AnimalType => "Птица";

        public override string GetDescription()
        {
            return base.GetDescription() +
                   (CanFly ? ", умеет летать" : ", не умеет летать");
        }

        public Bird(
            string name,
            DateTime birthDate,
            int breedId,
            decimal price,
            bool canFly)
            : base(name, birthDate, breedId, price)
        {
            CanFly = canFly;
        }
        public Bird()
    : base("", DateTime.Now, 0, 0)
        {
        }
    }
}
