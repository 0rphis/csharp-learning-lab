using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int T, contador = 0;

        T = int.Parse(Console.ReadLine());

        string[] respostas = Console.ReadLine().Split(' ');

        for (int i = 0; i < 5; i++)
        {
            int resposta = int.Parse(respostas[i]);
            
            if (resposta == T)
            {
                contador++;
            }
        }
        

        Console.WriteLine(contador);
    }

}