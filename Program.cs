using Lab_1.Creational.AbstractFactory;
using Lab_1.Creational.Builder;
using Lab_1.Creational.Factory;
using Lab_1.Creational.FactoryMethod;
using Lab_1.Creational.Prototype;
using Lab_1.Creational.Singleton;

using Lab_1.Structural.Adapter;
using Lab_1.Structural.Bridge;
using Lab_1.Structural.Composite;
using Lab_1.Structural.Decorator;
using Lab_1.Structural.Facade;
using Lab_1.Structural.Flyweight;
using Lab_1.Structural.Proxy;

using Lab_1.Behavioral.ChainOfResponsibility;
using Lab_1.Behavioral.Command;
using Lab_1.Behavioral.Iterator;
using Lab_1.Behavioral.Mediator;
using Lab_1.Behavioral.Memento;
using Lab_1.Behavioral.Observer;
using Lab_1.Behavioral.State;
using Lab_1.Behavioral.Strategy;
using Lab_1.Behavioral.TemplateMethod;
using Lab_1.Behavioral.Visitor;
using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// SINGLETON
Console.WriteLine("========== SINGLETON ==========");
var director1 = ZooDirector.GetInstance();
var director2 = ZooDirector.GetInstance();
director1.FeedAnimal("Лев");
Console.WriteLine($"Один і той самий директор? {ReferenceEquals(director1, director2)}");

Console.WriteLine();

// PROTOTYPE
Console.WriteLine("========== PROTOTYPE ==========");
var originalAnimal = new Lab_1.Creational.Prototype.Animal("Симба", "Лев", 3, true);
var clonedAnimal = originalAnimal.Clone();
clonedAnimal.Name = "Нала";
clonedAnimal.Age = 2;
Console.WriteLine("Оригінал:");
originalAnimal.ShowInfo();
Console.WriteLine("Копія (змінена):");
clonedAnimal.ShowInfo();

Console.WriteLine();

// FACTORY METHOD
Console.WriteLine("========== FACTORY METHOD ==========");
AnimalTrainer dogTrainer = new DogTrainer();
AnimalTrainer catTrainer = new CatTrainer();
Console.WriteLine("Тренер собак:");
dogTrainer.Train();
Console.WriteLine("Тренер котів:");
catTrainer.Train();

Console.WriteLine();

// FACTORY
Console.WriteLine("========== FACTORY ==========");
var parrot = AnimalShelterFactory.AdoptAnimal("папуга");
var rabbit = AnimalShelterFactory.AdoptAnimal("кролик");
var hamster = AnimalShelterFactory.AdoptAnimal("хом'як");
parrot.Speak();
rabbit.Speak();
hamster.Speak();

Console.WriteLine();

// BUILDER
Console.WriteLine("========== BUILDER ==========");
AnimalProfile profile = new AnimalProfileBuilder()
    .SetName("Барсик")
    .SetSpecies("Кіт")
    .SetAge(2)
    .Vaccinate()
    .SetColor("Рудий")
    .Build();
profile.ShowInfo();

Console.WriteLine();

// ABSTRACT FACTORY
Console.WriteLine("========== ABSTRACT FACTORY ==========");
Console.WriteLine("--- Дикі тварини ---");
IAnimalFactory wildFactory = new WildAnimalFactory();
wildFactory.CreateAnimal().Speak();
wildFactory.CreateHabitat().Describe();

Console.WriteLine("--- Домашні тварини ---");
IAnimalFactory domesticFactory = new DomesticAnimalFactory();
domesticFactory.CreateAnimal().Speak();
domesticFactory.CreateHabitat().Describe();

// ADAPTER
Console.WriteLine("========== ADAPTER ==========");
OldAnimalRegistry oldRegistry = new OldAnimalRegistry();
IAnimalRegistry adapter = new AnimalRegistryAdapter(oldRegistry);
adapter.RegisterAnimal();

Console.WriteLine();

// BRIDGE
Console.WriteLine("========== BRIDGE ==========");
Lab_1.Structural.Bridge.Animal wolfInForest = new Lab_1.Structural.Bridge.Wolf(new Forest());
Lab_1.Structural.Bridge.Animal bearInZoo = new Lab_1.Structural.Bridge.Bear(new Zoo());
wolfInForest.Describe();
bearInZoo.Describe();

Console.WriteLine();

// COMPOSITE
Console.WriteLine("========== COMPOSITE ==========");
var zoo = new ZooSection("Весь зоопарк");

var wildSection = new ZooSection("Дикі тварини");
wildSection.Add(new ZooAnimal("Симба", "Лев"));
wildSection.Add(new ZooAnimal("Балу", "Ведмідь"));

var domesticSection = new ZooSection("Домашні тварини");
domesticSection.Add(new ZooAnimal("Барсик", "Кіт"));
domesticSection.Add(new ZooAnimal("Рекс", "Собака"));

zoo.Add(wildSection);
zoo.Add(domesticSection);
zoo.Display();

Console.WriteLine();

// DECORATOR
Console.WriteLine("========== DECORATOR ==========");
Lab_1.Structural.Decorator.IAnimal simpleAnimal = new SimpleAnimal();
Console.WriteLine($"{simpleAnimal.GetDescription()} — {simpleAnimal.GetCareCost()}грн");

Lab_1.Structural.Decorator.IAnimal trained = new TrainedDecorator(simpleAnimal);
Console.WriteLine($"{trained.GetDescription()} — {trained.GetCareCost()}грн");

Lab_1.Structural.Decorator.IAnimal trainedWithCollar = new CollarDecorator(trained);
Console.WriteLine($"{trainedWithCollar.GetDescription()} — {trainedWithCollar.GetCareCost()}грн");

Lab_1.Structural.Decorator.IAnimal fullAnimal = new MicrochipDecorator(trainedWithCollar);
Console.WriteLine($"{fullAnimal.GetDescription()} — {fullAnimal.GetCareCost()}грн");

Console.WriteLine();

// FACADE
Console.WriteLine("========== FACADE ==========");
AnimalShelterFacade shelterFacade = new AnimalShelterFacade();
shelterFacade.AdoptAnimal("Рекс");

Console.WriteLine();

// FLYWEIGHT
Console.WriteLine("========== FLYWEIGHT ==========");
AnimalSpeciesFactory speciesFactory = new AnimalSpeciesFactory();

var lion = speciesFactory.GetSpecies("Лев", "Мʼясо", "Савана");
var cat = speciesFactory.GetSpecies("Кіт", "Риба", "Дім");

lion.Display("Симба");
cat.Display("Барсик");
lion.Display("Нала");
cat.Display("Мурчик");

Console.WriteLine($"Всього видів в памʼяті: {speciesFactory.GetTotalSpecies()}");

Console.WriteLine();

Console.WriteLine("========== PROXY ==========");
DangerousAnimalProxy proxy = new DangerousAnimalProxy();
proxy.AddAuthorizedVisitor("Олег");
proxy.Visit("Олег");
proxy.Visit("Марія");

Console.WriteLine("\n\n=============== ПОВЕДІНКОВІ ПАТЕРНИ (BEHAVIORAL) ===============");

// 1. CHAIN OF RESPONSIBILITY
Console.WriteLine("\n========== 1. CHAIN OF RESPONSIBILITY ==========");
var keeper = new ZooKeeper();
var vet = new Veterinarian();
keeper.SetNext(vet);

Console.WriteLine("Запит: Годувати");
keeper.HandleRequest("Годувати");
Console.WriteLine("Запит: Лікувати");
keeper.HandleRequest("Лікувати");

// 2. COMMAND
Console.WriteLine("\n========== 2. COMMAND ==========");
var animalReceiver = new AnimalReceiver();
var feedCmd = new FeedCommand(animalReceiver);
var app = new ZooAppInvoker();

app.SetCommand(feedCmd);
app.PressButton();

// 3. ITERATOR
Console.WriteLine("\n========== 3. ITERATOR ==========");
var enclosure = new EnclosureCollection();
enclosure.AddAnimal("Зебра");
enclosure.AddAnimal("Жираф");
enclosure.AddAnimal("Носоріг");

var iterator = enclosure.CreateIterator();
while (iterator.HasNext())
{
    Console.WriteLine($"У вольєрі: {iterator.GetNext()}");
}

// 4. MEDIATOR
Console.WriteLine("\n========== 4. MEDIATOR ==========");
var controlCenter = new ZooControlCenter();
var monkeyEnclosure = new Enclosure(controlCenter);
var zooSecurity = new Security(controlCenter);

controlCenter.Enclosure = monkeyEnclosure;
controlCenter.Security = zooSecurity;

monkeyEnclosure.AnimalEscaped();

// 5. MEMENTO
Console.WriteLine("\n========== 5. MEMENTO ==========");
var patient = new AnimalOriginator { HealthState = "Хворий (температура)" };
Console.WriteLine($"Поточний стан: {patient.HealthState}");

var caretaker = new VetCaretaker { History = patient.Save() }; 

patient.HealthState = "Після операції (слабкий)";
Console.WriteLine($"Новий стан: {patient.HealthState}");

patient.Restore(caretaker.History); 

// 6. OBSERVER
Console.WriteLine("\n========== 6. OBSERVER ==========");
var announcer = new ZooAnnouncer();
announcer.Attach(new ZooVisitor("Анна"));
announcer.Attach(new ZooVisitor("Максим"));

announcer.Notify("Почалося годування пінгвінів!");

// 7. STATE
Console.WriteLine("\n========== 7. STATE ==========");
var animalContext = new AnimalContext(new SleepingState());
animalContext.Request(); 
animalContext.Request(); 

// 8. STRATEGY
Console.WriteLine("\n========== 8. STRATEGY ==========");
var eagle = new AnimalMover(new FlyStrategy());
Console.Write("Орел: ");
eagle.PerformMove();

var penguinMove = new AnimalMover(new SwimStrategy());
Console.Write("Пінгвін: ");
penguinMove.PerformMove();

// 9. TEMPLATE METHOD
Console.WriteLine("\n========== 9. TEMPLATE METHOD ==========");
ZooRoutine cleaner = new CleanerRoutine();
cleaner.DailyRoutine();

// 10. VISITOR
Console.WriteLine("\n========== 10. VISITOR ==========");
var vetCheck = new VetCheckVisitor();
var zooLion = new Lab_1.Behavioral.Visitor.Lion();
var zooDolphin = new Lab_1.Behavioral.Visitor.Dolphin();

zooLion.Accept(vetCheck);
zooDolphin.Accept(vetCheck);