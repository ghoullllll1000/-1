using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Рахматуллина
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("0 задание");
            // 0 work
            Console.WriteLine("Hello, World!");
            Console.WriteLine("");
            // 1 work
            Console.WriteLine("1 задание");
            int a;
            int b;
            a = int.Parse(Console.ReadLine());
            b = int.Parse(Console.ReadLine());
            Console.WriteLine($"сумма {a + b}");
            Console.WriteLine($"разность {a - b}");
            Console.WriteLine($"произведение {a * b}");
            if (b != 0)
            {
                Console.WriteLine($"частное {a / b}");
            }
            Console.WriteLine("");
            Console.WriteLine("3 задание");
            Console.WriteLine("Введите возраст ребенка:");
            int w;
            w = int.Parse(Console.ReadLine());
            if (w < 12)
            {
                Console.WriteLine("Ребенок");
            }

            else if (12 <= w && w <= 17)
            {
                Console.WriteLine("Подросток");
            }

            else
            {
                Console.WriteLine("Взрослый");
            }
            Console.WriteLine("");
            Console.WriteLine("3 задание");
            Console.WriteLine("Введите число:");
            int j;
            j = int.Parse(Console.ReadLine());
            if (j % 2 == 0)
            {
                Console.WriteLine("Число чётное");

            }
            else
            {
                Console.WriteLine("Число нечетное");
            }
            Console.WriteLine("");
            Console.WriteLine("4 задание");
            Console.WriteLine("Введите число:");
            int d;
            d = int.Parse(Console.ReadLine());
            if (d % 3 == 0 && d % 5 == 0)
            {
                Console.WriteLine("Число делится на 3 и на 5");
            }
            else
            {
                Console.WriteLine("Число не делится на 3 и на 5");
            }
            Console.WriteLine("");
            Console.WriteLine("5 задание");
            int n;
            int sm;
            sm = 0;
            n = int.Parse(Console.ReadLine());
            Console.WriteLine($"Сумма чисел от 1 до {n}:");
            for (int i = 1; i <= n; i++)
            {
                sm = sm + i;
            }
            Console.WriteLine(sm);
            Console.WriteLine("");
            Console.WriteLine("6 задание");
            int k;
            int p;
            p = 0;
            k = int.Parse(Console.ReadLine());
            Console.WriteLine($"Таблица умножения от 1 до 10:");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{i} * {k} = {i * k}");
            }
            Console.WriteLine("");
            Console.WriteLine("7 задание");
            int ww;
            ww = int.Parse(Console.ReadLine());
            long factorial = 1;
            Console.WriteLine($"Факториал числа {ww}");
            for (int i = 1; i <= ww; i++)
            {
                factorial *= i;
            }
            Console.WriteLine(factorial);
            Console.WriteLine("");
            Console.WriteLine("8 задание");
            Console.WriteLine("Введите пятизначный пароль");
            while (true)
            {
                string rr = Console.ReadLine();
                if (rr == "12345")
                {
                    Console.WriteLine("Пароль верный");
                    break;
                }
                else
                {
                    Console.WriteLine("Пароль неверный.Попробуйте еще раз");
                }
            }

            Console.WriteLine("");
            Console.WriteLine("9 задание");
            int dd = int.Parse(Console.ReadLine());
            for (int i = 1; i <= dd; i++)
            {
                if (i % 3 == 0 && i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}
