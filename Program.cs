using System;
using DesignPatterns.Facade;
using DesignPatterns.Composite;
namespace DesignPatterns
{ class Program
    { static void Main(string[] args)
        { Console.WriteLine("1 - Фасад");
            Console.WriteLine("2 - Компоновщик");
            Console.Write("Введите номер: ");
            string choice = Console.ReadLine();
            if (choice == "1")
                FacadeApp.Run();
            else if (choice == "2")
                CompositeApp.Run();
            else
                Console.WriteLine("Неверный выбор.");
        }
    }
}