using System; 
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */
        
        int idade;
        double media = 0;
        int contador = 0;
        double soma = 0;

        idade = int.Parse(Console.ReadLine());

        while (idade > 0)
        {
            soma += idade;
            contador++;
            idade = int.Parse(Console.ReadLine());
        }

        media = soma / contador;

        Console.WriteLine(media.ToString("F2", CultureInfo.InvariantCulture));

    }

}