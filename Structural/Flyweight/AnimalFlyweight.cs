using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Structural.Flyweight
{
    // Flyweight — спільні дані про вид
    public class AnimalSpecies
    {
        public string Species { get; private set; }
        public string Diet { get; private set; }
        public string Habitat { get; private set; }

        public AnimalSpecies(string species, string diet, string habitat)
        {
            Species = species;
            Diet = diet;
            Habitat = habitat;
        }

        public void Display(string animalName)
        {
            Console.WriteLine($"Тварина: {animalName} | Вид: {Species} | " +
                              $"Їжа: {Diet} | Середовище: {Habitat}");
        }
    }

    // Фабрика видів
    public class AnimalSpeciesFactory
    {
        private Dictionary<string, AnimalSpecies> _species = new();

        public AnimalSpecies GetSpecies(string species, string diet, string habitat)
        {
            if (!_species.ContainsKey(species))
            {
                _species[species] = new AnimalSpecies(species, diet, habitat);
                Console.WriteLine($"Створено новий вид: {species}");
            }
            return _species[species];
        }

        public int GetTotalSpecies() => _species.Count;
    }
}
