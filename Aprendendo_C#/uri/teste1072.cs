using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int  x, N, total, fora, dentro;

        N = int.Parse(Console.ReadLine());

        
        fora = 0;
        dentro = 0;

        for (int i = 0; i < N; i++)
        {
            x = int.Parse(Console.ReadLine());

            if (x >= 10 && x <= 20)
            {
                dentro++;
            }
            else
            {
                fora++;
            }
    }
        Console.WriteLine($"{dentro} in");
        Console.WriteLine($"{fora} out");
}
}