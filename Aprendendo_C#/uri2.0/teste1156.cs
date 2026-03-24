using System;
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int s = 0;
        double soma = 0;
        double deno = 1;
        double numer = 1;

        for (int i = 1; i <= 20; i++)
        {
            soma = soma + numer / deno;   
            numer = numer + 2;
            deno = deno * 2;
        
    }
    Console.WriteLine(soma.ToString("F2", CultureInfo.InvariantCulture));
    }
}