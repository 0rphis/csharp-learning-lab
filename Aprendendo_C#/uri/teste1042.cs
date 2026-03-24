using System;

class URI
{

    static void Main(string[] args)
    {

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */


        String[] input = Console.ReadLine().Split(' ');
        int[] vet = new int[3];

        vet[0] = int.Parse(input[0]);
        vet[1] = int.Parse(input[1]);
        vet[2] = int.Parse(input[2]);

        Array.Sort(vet);

        foreach (int n in vet)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine();
        Console.WriteLine(input[0]);
        Console.WriteLine(input[1]);
        Console.WriteLine(input[2]);
    }

}