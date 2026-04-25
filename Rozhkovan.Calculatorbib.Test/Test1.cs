using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rozhkovan.Calculatorbib;
using System;

namespace Rozhkovan.Calculatorbib.Test
{
    [TestClass]
    public class CalculatorTests
    {
        private Calculator _calc;

        [TestInitialize]
        public void Init()
        {
            _calc = new Calculator();
        }

        [TestMethod]
        public void Test_SimpleAddition()
        {
            Assert.AreEqual(5, _calc.Calculate("2+3"));
        }

        [TestMethod]
        public void Test_SimpleSubtraction()
        {
            Assert.AreEqual(1, _calc.Calculate("5-4"));
        }

        [TestMethod]
        public void Test_SimpleMultiplication()
        {
            Assert.AreEqual(15, _calc.Calculate("3*5"));
        }

        [TestMethod]
        public void Test_SimpleDivision()
        {
            Assert.AreEqual(4, _calc.Calculate("20/5"));
        }

        [TestMethod]
        public void Test_Exponentiation()
        {
            Assert.AreEqual(81, _calc.Calculate("3^4"));
        }

        [TestMethod]
        public void Test_Parentheses()
        {
            Assert.AreEqual(20, _calc.Calculate("(2+3)*4"));
        }

        [TestMethod]
        public void Test_ComplexExpression()
        {
            double expected = 3.00012207;
            double actual = _calc.Calculate("3+4*2/(1-5)^2^3");
            Assert.IsTrue(Math.Abs(expected - actual) < 0.0001, $"Ожидалось {expected}, но получено {actual}");
        }

        [TestMethod]
        public void Test_DivideByZero()
        {
            try
            {
                _calc.Calculate("5/0");
                Assert.Fail("Ожидалось исключение DivideByZeroException, но оно не было выброшено.");
            }
            catch (DivideByZeroException)
            {
                // Тест успешно пройден
            }
            catch (Exception ex)
            {
                Assert.Fail($"Ожидалось DivideByZeroException, но выброшено другое исключение: {ex.GetType()}");
            }
        }

        [TestMethod]
        public void Test_UnmatchedParentheses()
        {
            try
            {
                _calc.Calculate("(2+3");
                Assert.Fail("Ожидалось исключение SyntaxErrorException, но оно не было выброшено.");
            }
            catch (Exception)
            {
                // Предполагается, что будет выброшено исключение, примерное для ошибки синтаксиса
            }
        }

        [TestMethod]
        public void Test_EmptyExpression()
        {
            try
            {
                _calc.Calculate("");
                Assert.Fail("Ожидалось исключение ArgumentException на пустую строку, но оно не было выброшено.");
            }
            catch (ArgumentException)
            {
                // Успешно
            }
            catch (Exception ex)
            {
                Assert.Fail($"Ожидалось ArgumentException, но выброшено другое исключение: {ex.GetType()}");
            }
        }
    }
}