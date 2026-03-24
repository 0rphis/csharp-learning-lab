using System; 
using System.Globalization;
class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */
        
        

        int Km = int.Parse(Console.ReadLine());
        double L = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        double consumo = (double) Km / L;

        Console.WriteLine(consumo.ToString("F3") + " km/l");


    }

}