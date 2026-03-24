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

        for (int i = 1; i <= 100; i++)
        {
            soma = soma + 1.0 / i;
        }
        Console.WriteLine(soma.ToString("F2", CultureInfo.InvariantCulture));
    }

}