using System; 
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */
        String[] vet = Console.ReadLine().Split(' ');
        double A, B, C, peri = 0, area = 0;

        A = double.Parse(vet[0], CultureInfo.InvariantCulture);
        B = double.Parse(vet[1], CultureInfo.InvariantCulture);
        C = double.Parse(vet[2], CultureInfo.InvariantCulture);

        if ( A < B + C && B < A + C && C < A + B)
        {
            peri = A + B + C;
            Console.WriteLine("Perimetro = " + peri.ToString("F1", CultureInfo.InvariantCulture));
        }
        else
        {
            area = ((A + B) / 2) *C;
            Console.WriteLine("Area = " + area.ToString("F1", CultureInfo.InvariantCulture));
        }
        



    }

}