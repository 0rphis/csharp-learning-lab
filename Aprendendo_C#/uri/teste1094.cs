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

        int N = int.Parse(Console.ReadLine());
        int C = 0, S = 0, R = 0;
        string cobaia = "";
        int qnt = 0;
        int soma = 0;


        for (int i = 0; i < N; i++)
        {
            string[] cobaias = Console.ReadLine().Split(' ');

            qnt = int.Parse(cobaias[0]);
            cobaia = cobaias[1];

            if (cobaia == "C")
            {
                C = C + qnt;
                soma = soma + qnt;
            }
            else if (cobaia == "S")
            {
                S = S + qnt;
                soma = soma + qnt;
            }
            else if (cobaia == "R")
            {
                R = R + qnt;
                soma = soma + qnt;
            }

        }
        double percC = ((double)C / soma) * 100;
        double percR = ((double)R / soma) * 100;
        double percS = ((double)S / soma) * 100;

        Console.WriteLine("Total: " + soma + " cobaias");
        Console.WriteLine("Total de coelhos: " + C);
        Console.WriteLine("Total de ratos: " + R);
        Console.WriteLine("Total de sapos: " + S);
        Console.WriteLine("Percentual de coelhos: " + percC.ToString("F2", CultureInfo.InvariantCulture) + " %");
        Console.WriteLine("Percentual de ratos: " + percR.ToString("F2", CultureInfo.InvariantCulture) + " %");
        Console.WriteLine("Percentual de sapos: " + percS.ToString("F2", CultureInfo.InvariantCulture) + " %");
    }

}