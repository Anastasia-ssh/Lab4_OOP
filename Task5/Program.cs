using System;
using System.Collections.Generic;

namespace Task5
{

// задание 1
    class BankAccount
    {
        private decimal _balance;
        private string _accountNumber;
        private string _ownerName;

        public string AccountNumber
        {
            get { return _accountNumber; }
        }

        public string OwnerName
        {
            get { return _ownerName; }
        }

        public decimal Balance
        {
            get { return _balance; }
            private set { _balance = value; }
        }

        public BankAccount(string accountNumber, string ownerName)
        {
            _accountNumber = accountNumber;
            _ownerName = ownerName;
            _balance = 0;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма пополнения должна быть больше нуля");
            }
            _balance += amount;
            Console.WriteLine($"Пополнение {amount} Баланс: {_balance}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма снятия должна быть больше нуля");
            }
            if (amount > _balance)
            {
                throw new InvalidOperationException("Недостаточно средств на счёте");
            }
            _balance -= amount;
            Console.WriteLine($"Снято {amount} Баланс: {_balance}");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Счёт {_accountNumber}, владелец: {_ownerName}, баланс: {_balance}");
        }
    }


    //задание 4

    public interface IPayable
    {
        decimal CalculateSalary();
        string GetPayInfo();
    }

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

    class FullTimeEmployee : Employee
    {
        private decimal _monthlySalary;

        public FullTimeEmployee(string name, decimal monthlySalary) : base(name)
        {
            if (monthlySalary < 0)
            {
                throw new ArgumentException("Месячная зарплата не может быть отрицательной.");
            }
            _monthlySalary = monthlySalary;
        }

        public override decimal CalculateSalary()
        {
            return _monthlySalary;
        }
    }

    class PartTimeEmployee : Employee
    {
        private decimal _hourlyRate;
        private int _hoursWorked;

        public PartTimeEmployee(string name, decimal hourlyRate, int hoursWorked)
            : base(name)
        {
            if (hourlyRate < 0)
            {
                throw new ArgumentException("Почасовая ставка не может быть отрицательной.");
            }
            if (hoursWorked < 0)
            {
                throw new ArgumentException("Количество часов не может быть отрицательным.");
            }
            if (hoursWorked > 300)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(hoursWorked),
                    "Количество часов не может превышать 300 в месяц.");
            }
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
            //задание 1 
            Console.WriteLine("ЗАДАНИЕ 1");
            try
            {
                var account = new BankAccount("12345", "Иван Петров");
                account.Deposit(1000);
                account.Withdraw(300);
                account.DisplayInfo();

                Console.WriteLine("\nПопытка снять 5000: ");
                account.Withdraw(5000);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка аргумента: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ошибка операции: {ex.Message}");
            }

            //задание 4 
            Console.WriteLine("\nЗАДАНИЕ 4");
            try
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
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка диапазона: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка аргумента: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}