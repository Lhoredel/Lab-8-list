using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_8_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            Console.WriteLine("Enter 10 numbers:");

            while (numbers.Count < 10)
            {
                if (int.TryParse(Console.ReadLine(), out int num)) numbers.Add(num);
                else 
                    Console.WriteLine("Invalid number.");
            }

            List<int> filtered = numbers.FindAll(n => n > 50);

            Console.WriteLine($"Original count: {numbers.Count}");
            Console.WriteLine($"Filtered (>50) count: {filtered.Count}");
        }
    }
}

