using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Creational.Prototype
{
    public class Animal
    {
        public string Name { get; set; }
        public string Species { get; set; }
        public int Age { get; set; }
        public bool IsDangerous { get; set; }

        public Animal(string name, string species, int age, bool isDangerous)
        {
            Name = name;
            Species = species;
            Age = age;
            IsDangerous = isDangerous;
        }

        public Animal Clone()
        {
            return new Animal(Name, Species, Age, IsDangerous);
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Тварина: {Name} | Вид: {Species} | " +
                              $"Вік: {Age} | Небезпечна: {(IsDangerous ? "Так" : "Ні")}");
        }
    }
}
