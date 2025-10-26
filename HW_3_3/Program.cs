using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_3_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число в диапозоне 20-69");
            int n = int.Parse(Console.ReadLine());
            int k = n % 10;
            int m = n / 10;
            if (n >= 20 && n <= 69)
            {
                Console.WriteLine(Method2(m) + " " + Method3(k) + " " + Method(n));
            }
            else
                Console.WriteLine("Вы не попали в диапазон");
            Console.ReadKey();
        }
        static string Method(int n)
        {
            if (n % 10 == 1)
                return "год";
            else if (n % 10 == 2 || n % 10 == 3 || n % 10 == 4)
                return "года";
            else return "лет";
        }
        static string Method2(int m)
        {
            string p = null;
            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            dictionary.Add(2, "двадцать");
            dictionary.Add(3, "тридцать");
            dictionary.Add(4, "сорок");
            dictionary.Add(5, "пятьдесят");
            dictionary.Add(6, "шестьдесят");
            foreach (int d in dictionary.Keys)
            {
                if (d == m)
                {
                    p = dictionary[d];
                }
            }
            return p;
        }
        static string Method3(int k)
        {
            string p = null;
            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            dictionary.Add(1, "один");
            dictionary.Add(2, "два");
            dictionary.Add(3, "три");
            dictionary.Add(4, "четыре");
            dictionary.Add(5, "пять");
            dictionary.Add(6, "шесть");
            dictionary.Add(7, "семь");
            dictionary.Add(8, "восемь");
            dictionary.Add(9, "девять");
            foreach (int d in dictionary.Keys)
            {
                if (d == k)
                {
                    p = dictionary[d];
                }
            }
            return p;
        }
    }
}