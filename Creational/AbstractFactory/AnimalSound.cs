using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Creational.AbstractFactory
{
    public interface IAnimal
    {
        void Speak();
    }

    public interface IHabitat
    {
        void Describe();
    }

    // Дикі тварини
    public class Wolf : IAnimal
    {
        public void Speak() => Console.WriteLine("Вовк: Аааwooo!");
    }

    public class WildHabitat : IHabitat
    {
        public void Describe() => Console.WriteLine("Середовище: Ліс");
    }

    // Домашні тварини
    public class GoldenRetriever : IAnimal
    {
        public void Speak() => Console.WriteLine("Золотистий ретрівер: Гав!");
    }

    public class HomeHabitat : IHabitat
    {
        public void Describe() => Console.WriteLine("Середовище: Дім");
    }

    // Абстрактна фабрика
    public interface IAnimalFactory
    {
        IAnimal CreateAnimal();
        IHabitat CreateHabitat();
    }

    public class WildAnimalFactory : IAnimalFactory
    {
        public IAnimal CreateAnimal() => new Wolf();
        public IHabitat CreateHabitat() => new WildHabitat();
    }

    public class DomesticAnimalFactory : IAnimalFactory
    {
        public IAnimal CreateAnimal() => new GoldenRetriever();
        public IHabitat CreateHabitat() => new HomeHabitat();
    }
}
