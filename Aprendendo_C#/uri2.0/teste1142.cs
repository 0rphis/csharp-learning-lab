using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int N = int.Parse(Console.ReadLine());
        int contador = 0;

        for (int i = 0; i < N ; i++)
        {
            
            for (int p = 1; p <= 4; p++)
            {
                contador++;
                if ( p <= 3)
                {
                    Console.Write(contador + " ");
                }
                else if (p <= 4)
                {
                    Console.WriteLine("PUM");
                }
            }
        }
    }
}