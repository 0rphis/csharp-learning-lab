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

        string A, B, C;

        A = Console.ReadLine();
        B = Console.ReadLine();
        C = Console.ReadLine();

        if (A == "vertebrado")
        {
            if (B == "ave")
            {
                if (C == "carnivoro")
                    Console.WriteLine("aguia");
                else
                    Console.WriteLine("pomba");
            }
            else if (B == "mamifero")
            {
                if (C == "onivoro")
                    Console.WriteLine("homem");
                else
                    Console.WriteLine("vaca");
            }
        }
        else if (A == "invertebrado")
        {
            if (B == "inseto")
            {
                if (C == "hematofago")
                    Console.WriteLine("pulga");
                else
                    Console.WriteLine("lagarta");
            }
            else if (B == "anelideo")
            {
                if (C == "hematofago")
                    Console.WriteLine("sanguessuga");
                else
                    Console.WriteLine("minhoca");
            }
        }
    }

}