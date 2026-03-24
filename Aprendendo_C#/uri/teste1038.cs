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

        String[] vet = Console.ReadLine().Split(' ');

        int cod, quant;
        double result = 0;

        cod = int.Parse(vet[0]);
        quant = int.Parse(vet[1]);

        switch (cod)
        {
            case 1:
                result = quant * 4;
                break;

            case 2:
                result = quant * 4.50;
                break;

            case 3:
                result = quant * 5.00;
                break;

            case 4:
                result = quant * 2.00;
                break;

            case 5:
                result = quant * 1.50;
                break;
        }

        Console.WriteLine("Total: R$ " + result.ToString("F2", CultureInfo.InvariantCulture));

    }
}