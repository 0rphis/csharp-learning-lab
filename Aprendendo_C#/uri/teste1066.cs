using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int[] vet = new int[5];

        int par = 0;
        int imp = 0;
        int pos = 0;
        int neg = 0;

        for (int i = 0; i < 5; i++)
        {
            vet[i] = int.Parse(Console.ReadLine());
        }
        int contagem = 0;

        for (int i = 0; i < 5; i++)
        {
            if(vet[i] % 2 == 0)
            {
                par++;
            }
            if(vet[i] % 2 != 0)
            {
                imp++;
            }
            if(vet[i] > 0 )
            {
                pos++;
            }
            if(vet[i] < 0)
            {
                neg++;
            }
        }
        Console.WriteLine(par + " valor(es) par(es)");
        Console.WriteLine(imp + " valor(es) impar(es)");
        Console.WriteLine(pos + " valor(es) positivo(s)");
        Console.WriteLine(neg + " valor(es) negativo(s)");

    }

}