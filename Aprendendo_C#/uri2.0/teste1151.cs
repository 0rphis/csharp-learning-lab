using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int N, a = 0, b = 1, proximo = 0;

        N = int.Parse(Console.ReadLine());

        Console.Write(a);
        Console.Write(" " + b);
            for (int i = 0; i < N -2; i++)
        {
            proximo = a + b;
            a = b;
            b = proximo;
            Console.Write(" " + b);
        }
        Console.WriteLine();
        }
}