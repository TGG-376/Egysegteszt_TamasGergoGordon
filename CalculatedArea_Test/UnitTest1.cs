using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Egysegteszt_TamasGergoGordon;

namespace CalculatedArea_Test
{
    [TestClass]
    public class RectangleAreaTests
    {
        [TestMethod]
        public void Calculate_AreEqual()
        {
            int expected = 50;

            double actual = Rectangle.CalculateArea(5,10);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Calculate_AreEqual_Zero1()
        {
            int expected = 0;

            double actual = Rectangle.CalculateArea(0, 10);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Calculate_AreEqual_Zero2()
        {
            int expected = 0;

            double actual = Rectangle.CalculateArea(10, 0);
            Assert.AreEqual(expected, actual);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Calculate_ExpectedException1()
        {
            

            double actual = Rectangle.CalculateArea(-5, 10);
            
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Calculate_ExpectedException2()
        {
            

            double actual = Rectangle.CalculateArea(10, -5);

        }

        [TestMethod]
       
        public void Calculate_AreEqual_BIGnumber()
        {
            long expected = 2000000000000;
            

            double actual = Rectangle.CalculateArea(1000000, 2000000);
            Assert.AreEqual(expected, actual);

        }

        [TestMethod]

        public void Calculate_AreEqual_Double()
        {
            double expected = 36.9;


            double actual = Rectangle.CalculateArea(4.5, 8.2);
            Assert.AreEqual(expected, actual);

        }


    }
}
