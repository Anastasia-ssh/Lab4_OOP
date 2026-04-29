using System;
using System.Collections.Generic;

namespace Task4
{
    public interface IPayable
    {
        decimal CalculateSalary();
        string GetPayInfo();
    }

    // Абстрактный класс
    abstract class Employee : IPayable
    {
        private string _name;
        private int _id;

        private static int _nextId = 1; 

        public string Name
        {
            get { return _name; }
        }

        public int Id
        {
            get { return _id; }
        }

        public Employee(string name)
        {
            _name = name;
            _id = _nextId;     
            _nextId++;         
        }

        public abstract decimal CalculateSalary();

        public virtual string GetInfo()
        {
            return $"{_name} (ID: {_id})";
        }
        public string GetPayInfo()
        {
            return $"{GetInfo()}: {CalculateSalary()} руб.";
        }
    }

    //FullTimeEmployee
    class FullTimeEmployee : Employee
    {
        private decimal _monthlySalary;

        public FullTimeEmployee(string name, decimal monthlySalary) : base(name)
        {
            _monthlySalary = monthlySalary;
        }

        public override decimal CalculateSalary()
        {
            return _monthlySalary;
        }
    }

    //PartTimeEmployee
    class PartTimeEmployee : Employee
    {
        private decimal _hourlyRate;
        private int _hoursWorked;

        public PartTimeEmployee(string name, decimal hourlyRate, int hoursWorked)
            : base(name)
        {
            _hourlyRate = hourlyRate;
            _hoursWorked = hoursWorked;
        }

        public override decimal CalculateSalary()
        {
            return _hourlyRate * _hoursWorked;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<IPayable> employees = new List<IPayable>
            {
                new FullTimeEmployee("Анна", 50000),
                new PartTimeEmployee("Олег", 500, 80),
                new FullTimeEmployee("Мария", 60000)
            };

            foreach (var emp in employees)
            {
                Console.WriteLine(emp.GetPayInfo());
            }

            Console.ReadKey();
        }
    }
}
