using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Structural.Bridge
{
    // Інтерфейс середовища
    public interface IHabitat
    {
        void Describe();
    }

    // Конкретні середовища
    public class Forest : IHabitat
    {
        public void Describe() => Console.WriteLine("Живе в лісі");
    }

    public class Zoo : IHabitat
    {
        public void Describe() => Console.WriteLine("Живе в зоопарку");
    }

    // Абстрактна тварина
    public abstract class Animal
    {
        protected IHabitat _habitat;

        public Animal(IHabitat habitat)
        {
            _habitat = habitat;
        }

        public abstract void Describe();
    }

    // Конкретні тварини
    public class Wolf : Animal
    {
        public Wolf(IHabitat habitat) : base(habitat) { }

        public override void Describe()
        {
            Console.Write("Вовк: ");
            _habitat.Describe();
        }
    }

    public class Bear : Animal
    {
        public Bear(IHabitat habitat) : base(habitat) { }

        public override void Describe()
        {
            Console.Write("Ведмідь: ");
            _habitat.Describe();
        }
    }
}
