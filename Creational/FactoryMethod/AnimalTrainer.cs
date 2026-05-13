using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Creational.FactoryMethod
{
    public interface IAnimal
    {
        void MakeSound();
    }

    public class Dog : IAnimal
    {
        public void MakeSound() => Console.WriteLine("Собака: Гав-гав!");
    }

    public class Cat : IAnimal
    {
        public void MakeSound() => Console.WriteLine("Кіт: Няв-няв!");
    }

    public abstract class AnimalTrainer
    {
        public abstract IAnimal CreateAnimal();

        public void Train()
        {
            IAnimal animal = CreateAnimal();
            animal.MakeSound();
            Console.WriteLine("Тварина натренована!");
        }
    }

    public class DogTrainer : AnimalTrainer
    {
        public override IAnimal CreateAnimal() => new Dog();
    }

    public class CatTrainer : AnimalTrainer
    {
        public override IAnimal CreateAnimal() => new Cat();
    }
}
