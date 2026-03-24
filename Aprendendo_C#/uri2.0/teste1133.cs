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

        int X = int.Parse(Console.ReadLine());
        int Y = int.Parse(Console.ReadLine());

        int max = Math.Max(X, Y);
        int min = Math.Min(X, Y);

        if (X > Y)
        {
            int temp = X;
            X = Y;
            Y = temp;
        }
        for (int i = X + 1; i < Y; ++i)
        {
            if (i % 5 > 1 && i % 5 < 4)
            {
                Console.WriteLine(i);
            }
        }
    }
}