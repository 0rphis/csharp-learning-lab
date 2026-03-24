using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int N = int.Parse(Console.ReadLine());

        int resultado = 1;

        for (int i = 1; i <= N; i++)
        {
            resultado = resultado * i;
        }
        Console.WriteLine(resultado);
    }

}