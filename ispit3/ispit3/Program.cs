using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ispit3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Unesite broj za izračunavanje faktorijela:");
            int broj = Convert.ToInt32(Console.ReadLine());
            long faktorijel = 1;

            for (int i = 1; i <= broj; i++)
            {
                faktorijel *= i;
            }

            Console.WriteLine($"Faktorijel od {broj} je {faktorijel}");


        }
    }
}
