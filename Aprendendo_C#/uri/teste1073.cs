using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int N, result = 0;

        N = int.Parse(Console.ReadLine());

        for ( int i = 1; i <= N; i++)
        {

            if( i % 2 == 0 )
            Console.WriteLine($"{i}^2 = {i * i}");
        }
    }

}