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

        int maior = int.MinValue;
        int indiceMaior = 0;

        for (int i = 1; i <= 100; i++)
        {
            int num = int.Parse(Console.ReadLine());
            if (num > maior)
            {
                maior = num;
                indiceMaior = i;
            }
        }
        Console.WriteLine(maior);
        Console.WriteLine(indiceMaior);
    }

}

