using System;

public class Rational : IEquatable<Rational>
{
    public int Numerator { get; private set; }
    public int Denominator { get; private set; }

    public Rational(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю");

        Numerator = numerator;
        Denominator = denominator;

        Reduce();
    }

    private void Reduce()
    {
        int a = Math.Abs(Numerator);
        int b = Math.Abs(Denominator);

        while (b != 0)
        {
            int t = b;
            b = a % b;
            a = t;
        }

        int gcd = a == 0 ? 1 : a;

        Numerator /= gcd;
        Denominator /= gcd;

        if (Denominator < 0)
        {
            Numerator = -Numerator;
            Denominator = -Denominator;
        }
    }

    public static Rational operator +(Rational a, Rational b)
    {
        return new Rational(
            a.Numerator * b.Denominator + b.Numerator * a.Denominator,
            a.Denominator * b.Denominator);
    }

    public static Rational operator -(Rational a, Rational b)
    {
        return new Rational(
            a.Numerator * b.Denominator - b.Numerator * a.Denominator,
            a.Denominator * b.Denominator);
    }

    public static Rational operator *(Rational a, Rational b)
    {
        return new Rational(
            a.Numerator * b.Numerator,
            a.Denominator * b.Denominator);
    }

    public static Rational operator /(Rational a, Rational b)
    {
        return new Rational(
            a.Numerator * b.Denominator,
            a.Denominator * b.Numerator);
    }

    public static Rational operator %(Rational a, Rational b)
    {
        int quotient = (int)(a.ToDouble() / b.ToDouble());

        return a - new Rational(quotient, 1) * b;
    }

    public static Rational operator ++(Rational a)
    {
        return a + new Rational(1, 1);
    }

    public static Rational operator --(Rational a)
    {
        return a - new Rational(1, 1);
    }

    public static bool operator ==(Rational a, Rational b)
    {
        if (ReferenceEquals(a, b))
            return true;

        if (a is null || b is null)
            return false;

        return a.Numerator == b.Numerator &&
               a.Denominator == b.Denominator;
    }

    public static bool operator !=(Rational a, Rational b)
    {
        return !(a == b);
    }

    public static bool operator <(Rational a, Rational b)
    {
        return a.ToDouble() < b.ToDouble();
    }

    public static bool operator >(Rational a, Rational b)
    {
        return a.ToDouble() > b.ToDouble();
    }

    public static bool operator <=(Rational a, Rational b)
    {
        return a < b || a == b;
    }

    public static bool operator >=(Rational a, Rational b)
    {
        return a > b || a == b;
    }

    public static implicit operator Rational(int value)
    {
        return new Rational(value, 1);
    }

    public static explicit operator int(Rational value)
    {
        return (int)value.ToDouble();
    }

    public static implicit operator Rational(float value)
    {
        return new Rational((int)(value * 10000), 10000);
    }

    public static explicit operator float(Rational value)
    {
        return (float)value.ToDouble();
    }

    public double ToDouble()
    {
        return (double)Numerator / Denominator;
    }

    public bool Equals(Rational other)
    {
        return this == other;
    }

    public override bool Equals(object obj)
    {
        return obj is Rational r && Equals(r);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Numerator, Denominator);
    }

    public override string ToString()
    {
        return Numerator + "/" + Denominator;
    }
}

class Program
{
    static void Main()
    {
        Rational a = new Rational(1, 2);
        Rational b = new Rational(1, 3);

        Console.WriteLine("Сложение: " + (a + b));
        Console.WriteLine("Вычитание: " + (a - b));
        Console.WriteLine("Умножение: " + (a * b));
        Console.WriteLine("Деление: " + (a / b));
        Console.WriteLine("Остаток: " + (a % b));

        Console.WriteLine("Сравнение: " + (a > b));

        Console.WriteLine("Увеличение: " + (++a));

        float x = (float)b;
        int y = (int)a;

        Console.WriteLine("Float: " + x);
        Console.WriteLine("Int: " + y);

        Console.ReadKey();
    }
}
