using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Creational.Factory
{
    public interface IAnimal
    {
        void Speak();
    }

    public class Parrot : IAnimal
    {
        public void Speak() => Console.WriteLine("Папуга: Привіт! Привіт!");
    }

    public class Rabbit : IAnimal
    {
        public void Speak() => Console.WriteLine("Кролик: ...(мовчить і смикає носом)");
    }

    public class Hamster : IAnimal
    {
        public void Speak() => Console.WriteLine("Хом'як: ...(біжить в колесі)");
    }

    public class AnimalShelterFactory
    {
        public static IAnimal AdoptAnimal(string type)
        {
            return type.ToLower() switch
            {
                "папуга" => new Parrot(),
                "кролик" => new Rabbit(),
                "хом'як" => new Hamster(),
                _ => throw new ArgumentException($"Такої тварини немає: {type}")
            };
        }
    }
}
