// See https://aka.ms/new-console-template for more information

using System;
using System.Globalization;

namespace Aula1
{
    class Program
    {
        static void Main(string[] args)
        {
            double x = 10.34245;

            Console.WriteLine(x);
            Console.WriteLine(x.ToString("F2"));
            Console.WriteLine(x.ToString("F4"));


            Console.WriteLine(x.ToString("F2", CultureInfo.InvariantCulture));


            Console.ReadLine();
        }
        }
}