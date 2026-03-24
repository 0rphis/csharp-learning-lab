using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */
        int N;

        N = int.Parse(Console.ReadLine());

        for ( int i = 1; i <= 10; i++)
        {
            int resultado = i * N;
            Console.WriteLine(i + " x " + N + " = " + resultado);
        }
    }
}