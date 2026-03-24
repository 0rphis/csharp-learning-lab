using System;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int x, y, menor, maior, result = 0;

        x = int.Parse(Console.ReadLine());
        y = int.Parse(Console.ReadLine());

        menor = Math.Min(x, y);
        maior = Math.Max(x, y);

        for ( int i = menor + 1; i < maior; i++)
        {
            if (i % 2 != 0)
                result+= i;
        }
        Console.WriteLine(result);

    }

}