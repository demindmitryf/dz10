using System;
using System.Collections;

namespace BankWork
{
    public enum AccountType
    {
        Текущий,
        Сберегательный
    }

    public class BankAccount
    {
        private static int counter = 0;

        public int Number { get; private set; }
        public decimal Balance { get; private set; }
        public AccountType Type { get; private set; }

        internal BankAccount()
        {
            Number = ++counter;
            Balance = 0;
            Type = AccountType.Текущий;
        }

        internal BankAccount(decimal balance, AccountType type)
        {
            Number = ++counter;
            Balance = balance;
            Type = type;
        }

        public void PutMoney(decimal sum)
        {
            if (sum > 0)
                Balance += sum;
        }

        public void TakeMoney(decimal sum)
        {
            if (sum > 0 && sum <= Balance)
                Balance -= sum;
        }

        public void ShowData()
        {
            Console.WriteLine("Номер: " + Number);
            Console.WriteLine("Тип: " + Type);
            Console.WriteLine("Баланс: " + Balance);
        }
    }

    public class BankAccountFactory
    {
        private Hashtable accounts = new Hashtable();

        public int CreateAccount()
        {
            BankAccount account = new BankAccount();
            accounts.Add(account.Number, account);
            return account.Number;
        }

        public int CreateAccount(decimal balance, AccountType type)
        {
            BankAccount account = new BankAccount(balance, type);
            accounts.Add(account.Number, account);
            return account.Number;
        }

        public void CloseAccount(int number)
        {
            if (accounts.ContainsKey(number))
            {
                accounts.Remove(number);
                Console.WriteLine("Счет закрыт");
            }
            else
            {
                Console.WriteLine("Счет не найден");
            }
        }

        public BankAccount GetAccount(int number)
        {
            return accounts[number] as BankAccount;
        }
    }

    class Program
    {
        static void Main()
        {
            BankAccountFactory factory = new BankAccountFactory();

            int first = factory.CreateAccount();
            int second = factory.CreateAccount(5000, AccountType.Сберегательный);

            factory.GetAccount(first).PutMoney(1000);

            factory.GetAccount(first).ShowData();
            factory.GetAccount(second).ShowData();

            factory.CloseAccount(first);

            Console.ReadKey();
        }
    }
}

