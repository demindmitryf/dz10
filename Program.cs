using System;

public enum AccountType
{
    Текущий,
    Сберегательный
}

public class BankAccount : IEquatable<BankAccount>
{
    private static int counter = 0;

    public int Number { get; private set; }
    public decimal Balance { get; private set; }
    public AccountType Type { get; private set; }

    public BankAccount(decimal balance, AccountType type)
    {
        Number = ++counter;
        Balance = balance;
        Type = type;
    }

    public static bool operator ==(BankAccount a, BankAccount b)
    {
        if (ReferenceEquals(a, b))
            return true;

        if (a is null || b is null)
            return false;

        return a.Number == b.Number &&
               a.Balance == b.Balance &&
               a.Type == b.Type;
    }

    public static bool operator !=(BankAccount a, BankAccount b)
    {
        return !(a == b);
    }

    public bool Equals(BankAccount other)
    {
        return this == other;
    }

    public override bool Equals(object obj)
    {
        return obj is BankAccount account && Equals(account);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Number, Balance, Type);
    }

    public override string ToString()
    {
        return "Номер: " + Number +
               ", тип: " + Type +
               ", баланс: " + Balance;
    }
}

class Program
{
    static void Main()
    {
        BankAccount a = new BankAccount(1000, AccountType.Текущий);
        BankAccount b = new BankAccount(1000, AccountType.Текущий);

        Console.WriteLine(a);
        Console.WriteLine(b);

        Console.WriteLine("Равны: " + (a == b));
        Console.WriteLine("Equals: " + a.Equals(b));

        Console.ReadKey();
    }
}
