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

        for (int i = 0; i < N; i++)
        {

            int count = int.Parse(Console.ReadLine());

            if (count == 0)
            {
                Console.WriteLine("NULL");
            }
            else if (count > 0 && count % 2 != 0)
            {
                Console.WriteLine("ODD POSITIVE");
            }
            else if (count > 0 && count % 2 == 0 ){
                Console.WriteLine("EVEN POSITIVE");
            }
            else if (count < 0 && Math.Abs(count) % 2 != 0)
            {
                Console.WriteLine("ODD NEGATIVE");
            }
            else if (count < 0 && Math.Abs(count) % 2 == 0)
            {
                Console.WriteLine("EVEN NEGATIVE");
            }

        }

    }

}