using Tyuiu.SviridkinGV.Sprint2.Task5.V9.Lib;

namespace Tyuiu.SviridkinGV.Sprint2.Task5.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfNextDay()
        {
            DataService ds = new DataService();

            Assert.AreEqual("02.01", ds.FindDateOfNextDay(1, 1));
            Assert.AreEqual("01.03", ds.FindDateOfNextDay(2, 28));
            Assert.AreEqual("01.05", ds.FindDateOfNextDay(4, 30));
            Assert.AreEqual("16.08", ds.FindDateOfNextDay(8, 15));
            Assert.AreEqual("31.12", ds.FindDateOfNextDay(12, 30));
        }

        [TestMethod]
        public void InvalidMonthLessThan1()
        {
            DataService ds = new DataService();
            try
            {
                ds.FindDateOfNextDay(-1, 10);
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
                ds.FindDateOfNextDay(13, 10);
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {
            }
        }

        [TestMethod]
        public void InvalidDecember31()
        {
            DataService ds = new DataService();
            try
            {
                ds.FindDateOfNextDay(12, 31);
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {
            }
        }
    }
}