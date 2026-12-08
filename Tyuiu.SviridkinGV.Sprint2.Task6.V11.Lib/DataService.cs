using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SviridkinGV.Sprint2.Task6.V11.Lib
{
    public class DataService : ISprint2Task6V11
    {
        public string FindDateOfNextDay(int g, int m, int n)
        {
            if (g < 1)
            {
                throw new ArgumentException($"Год должен быть натуральным числом. Значение {g}");
            }

            int daysInMonth = m switch
            {
                1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
                4 or 6 or 9 or 11 => 30,
                2 => 28,
                _ => throw new ArgumentException($"Месяц должен быть от 1 до 12. Значение {m}")
            };

            if (n < 1 || n > daysInMonth)
            {
                throw new ArgumentException($"Некорректный день {n} для месяца {m}.");
            }

            int nextDay;
            int nextMonth;
            int nextYear;

            if (n < daysInMonth)
            {
                nextDay = n + 1;
                nextMonth = m;
                nextYear = g;
            }
            else if (m < 12)
            {
                nextDay = 1;
                nextMonth = m + 1;
                nextYear = g;
            }
            else
            {
                nextDay = 1;
                nextMonth = 1;
                nextYear = g + 1;
            }

            return $"{nextDay:D2}.{nextMonth:D2}.{nextYear}";
        }
    }
}