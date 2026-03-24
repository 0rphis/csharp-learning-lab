using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int[] vet = new int[5];

        int par = 0;

        for (int i = 0; i < 5; i++)
        {
            vet[i] = int.Parse(Console.ReadLine());
        }
        int contagem = 0;

        for (int i = 0; i < 5; i++)
        {
            if(vet[i] % 2 == 0)
            {
                par++;
            }
        }
        Console.WriteLine(par + " valores pares");

    }

}