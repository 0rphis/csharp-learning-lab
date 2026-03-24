using System; 
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        double R;
        double PI = 3.14159;

        R = double.Parse(Console.ReadLine());
        double volume = (4.0 / 3) * PI * Math.Pow(R, 3);

        Console.WriteLine("VOLUME = " + volume.ToString("F3", CultureInfo.InvariantCulture));
    }

}