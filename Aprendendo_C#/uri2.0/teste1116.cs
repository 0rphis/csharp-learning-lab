using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            string[] vet = Console.ReadLine().Split(' ');
            int x = int.Parse(vet[0]);
            int y = int.Parse(vet[1]);

            if (y != 0)
            {
                double result = (double)x / y;
                Console.WriteLine($"{result:F1}");
            }
            else
            {
                Console.WriteLine("divisao impossivel");
            }
        }

    }

}