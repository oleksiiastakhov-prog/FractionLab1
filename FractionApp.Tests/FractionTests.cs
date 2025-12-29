using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FractionApp;

namespace FractionApp.Tests
{
    [TestClass]
    public class FractionTests
    {
        // Тест 1: Додавання двох простих дробів
        [TestMethod]
        public void Add_TwoSimpleFractions_ReturnsCorrectSum()
        {
            // Arrange - підготовка даних
            Fraction fraction1 = new Fraction(1, 2); // 1/2
            Fraction fraction2 = new Fraction(1, 3); // 1/3

            // Act - виконання дії
            Fraction result = fraction1.Add(fraction2);

            // Assert - перевірка результату
            Fraction expected = new Fraction(5, 6); // 1/2 + 1/3 = 5/6
            Assert.AreEqual(expected.Numerator, result.Numerator);
            Assert.AreEqual(expected.Denominator, result.Denominator);
        }

        // Тест 2: Віднімання двох дробів
        [TestMethod]
        public void Subtract_TwoFractions_ReturnsCorrectDifference()
        {
            // Arrange
            Fraction fraction1 = new Fraction(3, 4); // 3/4
            Fraction fraction2 = new Fraction(1, 4); // 1/4

            // Act
            Fraction result = fraction1.Subtract(fraction2);

            // Assert
            Fraction expected = new Fraction(2, 4); // 3/4 - 1/4 = 2/4
            Assert.AreEqual(expected.Numerator, result.Numerator);
            Assert.AreEqual(expected.Denominator, result.Denominator);
        }

        // Тест 3: Множення двох дробів
        [TestMethod]
        public void Multiply_TwoFractions_ReturnsCorrectProduct()
        {
            // Arrange
            Fraction fraction1 = new Fraction(2, 3); // 2/3
            Fraction fraction2 = new Fraction(3, 4); // 3/4

            // Act
            Fraction result = fraction1.Multiply(fraction2);

            // Assert
            Fraction expected = new Fraction(6, 12); // 2/3 * 3/4 = 6/12
            Assert.AreEqual(expected.Numerator, result.Numerator);
            Assert.AreEqual(expected.Denominator, result.Denominator);
        }

        // Тест 4: Ділення двох дробів
        [TestMethod]
        public void Divide_TwoFractions_ReturnsCorrectQuotient()
        {
            // Arrange
            Fraction fraction1 = new Fraction(1, 2); // 1/2
            Fraction fraction2 = new Fraction(1, 3); // 1/3

            // Act
            Fraction result = fraction1.Divide(fraction2);

            // Assert
            Fraction expected = new Fraction(3, 2); // 1/2 : 1/3 = 3/2
            Assert.AreEqual(expected.Numerator, result.Numerator);
            Assert.AreEqual(expected.Denominator, result.Denominator);
        }

        // Тест 5: Ділення на нуль має викликати виняток
        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Divide_ByZero_ThrowsException()
        {
            // Arrange
            Fraction fraction1 = new Fraction(1, 2);
            Fraction fraction2 = new Fraction(0, 1); // 0/1

            // Act
            Fraction result = fraction1.Divide(fraction2);

            // Assert - очікується виняток
        }

        // Тест 6: Порівняння двох рівних дробів
        [TestMethod]
        public void Equals_TwoEqualFractions_ReturnsTrue()
        {
            // Arrange
            Fraction fraction1 = new Fraction(1, 2);
            Fraction fraction2 = new Fraction(2, 4); // 2/4 = 1/2

            // Act
            bool result = fraction1.Equals(fraction2);

            // Assert
            Assert.IsTrue(result);
        }

        // Тест 7: Множення дробу на ціле число
        [TestMethod]
        public void MultiplyByInteger_MultiplyFractionBy3_ReturnsCorrectProduct()
        {
            // Arrange
            Fraction fraction = new Fraction(2, 5); // 2/5
            int number = 3;

            // Act
            Fraction result = fraction.MultiplyByInteger(number);

            // Assert
            Fraction expected = new Fraction(6, 5); // 2/5 * 3 = 6/5
            Assert.AreEqual(expected.Numerator, result.Numerator);
            Assert.AreEqual(expected.Denominator, result.Denominator);
        }

        // Тест 8: Додавання цілого числа до дробу
        [TestMethod]
        public void AddInteger_Add2ToFraction_ReturnsCorrectSum()
        {
            // Arrange
            Fraction fraction = new Fraction(1, 4); // 1/4
            int number = 2;

            // Act
            Fraction result = fraction.AddInteger(number);

            // Assert
            Fraction expected = new Fraction(9, 4); // 1/4 + 2 = 9/4
            Assert.AreEqual(expected.Numerator, result.Numerator);
            Assert.AreEqual(expected.Denominator, result.Denominator);
        }
    }
}