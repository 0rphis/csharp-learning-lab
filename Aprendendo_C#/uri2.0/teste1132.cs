using System;
using System.Security.AccessControl;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int X, Y, soma = 0;

        X = int.Parse(Console.ReadLine());
        Y = int.Parse(Console.ReadLine());

        int inicio = Math.Min(X, Y);
        int fim = Math.Max(X, Y);

        for (int i = inicio; i <= fim; i++)
        {
            if (i % 13 != 0)        
            {
                soma = soma + i;
            }
            
        }
        Console.WriteLine(soma);
    }

}