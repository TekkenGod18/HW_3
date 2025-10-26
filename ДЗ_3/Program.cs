using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ДЗ_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите значение Веришины А");
            int ax = Convert.ToInt32(Console.ReadLine());
            int ay = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите значение Веришины B");
            int bx = Convert.ToInt32(Console.ReadLine());
            int by = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите значение Веришины C");
            int cx = Convert.ToInt32(Console.ReadLine());
            int cy = Convert.ToInt32(Console.ReadLine());
            int dx;
            int dy;
            if (ay == by && bx == cx)
            {
                // int dx = ax;
                // int dy = cy;
                Console.WriteLine("Координаты веришины D: ({0};{1})", ax, cy);
            }
            else
            {
                Console.WriteLine("Прямоугольник не параллелен осям OX и OY");
            }
            Console.ReadKey();

        }
    }
}
