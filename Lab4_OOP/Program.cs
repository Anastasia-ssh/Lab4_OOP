using System;

namespace Task1
{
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
                Console.WriteLine("Ошибка, сумма пополнения должна быть больше нуля.");
                return;
            }
            _balance += amount;
            Console.WriteLine($"Пополнение {amount} Баланс: {_balance}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка, сумма снятия должна быть больше нуля.");
                return;
            }
            if (amount > _balance)
            {
                Console.WriteLine("Ошибка, недостаточно средств на счёте.");
                return;
            }
            _balance -= amount;
            Console.WriteLine($"Снято {amount} баланс: {_balance}");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Счёт {_accountNumber}, владелец: {_ownerName}, баланс: {_balance}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var account = new BankAccount("12345", "Иван Петров");
            account.Deposit(1000);
            account.Withdraw(300);
            account.DisplayInfo();

            Console.ReadKey();
        }
    }
}
