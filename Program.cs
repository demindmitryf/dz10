using System;

public class Complex : IEquatable<Complex>
{
    public double Real { get; private set; }
    public double Imaginary { get; private set; }

    public Complex(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public static Complex operator +(Complex a, Complex b)
    {
        return new Complex(
            a.Real + b.Real,
            a.Imaginary + b.Imaginary);
    }

    public static Complex operator -(Complex a, Complex b)
    {
        return new Complex(
            a.Real - b.Real,
            a.Imaginary - b.Imaginary);
    }

    public static Complex operator *(Complex a, Complex b)
    {
        return new Complex(
            a.Real * b.Real - a.Imaginary * b.Imaginary,
            a.Real * b.Imaginary + a.Imaginary * b.Real);
    }

    public static bool operator ==(Complex a, Complex b)
    {
        if (ReferenceEquals(a, b))
            return true;

        if (a is null || b is null)
            return false;

        return a.Real == b.Real &&
               a.Imaginary == b.Imaginary;
    }

    public static bool operator !=(Complex a, Complex b)
    {
        return !(a == b);
    }

    public bool Equals(Complex other)
    {
        return this == other;
    }

    public override bool Equals(object obj)
    {
        return obj is Complex c && Equals(c);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Real, Imaginary);
    }

    public override string ToString()
    {
        if (Imaginary < 0)
            return Real + " - " + Math.Abs(Imaginary) + "i";

        return Real + " + " + Imaginary + "i";
    }
}

class Program
{
    static void Main()
    {
        Complex a = new Complex(2, 3);
        Complex b = new Complex(4, -1);

        Console.WriteLine("Сложение: " + (a + b));
        Console.WriteLine("Вычитание: " + (a - b));
        Console.WriteLine("Умножение: " + (a * b));

        Console.WriteLine("Равенство: " + (a == b));

        Console.ReadKey();
    }
}
