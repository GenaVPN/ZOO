using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO.Models
{
    public class Dog : Animal
    {
        public string TrainingLevel { get; set; } = "";

        public override string AnimalType => "Собака";

        public override string GetDescription()
        {
            return base.GetDescription() + ", дрессировка: " +
                   (string.IsNullOrWhiteSpace(TrainingLevel)
                       ? "не указана"
                       : TrainingLevel);
        }

        public Dog(
            string name,
            DateTime birthDate,
            int breedId,
            decimal price,
            string trainingLevel)
            : base(name, birthDate, breedId, price)
        {
            TrainingLevel = trainingLevel;
        }

        public Dog()
    : base("", DateTime.Now, 0, 0)
        {
        }
    }
}
