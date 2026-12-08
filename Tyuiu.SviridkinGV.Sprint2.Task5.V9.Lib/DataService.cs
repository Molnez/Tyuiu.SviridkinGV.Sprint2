using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SviridkinGV.Sprint2.Task5.V9.Lib
{
    public class DataService : ISprint2Task5V9
    {
        public string FindDateOfNextDay(int m, int n)
        {
            if (m == 12 && n == 31)
            {
                throw new ArgumentException("Дата не должна быть 31 декабря.");
            }

            int daysInMonth;

            switch (m)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    daysInMonth = 31;
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    daysInMonth = 30;
                    break;
                case 2:
                    daysInMonth = 28;
                    break;
                default:
                    throw new ArgumentException($"Месяц должен быть от 1 до 12. Значение {m}");
            }

            if (n < 1 || n > daysInMonth)
            {
                throw new ArgumentException($"Некорректный день {n} для месяца {m}.");
            }

            int nextDay;
            int nextMonth;

            if (n < daysInMonth)
            {
                nextDay = n + 1;
                nextMonth = m;
            }
            else
            {
                nextDay = 1;
                nextMonth = m + 1;
            }

            return $"{nextDay:D2}.{nextMonth:D2}";
        }
    }
}
