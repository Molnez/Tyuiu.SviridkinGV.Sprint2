using Tyuiu.SviridkinGV.Sprint2.Task6.V11.Lib;

namespace Tyuiu.SviridkinGV.Sprint2.Task6.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfNextDay()
        {
            DataService ds = new DataService();

            Assert.AreEqual("02.01.2023", ds.FindDateOfNextDay(2023, 1, 1));
            Assert.AreEqual("01.03.2023", ds.FindDateOfNextDay(2023, 2, 28));
            Assert.AreEqual("01.05.2023", ds.FindDateOfNextDay(2023, 4, 30));
            Assert.AreEqual("16.08.2023", ds.FindDateOfNextDay(2023, 8, 15));
            Assert.AreEqual("01.01.2024", ds.FindDateOfNextDay(2023, 12, 31));
        }

        [TestMethod]
        public void InvalidMonthLessThan1()
        {
            DataService ds = new DataService();
            try
            {
                ds.FindDateOfNextDay(2023, -1, 10);
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {
            }
        }

        [TestMethod]
        public void InvalidMonthGreaterThan12()
        {
            DataService ds = new DataService();
            try
            {
                ds.FindDateOfNextDay(2023, 13, 10);
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {
            }
        }

        [TestMethod]
        public void InvalidDayForFebruary()
        {
            DataService ds = new DataService();
            try
            {
                ds.FindDateOfNextDay(2023, 2, 29);
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {
            }
        }
    }
}