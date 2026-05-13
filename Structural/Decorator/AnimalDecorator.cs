using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Structural.Decorator
{
    // Базовий інтерфейс
    public interface IAnimal
    {
        string GetDescription();
        decimal GetCareCost();
    }

    // Проста тварина
    public class SimpleAnimal : IAnimal
    {
        public string GetDescription() => "Звичайна тварина";
        public decimal GetCareCost() => 100m;
    }

    // Базовий декоратор
    public abstract class AnimalDecorator : IAnimal
    {
        protected IAnimal _animal;

        public AnimalDecorator(IAnimal animal)
        {
            _animal = animal;
        }

        public virtual string GetDescription() => _animal.GetDescription();
        public virtual decimal GetCareCost() => _animal.GetCareCost();
    }

    // Декоратор — дресирована
    public class TrainedDecorator : AnimalDecorator
    {
        public TrainedDecorator(IAnimal animal) : base(animal) { }

        public override string GetDescription() => _animal.GetDescription() + " + дресирована";
        public override decimal GetCareCost() => _animal.GetCareCost() + 50m;
    }

    // Декоратор — нашийник
    public class CollarDecorator : AnimalDecorator
    {
        public CollarDecorator(IAnimal animal) : base(animal) { }

        public override string GetDescription() => _animal.GetDescription() + " + нашийник";
        public override decimal GetCareCost() => _animal.GetCareCost() + 20m;
    }

    // Декоратор — мікрочіп
    public class MicrochipDecorator : AnimalDecorator
    {
        public MicrochipDecorator(IAnimal animal) : base(animal) { }

        public override string GetDescription() => _animal.GetDescription() + " + мікрочіп";
        public override decimal GetCareCost() => _animal.GetCareCost() + 30m;
    }
}
