using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int N = int.Parse(Console.ReadLine());
        int final = 0;
        int conta = 0;

        for (int i = 1; i <= N; i++)
        {
            Console.Write(i + " ");
            
            conta = i * i;
            Console.Write(conta + " ");

            final = i * (i * i);
            Console.WriteLine(final);
        }
    }

}