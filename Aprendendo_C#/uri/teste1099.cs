using System;


class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */


        int N = int.Parse(Console.ReadLine());
        

        for ( int i = 0; i < N; i++)
        {
            string[] valores = Console.ReadLine().Split(' ');

            int X = int.Parse(valores[0]);
            int Y = int.Parse(valores[1]);

            int min = Math.Min(X, Y);
            int max = Math.Max(X, Y);

            int soma = 0;

            for ( int j = min + 1; j < max; j++)
            {
                if (j % 2 != 0)
                {
                    soma = soma + j;
                }
                
            }

            Console.WriteLine(soma);
        }
    }

}