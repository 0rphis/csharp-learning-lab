using System; 
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int N = int.Parse(Console.ReadLine());
        double val1, val2, val3, result;

        for (int i = 0; i < N; i++)
        {
            string[] valores = Console.ReadLine().Split(' ');

            val1 = double.Parse(valores[0], CultureInfo.InvariantCulture);
            val2 = double.Parse(valores[1], CultureInfo.InvariantCulture);
            val3 = double.Parse(valores[2], CultureInfo.InvariantCulture);

            result = ((val1 * 2) + (val2 * 3) + (val3 * 5)) / 10;
            Console.WriteLine(result.ToString("F1", CultureInfo.InvariantCulture));
        }
    }
}