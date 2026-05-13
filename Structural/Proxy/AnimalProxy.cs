using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1.Structural.Proxy
{
    // Інтерфейс
    public interface IDangerousAnimalService
    {
        void Visit(string visitorName);
    }

    // Реальний сервіс
    public class DangerousAnimalService : IDangerousAnimalService
    {
        public void Visit(string visitorName)
        {
            Console.WriteLine($"{visitorName} відвідує небезпечну тварину");
        }
    }

    // Проксі — перевіряє дозвіл
    public class DangerousAnimalProxy : IDangerousAnimalService
    {
        private DangerousAnimalService _realService = new DangerousAnimalService();
        private List<string> _authorizedVisitors = new List<string>();

        public void AddAuthorizedVisitor(string visitorName)
        {
            _authorizedVisitors.Add(visitorName);
            Console.WriteLine($"{visitorName} отримав дозвіл");
        }

        public void Visit(string visitorName)
        {
            if (_authorizedVisitors.Contains(visitorName))
            {
                _realService.Visit(visitorName);
            }
            else
            {
                Console.WriteLine($"{visitorName} не має дозволу!");
            }
        }
    }
}
