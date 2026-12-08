using Tyuiu.SviridkinGV.Sprint2.Task5.V9.Lib;

namespace Tyuiu.SviridkinGV.Sprint2.Task5.V9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #2 | Выполнил: Свиридкин Г. В. | СМАРТб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Оператор switch                                                   *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #9                                                              *");
            Console.WriteLine("* Выполнил: Свиридкин Глеб Владимирович | СМАРТб-26-1                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дата некоторого дня характеризуется двумя натуральными числами: m      *");
            Console.WriteLine("* (порядковый номер месяца) и n (число). По заданным n и m определить     *");
            Console.WriteLine("* дату следующего дня (принять, что n и m не характеризуют 31 декабря).   *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите порядковый номер месяца (m): ");
            int m = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите число (n): ");
            int n = Convert.ToInt32(Console.ReadLine());

            DataService ds = new DataService();
            string res;

            if ((m < 1 || m > 12) || (n < 1 || n > 31) || (m == 12 && n == 31))
            {
                res = "Введено неверное значение!";
            }
            else
            {
                res = "Дата следующего дня: " + ds.FindDateOfNextDay(m, n);
            }

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(res);

            Console.ReadKey();
        }
    }
}