using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using FactorialCalc;

namespace FactorialCalcAndTest
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestPositiveNumber()
        {
            Assert.AreEqual(120, FactorialCalculator.CalculateFactorial(5));
        }
        [TestMethod]
        public void TestZero()
        {
            Assert.AreEqual(1, FactorialCalculator.CalculateFactorial(0));
        }
        [TestMethod]
        public void TestOne()
        {
            Assert.AreEqual(1, FactorialCalculator.CalculateFactorial(1));
        }
        [TestMethod]
        public void TestSmallNumber()
        {
            Assert.AreEqual(6, FactorialCalculator.CalculateFactorial(3));
        }
        [TestMethod]
        public void TestLargerNumber()
        {
            Assert.AreEqual(3628800, FactorialCalculator.CalculateFactorial(10));
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestNegativeNumber()
        {
            FactorialCalculator.CalculateFactorial(-1);
        }
        [TestMethod]
        public void TestTwo()
        {
            Assert.AreEqual(2, FactorialCalculator.CalculateFactorial(2));
        }
        [TestMethod]
        public void TestFour()
        {
            Assert.AreEqual(24, FactorialCalculator.CalculateFactorial(4));
        }
    }
}
