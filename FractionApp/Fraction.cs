using System;

namespace FractionApp
{
    /// <summary>
    /// Клас для роботи з числовими дробами
    /// </summary>
    public class Fraction
    {
        // Властивості класу
        public int Numerator { get; set; }      // Чисельник
        public int Denominator { get; set; }    // Знаменник

        // Конструктор за замовчуванням
        public Fraction()
        {
            Numerator = 0;
            Denominator = 1;
        }

        // Конструктор з параметрами
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменник не може дорівнювати нулю");
            }
            Numerator = numerator;
            Denominator = denominator;
        }

        // Конструктор копіювання
        public Fraction(Fraction other)
        {
            Numerator = other.Numerator;
            Denominator = other.Denominator;
        }

        // Додавання двох дробів
        // a/b + c/d = (a*d + b*c) / (b*d)
        public Fraction Add(Fraction other)
        {
            int newNumerator = this.Numerator * other.Denominator + this.Denominator * other.Numerator;
            int newDenominator = this.Denominator * other.Denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        // Віднімання двох дробів
        // a/b - c/d = (a*d - b*c) / (b*d)
        public Fraction Subtract(Fraction other)
        {
            int newNumerator = this.Numerator * other.Denominator - this.Denominator * other.Numerator;
            int newDenominator = this.Denominator * other.Denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        // Множення двох дробів
        // a/b * c/d = (a*c) / (b*d)
        public Fraction Multiply(Fraction other)
        {
            int newNumerator = this.Numerator * other.Numerator;
            int newDenominator = this.Denominator * other.Denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        // Ділення двох дробів
        // a/b : c/d = (a*d) / (b*c)
        public Fraction Divide(Fraction other)
        {
            if (other.Numerator == 0)
            {
                throw new DivideByZeroException("Не можна ділити на нуль");
            }
            int newNumerator = this.Numerator * other.Denominator;
            int newDenominator = this.Denominator * other.Numerator;
            return new Fraction(newNumerator, newDenominator);
        }

        // Множення дробу на ціле число
        // a/b * n = (a*n) / b
        public Fraction MultiplyByInteger(int number)
        {
            int newNumerator = this.Numerator * number;
            return new Fraction(newNumerator, this.Denominator);
        }

        // Додавання до дробу цілого числа
        // a/b + n = (a + b*n) / b
        public Fraction AddInteger(int number)
        {
            int newNumerator = this.Numerator + this.Denominator * number;
            return new Fraction(newNumerator, this.Denominator);
        }

        // Перевизначення методу Equals для порівняння дробів
        // Два дроби рівні, якщо a/b = c/d, тобто a*d = b*c
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Fraction))
            {
                return false;
            }

            Fraction other = (Fraction)obj;

            // Порівнюємо дроби через cross-multiplication
            // a/b = c/d <=> a*d = b*c
            return this.Numerator * other.Denominator == this.Denominator * other.Numerator;
        }

        // Перевизначення GetHashCode (обов'язково при перевизначенні Equals)
        public override int GetHashCode()
        {
            return Numerator.GetHashCode() ^ Denominator.GetHashCode();
        }

        // Перевизначення ToString для виведення дробу
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }
}