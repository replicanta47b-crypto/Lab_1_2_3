using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Creational.Builder
{
    public class AnimalProfile
    {
        public string Name { get; set; }
        public string Species { get; set; }
        public int Age { get; set; }
        public bool IsVaccinated { get; set; }
        public string Color { get; set; }

        public void ShowInfo()
        {
            Console.WriteLine("=== Профіль тварини ===");
            Console.WriteLine($"Імʼя: {Name}");
            Console.WriteLine($"Вид: {Species}");
            Console.WriteLine($"Вік: {Age} років");
            Console.WriteLine($"Щеплення: {(IsVaccinated ? "Так" : "Ні")}");
            Console.WriteLine($"Колір: {Color}");
        }
    }

    public class AnimalProfileBuilder
    {
        private AnimalProfile _profile = new AnimalProfile();

        public AnimalProfileBuilder SetName(string name)
        {
            _profile.Name = name;
            return this;
        }

        public AnimalProfileBuilder SetSpecies(string species)
        {
            _profile.Species = species;
            return this;
        }

        public AnimalProfileBuilder SetAge(int age)
        {
            _profile.Age = age;
            return this;
        }

        public AnimalProfileBuilder Vaccinate()
        {
            _profile.IsVaccinated = true;
            return this;
        }

        public AnimalProfileBuilder SetColor(string color)
        {
            _profile.Color = color;
            return this;
        }

        public AnimalProfile Build()
        {
            return _profile;
        }
    }
}
