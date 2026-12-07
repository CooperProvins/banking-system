using System;
namespace BankingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            
        }
    }

    class Bank
    {
        private string name;
        private HashSet<User> Users;

        public Bank(string name)
        {
            this.name = name;
            Users = new HashSet<User>();
        }
    }

    class User
    {
        private string name;
        private string pin;
        private CheckingAccount checking = null;
        private SavingsAccount savings = null;

        public User(string name, string pin)
        {
            this.name = name;
            this.pin = pin;
        }

        public void addChecking()
        {
            checking = new CheckingAccount();
        }

        public void addSavings()
        {
            savings = new SavingsAccount();
        }

        public CheckingAccount getChecking()
        {
            
            return checking;
        }

        public SavingsAccount getSavings()
        {
            return savings;
        }
    }

    abstract class BankAccount
    {
        protected decimal balance = 0m;
        
        protected abstract void withdraw(decimal amount);

        public void deposit(decimal amount)
        {
            balance += amount;
        }

        public void transfer(BankAccount other, decimal amount)
        {
            try
            {
                this.withdraw(amount);
                other.deposit(amount);
            }
            catch (bankingError ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    class CheckingAccount : BankAccount
    {
        private decimal overdraftFee = 0m;

        public override string ToString()
        {
            return $"Checking Account - Balance: ${balance:F2}";
        }

        protected override void withdraw(decimal amount)
        {
            balance -= amount;
            if (balance < 0)
            {
                balance -= overdraftFee;
                Console.WriteLine($"Your checking account has a negative balance of ${balance:F2}, after being charged with an overdraft fee of ${overdraftFee:F2}.");
            }
        }
    }
    class SavingsAccount : BankAccount
    {
        protected override void withdraw(decimal amount)
        {
            if (balance < amount)
            {
                throw new bankingError("Your savings account cannot withdraw an amount more than the balance.");
            }
            balance -= amount;
        }
        public override string ToString()
        {
            return $"Savings Account - Balance: ${balance:F2}";
        }
    }

    class bankingError : Exception
    {
        public bankingError(string message):base(message)
        {
        }
    }
}