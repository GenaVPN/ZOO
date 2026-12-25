using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO.Models
{
    public class Breed
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string AnimalType { get; set; }

        public Breed(string name, string animalType)
        {
            Name = name;
            AnimalType = animalType;
        }

        public Breed(int id, string name, string animalType)
        {
            Id = id;
            Name = name;
            AnimalType = animalType;
        }
        public Breed()
        {
        }
    }
}
