using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Creational.Singleton
{
    public class ZooDirector
    {
        private static ZooDirector _instance;

        private ZooDirector()
        {
            Console.WriteLine("Директора зоопарку призначено!");
        }

        public static ZooDirector GetInstance()
        {
            if (_instance == null)
                _instance = new ZooDirector();
            return _instance;
        }

        public void FeedAnimal(string animal)
        {
            Console.WriteLine($"Директор наказав погодувати: {animal}");
        }
    }
}
