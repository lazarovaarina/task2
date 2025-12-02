using System;
class Complex
{
    private double real;
    private double imaginary;

    public Complex(double real = 0, double imaginary = 0)
    {
        this.real = real;
        this.imaginary = imaginary;
    }

    public static Complex Add(Complex a, Complex b)
    {
        return new Complex(a.real + b.real, a.imaginary + b.imaginary);
    }

    public static Complex Subtract(Complex a, Complex b)
    {
        return new Complex(a.real - b.real, a.imaginary - b.imaginary);
    }

    public static Complex Multiply(Complex a, Complex b)
    {
        return new Complex(
            a.real * b.real - a.imaginary * b.imaginary,
            a.real * b.imaginary + a.imaginary * b.real
        );
    }

    public static Complex Divide(Complex a, Complex b)
    {
        double denominator = b.real * b.real + b.imaginary * b.imaginary;
        return new Complex(
            (a.real * b.real + a.imaginary * b.imaginary) / denominator,
            (a.imaginary * b.real - a.real * b.imaginary) / denominator
        );
    }

    public double GetMagnitude()
    {
        return Math.Sqrt(real * real + imaginary * imaginary);
    }

    public double GetArgument()
    {
        return Math.Atan2(imaginary, real);
    }

    public double GetRealPart()
    {
        return real;
    }

    public double GetImaginaryPart()
    {
        return imaginary;
    }

    public void SetRealPart(double value)
    {
        real = value;
    }

    public void SetImaginaryPart(double value)
    {
        imaginary = value;
    }

    public void Print()
    {
        Console.WriteLine($"{real} + {imaginary}i");
    }
}

class Program
{
    static void Main()
    {
        Complex current = new Complex();

        while (true)
        {
            Console.WriteLine("\nТекущее число: ");
            current.Print();
            Console.WriteLine("Меню:");
            Console.WriteLine("N - новое число");
            Console.WriteLine("+ - сложение");
            Console.WriteLine("- - вычитание");
            Console.WriteLine("* - умножение");
            Console.WriteLine("/ - деление");
            Console.WriteLine("M - модуль");
            Console.WriteLine("A - аргумент");
            Console.WriteLine("R - вещественная часть");
            Console.WriteLine("I - мнимая часть");
            Console.WriteLine("Q - выход");
            Console.Write("Выберите команду: ");

            char choice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            switch (char.ToUpper(choice))
            {
                case 'N':
                    Console.Write("Введите вещественную часть: ");
                    double real = double.Parse(Console.ReadLine());
                    Console.Write("Введите мнимую часть: ");
                    double imaginary = double.Parse(Console.ReadLine());
                    current = new Complex(real, imaginary);
                    break;

                case '+':
                    Console.Write("Введите вещественную часть второго числа: ");
                    double r2 = double.Parse(Console.ReadLine());
                    Console.Write("Введите мнимую часть второго числа: ");
                    double i2 = double.Parse(Console.ReadLine());
                    Complex b = new Complex(r2, i2);
                    current = Complex.Add(current, b);
                    break;

                case '-':
                    Console.Write("Введите вещественную часть второго числа: ");
                    double r3 = double.Parse(Console.ReadLine());
                    Console.Write("Введите мнимую часть второго числа: ");
                    double i3 = double.Parse(Console.ReadLine());
                    Complex c = new Complex(r3, i3);
                    current = Complex.Subtract(current, c);
                    break;

                case '*':
                    Console.Write("Введите вещественную часть второго числа: ");
                    double r4 = double.Parse(Console.ReadLine());
                    Console.Write("Введите мнимую часть второго числа: ");
                    double i4 = double.Parse(Console.ReadLine());
                    Complex d = new Complex(r4, i4);
                    current = Complex.Multiply(current, d);
                    break;

                case '/':
                    Console.Write("Введите вещественную часть второго числа: ");
                    double r5 = double.Parse(Console.ReadLine());
                    Console.Write("Введите мнимую часть второго числа: ");
                    double i5 = double.Parse(Console.ReadLine());
                    Complex e = new Complex(r5, i5);
                    current = Complex.Divide(current, e);
                    break;

                case 'M':
                    Console.WriteLine($"Модуль: {current.GetMagnitude()}");
                    break;

                case 'A':
                    Console.WriteLine($"Аргумент: {current.GetArgument()}");
                    break;

                case 'R':
                    Console.WriteLine($"Вещественная часть: {current.GetRealPart()}");
                    break;

                case 'I':
                    Console.WriteLine($"Мнимая часть: {current.GetImaginaryPart()}");
                    break;

                case 'Q':
                    return;

                default:
                    Console.WriteLine("неизвестная команда");
                    break;
            }
        }
    }
}