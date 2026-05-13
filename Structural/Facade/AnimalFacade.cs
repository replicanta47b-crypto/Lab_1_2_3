using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Structural.Facade
{
    // Складні підсистеми
    public class VetInspection
    {
        public void Inspect() => Console.WriteLine("Ветеринар оглядає тварину...");
    }

    public class VaccinationService
    {
        public void Vaccinate() => Console.WriteLine("Робимо щеплення...");
    }

    public class AnimalRegistration
    {
        public void Register() => Console.WriteLine("Реєструємо тварину в базі...");
    }

    public class ShelterRoom
    {
        public void AssignRoom() => Console.WriteLine("Призначаємо кімнату в притулку...");
    }

    // Фасад
    public class AnimalShelterFacade
    {
        private VetInspection _inspection = new VetInspection();
        private VaccinationService _vaccination = new VaccinationService();
        private AnimalRegistration _registration = new AnimalRegistration();
        private ShelterRoom _room = new ShelterRoom();

        public void AdoptAnimal(string animalName)
        {
            Console.WriteLine($"=== Приймаємо {animalName} до притулку ===");
            _inspection.Inspect();
            _vaccination.Vaccinate();
            _registration.Register();
            _room.AssignRoom();
            Console.WriteLine($"{animalName} успішно прийнято!");
        }
    }
}
