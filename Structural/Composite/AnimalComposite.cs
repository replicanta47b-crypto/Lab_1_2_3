using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Structural.Composite
{
    // Загальний інтерфейс
    public interface IZooComponent
    {
        void Display(int depth = 0);
    }

    // Окрема тварина
    public class ZooAnimal : IZooComponent
    {
        public string Name { get; set; }
        public string Species { get; set; }

        public ZooAnimal(string name, string species)
        {
            Name = name;
            Species = species;
        }

        public void Display(int depth = 0)
        {
            Console.WriteLine($"{new string('-', depth)} {Name} ({Species})");
        }
    }

    // Секція зоопарку
    public class ZooSection : IZooComponent
    {
        public string Name { get; set; }
        private List<IZooComponent> _animals = new List<IZooComponent>();

        public ZooSection(string name)
        {
            Name = name;
        }

        public void Add(IZooComponent component)
        {
            _animals.Add(component);
        }

        public void Display(int depth = 0)
        {
            Console.WriteLine($"{new string('-', depth)} [{Name}]");
            foreach (var animal in _animals)
                animal.Display(depth + 2);
        }
    }
}
