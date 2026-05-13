using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Structural.Adapter
{
    // Новий інтерфейс
    public interface IAnimalRegistry
    {
        void RegisterAnimal();
    }

    // Стара система
    public class OldAnimalRegistry
    {
        public void AddAnimalToList()
        {
            Console.WriteLine("Стара система: додаю тварину до списку...");
        }
    }

    // Адаптер
    public class AnimalRegistryAdapter : IAnimalRegistry
    {
        private OldAnimalRegistry _oldRegistry;

        public AnimalRegistryAdapter(OldAnimalRegistry oldRegistry)
        {
            _oldRegistry = oldRegistry;
        }

        public void RegisterAnimal()
        {
            Console.WriteLine("Адаптер: перетворюю команду...");
            _oldRegistry.AddAnimalToList();
        }
    }
}
