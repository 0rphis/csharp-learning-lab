using System;

class URI
{

    static void Main(string[] args)
    {

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int x = int.Parse(Console.ReadLine());

        if (x % 2 == 0)
        {
            x = x + 1;
        }

        for (int i = 1; i < 7; i++)
        {
            Console.WriteLine(x);
            x = x + 2;
        }
    }

}