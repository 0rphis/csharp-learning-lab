using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */


        int x = 0;
        double soma = 0.0;

        x = int.Parse(Console.ReadLine());

        while (x != 0)
        {
            soma = 0.0;

            if (x % 2 != 0)
            {
                x = x + 1;
            }

            for (int i = 0; i < 5; i++)
            {
                soma += x;
                x += 2; // soma o proximo par
            }
            Console.WriteLine(soma);
            x = int.Parse(Console.ReadLine());  
        }



    }

}