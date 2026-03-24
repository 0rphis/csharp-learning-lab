using System; 
using System.Globalization;
class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int hora = int.Parse(Console.ReadLine());
        int velocidade = int.Parse(Console.ReadLine());

        int distancia = hora * velocidade;
        double litros = (double) distancia / 12;

        Console.WriteLine(litros.ToString("F3"), CultureInfo.InvariantCulture);
    }

}