using System;
using System.Globalization;
class URI
{

    static void Main(string[] args)
    {

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */


        double[] valores = new double[6];
        double somas= 0;
        double media = 0;

        for (int i = 0; i < 6; i++)
        {
            valores[i] = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        }
        int contagem = 0;
        for (int i = 0; i < 6; i++)
        {
            if (valores[i] > 0)
            {
                somas += valores[i];
                contagem++;
            }
        }
        media = somas / contagem;
        Console.WriteLine(contagem + " valores positivos");
        Console.WriteLine(media.ToString("F1", CultureInfo.InvariantCulture));
    }

}