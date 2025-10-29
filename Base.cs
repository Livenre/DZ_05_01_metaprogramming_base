using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_05_01
{
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var values = new List<int> { 2, 4, 2, 1 };

            Console.WriteLine("Ручний цикл: ");
            var v1 = values.GetEnumerator();
            try
            {
                while (v1.MoveNext())
                {
                    int currentV1 = v1.Current;
                    Console.WriteLine($" {currentV1}");
                }
            }
            finally { v1.Dispose(); }

            Console.WriteLine("\nforeach: ");
            foreach (var v in values) 
                Console.WriteLine($" {v}");

            Console.WriteLine("\nЗміна списку під час foreach: ");
            try
            {
                foreach (var v in values)
                {
                    if (v == 4)
                    {
                        values.Add(v);
                    }
                    Console.WriteLine($" {v}");
                }
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("InvalidOperationException: зміна під час foreach заборонена");
            }
            Console.WriteLine("Вивід списка після спроби зміни: ");
            foreach (var v in values)
                Console.WriteLine($" {v}");


            Console.WriteLine("\nІтерування по знімку (ToArray()): ");
            foreach (var v in values.ToArray())
            {
                Console.WriteLine($" {v}");
            }

            Console.WriteLine("\nІндексний цикл for: ");
            for (int i = 0; i < values.Count; i++)
            {
                Console.WriteLine($" {values[i]}");
            }

        }

    }
}
