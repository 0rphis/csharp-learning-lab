using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        string[] vet = Console.ReadLine().Split(' ');

        int A, B;

        A = int.Parse(vet[0]);
        B = int.Parse(vet[1]);

        if ( A % B == 0 || B % A == 0)
        {
            Console.WriteLine("Sao Multiplos");
        }
        else
        {
            Console.WriteLine("Nao sao Multiplos");
        }
    }

}