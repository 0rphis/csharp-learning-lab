using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int M, N, max, min, soma = 0;

        string[] valores = Console.ReadLine().Split(' ');

            M = int.Parse(valores[0]);
            N = int.Parse(valores[1]);

            max = Math.Max(M, N);
            min = Math.Min(M, N);

        while ( M > 0 && N > 0)
        {

            soma = 0;

            for (int i = min; i <= max; i++)
            {
                Console.Write(i + " ");
                soma = soma + i;
                
            }
            Console.WriteLine("Sum=" + soma);

            valores = Console.ReadLine().Split(' ');
            M = int.Parse(valores[0]);
            N = int.Parse(valores[1]);

            max = Math.Max(M, N);
            min = Math.Min(M, N);
        }
    }
}