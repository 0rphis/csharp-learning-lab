using System;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int A, B, C;
        string[] vet = Console.ReadLine().Split(' ');
        A = int.Parse(vet[0]);
        B = int.Parse(vet[1]);
        C = int.Parse(vet[2]);

        int maiorAB = (A + B + Math.Abs(A - B)) / 2;
        int maior = (maiorAB + C + Math.Abs(maiorAB - C)) / 2;

        Console.WriteLine(maior + " eh o maior");

    }

}