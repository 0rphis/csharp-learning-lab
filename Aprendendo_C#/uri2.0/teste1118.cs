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

        double nota, media, soma;
        int contador = 0;
        int X = 0;

        media = 0.0;
        soma = 0.0;

        do
        {
            contador = 0;
            soma = 0.0;
            X = 0;

            while (contador < 2)
            {
                nota = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                if (nota >= 0.0 && nota <= 10.0)
                {
                    contador++;
                    soma += nota;
                }
                else
                {
                    Console.WriteLine("nota invalida");
                }

            }
            media = soma / 2;
            Console.WriteLine("media = " + media.ToString("F2", CultureInfo.InvariantCulture));


            while (X < 1 || X > 2)
            {
            Console.WriteLine("novo calculo (1-sim 2-nao)");
            X = int.Parse(Console.ReadLine());
        }

        } while ( X != 2);

    }
}