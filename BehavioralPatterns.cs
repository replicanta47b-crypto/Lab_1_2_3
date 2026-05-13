using System;
using System.Collections.Generic;

// 1. Chain of Responsibility (Ланцюжок обов'язків)
namespace Lab_1.Behavioral.ChainOfResponsibility
{
    public abstract class StaffHandler
    {
        protected StaffHandler _nextHandler;
        public StaffHandler SetNext(StaffHandler handler)
        {
            _nextHandler = handler;
            return handler;
        }
        public abstract void HandleRequest(string request);
    }

    public class ZooKeeper : StaffHandler
    {
        public override void HandleRequest(string request)
        {
            if (request == "Годувати") Console.WriteLine("Доглядач: Я погодую тварин.");
            else _nextHandler?.HandleRequest(request);
        }
    }

    public class Veterinarian : StaffHandler
    {
        public override void HandleRequest(string request)
        {
            if (request == "Лікувати") Console.WriteLine("Ветеринар: Я огляну та вилікую тварину.");
            else _nextHandler?.HandleRequest(request);
        }
    }
}

// 2. Command (Команда)
namespace Lab_1.Behavioral.Command
{
    public interface ICommand { void Execute(); }
    
    public class AnimalReceiver
    {
        public void Eat() => Console.WriteLine("Тварина радісно їсть.");
        public void Sleep() => Console.WriteLine("Тварина лягає спати.");
    }

    public class FeedCommand : ICommand
    {
        private AnimalReceiver _animal;
        public FeedCommand(AnimalReceiver animal) => _animal = animal;
        public void Execute() => _animal.Eat();
    }

    public class ZooAppInvoker
    {
        private ICommand _command;
        public void SetCommand(ICommand command) => _command = command;
        public void PressButton() => _command.Execute();
    }
}

// 3. Iterator (Ітератор)
namespace Lab_1.Behavioral.Iterator
{
    public interface IAnimalIterator { bool HasNext(); string GetNext(); }
    public interface IAnimalCollection { IAnimalIterator CreateIterator(); }

    public class EnclosureCollection : IAnimalCollection
    {
        private List<string> _animals = new List<string>();
        public void AddAnimal(string animal) => _animals.Add(animal);
        public int Count => _animals.Count;
        public string this[int index] => _animals[index];
        public IAnimalIterator CreateIterator() => new EnclosureIterator(this);
    }

    public class EnclosureIterator : IAnimalIterator
    {
        private EnclosureCollection _collection;
        private int _position = 0;
        public EnclosureIterator(EnclosureCollection collection) => _collection = collection;
        public bool HasNext() => _position < _collection.Count;
        public string GetNext() => _collection[_position++];
    }
}

// 4. Mediator (Посередник)
namespace Lab_1.Behavioral.Mediator
{
    public interface IMediator { void Notify(object sender, string ev); }

    public class ZooControlCenter : IMediator
    {
        public Enclosure Enclosure { get; set; }
        public Security Security { get; set; }

        public void Notify(object sender, string ev)
        {
            if (ev == "Втеча") {
                Console.WriteLine("Диспетчер: Отримано сигнал тривоги!");
                Security.Lockdown();
            }
        }
    }

    public abstract class BaseComponent
    {
        protected IMediator _mediator;
        public BaseComponent(IMediator mediator) => _mediator = mediator;
    }

    public class Enclosure : BaseComponent
    {
        public Enclosure(IMediator mediator) : base(mediator) { }
        public void AnimalEscaped() {
            Console.WriteLine("Вольєр: Тварина втекла!");
            _mediator.Notify(this, "Втеча");
        }
    }

    public class Security : BaseComponent
    {
        public Security(IMediator mediator) : base(mediator) { }
        public void Lockdown() => Console.WriteLine("Охорона: Блокуємо всі виходи!");
    }
}

// 5. Memento (Знімок)
namespace Lab_1.Behavioral.Memento
{
    public class AnimalStateMemento
    {
        public string State { get; private set; }
        public AnimalStateMemento(string state) => State = state;
    }

    public class AnimalOriginator
    {
        public string HealthState { get; set; }
        public AnimalStateMemento Save() => new AnimalStateMemento(HealthState);
        public void Restore(AnimalStateMemento memento)
        {
            HealthState = memento.State;
            Console.WriteLine($"Стан здоров'я відновлено до: {HealthState}");
        }
    }

    public class VetCaretaker
    {
        public AnimalStateMemento History { get; set; }
    }
}

// 6. Observer (Спостерігач)
namespace Lab_1.Behavioral.Observer
{
    public interface IObserver { void Update(string message); }
    
    public class ZooVisitor : IObserver
    {
        private string _name;
        public ZooVisitor(string name) => _name = name;
        public void Update(string message) => Console.WriteLine($"Відвідувач {_name} отримав сповіщення: {message}");
    }

    public class ZooAnnouncer
    {
        private List<IObserver> _observers = new List<IObserver>();
        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Notify(string message)
        {
            foreach (var obs in _observers) obs.Update(message);
        }
    }
}

// 7. State (Стан)
namespace Lab_1.Behavioral.State
{
    public interface IAnimalState { void Handle(AnimalContext context); }

    public class SleepingState : IAnimalState
    {
        public void Handle(AnimalContext context)
        {
            Console.WriteLine("Тварина прокидається і стає голодною.");
            context.State = new HungryState();
        }
    }

    public class HungryState : IAnimalState
    {
        public void Handle(AnimalContext context)
        {
            Console.WriteLine("Тварина наїлася і йде спати.");
            context.State = new SleepingState();
        }
    }

    public class AnimalContext
    {
        public IAnimalState State { get; set; }
        public AnimalContext(IAnimalState state) => State = state;
        public void Request() => State.Handle(this);
    }
}

// 8. Strategy (Стратегія)
namespace Lab_1.Behavioral.Strategy
{
    public interface IMoveStrategy { void Move(); }
    public class FlyStrategy : IMoveStrategy { public void Move() => Console.WriteLine("Літає в небі."); }
    public class SwimStrategy : IMoveStrategy { public void Move() => Console.WriteLine("Плаває у воді."); }

    public class AnimalMover
    {
        private IMoveStrategy _strategy;
        public AnimalMover(IMoveStrategy strategy) => _strategy = strategy;
        public void PerformMove() => _strategy.Move();
    }
}

// 9. Template Method (Шаблонний метод)
namespace Lab_1.Behavioral.TemplateMethod
{
    public abstract class ZooRoutine
    {
        public void DailyRoutine()
        {
            Arrive();
            PerformDuties();
            Leave();
        }
        private void Arrive() => Console.WriteLine("Прибуття до зоопарку.");
        protected abstract void PerformDuties();
        private void Leave() => Console.WriteLine("Завершення зміни і вихід.");
    }

    public class CleanerRoutine : ZooRoutine
    {
        protected override void PerformDuties() => Console.WriteLine("Прибирання вольєрів.");
    }
}

// 10. Visitor (Відвідувач)
namespace Lab_1.Behavioral.Visitor
{
    public interface IVisitor { void Visit(Lion lion); void Visit(Dolphin dolphin); }
    public interface IElement { void Accept(IVisitor visitor); }

    public class Lion : IElement { public void Accept(IVisitor visitor) => visitor.Visit(this); }
    public class Dolphin : IElement { public void Accept(IVisitor visitor) => visitor.Visit(this); }

    public class VetCheckVisitor : IVisitor
    {
        public void Visit(Lion lion) => Console.WriteLine("Ветеринар оглядає зуби Лева.");
        public void Visit(Dolphin dolphin) => Console.WriteLine("Ветеринар вимірює температуру Дельфіна.");
    }
}