using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int N = int.Parse(Console.ReadLine());
        int result = 0;

        for (int i = 1; i < 10000; i++)
        {
            if (i % N == 2)
            {
                Console.WriteLine(i);
            }
        }
    }
}