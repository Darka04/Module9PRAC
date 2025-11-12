using System;
using System.Collections.Generic;
namespace DesignPatterns.Composite
{
    abstract class OrganizationComponent
    { public string Name { get; set; }
        public abstract decimal GetBudget();
        public abstract int GetEmployeeCount();
        public abstract void Display(int indent = 0);
    }
    class Employee : OrganizationComponent
    { public string Position { get; set; }
        public decimal Salary { get; set; }

        public Employee(string name, string position, decimal salary)
        {
            Name = name;
            Position = position;
            Salary = salary;
        }
        public override decimal GetBudget() => Salary;
        public override int GetEmployeeCount() => 1;
        public override void Display(int indent = 0)
        {
            Console.WriteLine(new string(' ', indent) + $"{Name} ({Position}), зарплата: {Salary}₸");
        }
    }
    class Contractor : OrganizationComponent
    { public string Position { get; set; }
        public decimal FixedPayment { get; set; }

        public Contractor(string name, string position, decimal fixedPayment)
        {
            Name = name;
            Position = position;
            FixedPayment = fixedPayment;
        }
        public override decimal GetBudget() => 0;
        public override int GetEmployeeCount() => 0;
        public override void Display(int indent = 0)
        {
            Console.WriteLine(new string(' ', indent) + $"{Name} ({Position}), контракт: {FixedPayment}₸");
        }
    }
    class Department : OrganizationComponent
    {
        private List<OrganizationComponent> components = new();
        public Department(string name) => Name = name;

        public void Add(OrganizationComponent component) => components.Add(component);
        public void Remove(OrganizationComponent component) => components.Remove(component);

        public override decimal GetBudget()
        {
            decimal total = 0;
            foreach (var c in components) total += c.GetBudget();
            return total;
        }

        public override int GetEmployeeCount()
        {
            int total = 0;
            foreach (var c in components) total += c.GetEmployeeCount();
            return total;
        }
        public override void Display(int indent = 0)
        {
            Console.WriteLine(new string(' ', indent) + $"Отдел: {Name}");
            foreach (var c in components)
                c.Display(indent + 4);
        }
    }
    class CompositeApp
    {
        public static void Run()
        {
            Console.WriteLine("Демонстрация паттерна Компоновщик");

            Department headOffice = new Department("Головной офис");
            Department itDept = new Department("IT отдел");
            Department hrDept = new Department("HR отдел");
            itDept.Add(new Employee("Алибек", "Разработчик", 300000));
            itDept.Add(new Employee("Нурсултан", "Тестировщик", 250000));
            itDept.Add(new Contractor("Кот", "Консультант", 200000));

            hrDept.Add(new Employee("Али", "HR менеджер", 180000));

            headOffice.Add(itDept);
            headOffice.Add(hrDept);
            headOffice.Add(new Employee("Дарын", "Директор", 500000));
            headOffice.Display();
            Console.WriteLine($"\nОбщий бюджет компании: {headOffice.GetBudget()}₸");
            Console.WriteLine($"Общее количество сотрудников: {headOffice.GetEmployeeCount()}");
        }
    }
}
