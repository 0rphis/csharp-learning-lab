using System;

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
            long final = 0;
            long conta = 0;

            for (int i = 1; i <= N; i++)
            {
                conta = (long)Math.Pow(i, 2);
                final = (long)Math.Pow(i, 3);
                Console.WriteLine(i + " " + conta + " " + final);

                conta = (long)Math.Pow(i, 2 ) + 1;
                final = (long)Math.Pow(i, 3 ) + 1;
                Console.WriteLine(i + " " + conta + " " + final);
            }
        }
    }