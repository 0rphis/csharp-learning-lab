using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int x, y;

        string[] vet = Console.ReadLine().Split(' ');

        x = int.Parse(vet[0]);
        y = int.Parse(vet[1]);

        while (x != 0 && y != 0)
        {
            if (x > 0 && y > 0)
            {
                Console.WriteLine("primeiro");
            }
            else if (x > 0 && y < 0)
            {
                Console.WriteLine("quarto");
            } 
            if (x < 0 && y < 0)
            {
                Console.WriteLine("terceiro");
            }
            else if (x < 0 && y > 0)
            {
                Console.WriteLine("segundo");
            }   
        vet = Console.ReadLine().Split(' ');
        x = int.Parse(vet[0]);
        y = int.Parse(vet[1]);
        
        }
    }

}