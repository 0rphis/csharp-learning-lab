using System;
using System.Globalization;
class URI
{

    static void Main(string[] args)
    {

        /**
         * Escreva a sua solução aqui
         * Code Your solution here
         * Escriba su solución aquí
         */

        String[] vet = Console.ReadLine().Split(' ');
        float x, y;
        x = float.Parse(vet[0], CultureInfo.InvariantCulture);
        y = float.Parse(vet[1], CultureInfo.InvariantCulture);
        if (x == 0 && y == 0)
        {
            Console.WriteLine("Origem");
        }
        else if (y == 0)
        {
            Console.WriteLine("Eixo X");
        }
        else if (x == 0)
        {
            Console.WriteLine("Eixo Y");
        }
        else if (x > 0 && y > 0)
        {
            Console.WriteLine("Q1");
        }
        else if (x > 0 && y < 01)
        {
            Console.WriteLine("Q4");
        }
        else if (x < 0 && y < 0)
        {
            Console.WriteLine("Q3");
        }
        else if (x < 0 && y > 0)
        {
            Console.WriteLine("Q2");
        }
    }
}