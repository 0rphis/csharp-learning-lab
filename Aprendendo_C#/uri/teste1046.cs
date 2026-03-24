using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        string[] vet = Console.ReadLine().Split(' ');
        int result = 0;
        int A, B;

        A = int.Parse(vet[0]);
        B = int.Parse(vet[1]);

        if (B > A)
        {
            result = B - A;
            Console.WriteLine("O JOGO DUROU " + result + " HORA(S)");
        }
        else if (B < A)
        {
            result = (B + 24) - A;
            Console.WriteLine("O JOGO DUROU " + result + " HORA(S)");
        }
        else if (A == B)
        {
            Console.WriteLine("O JOGO DUROU " + 24 + " HORA(S)");
        }
    }

}