using System;
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        for (int i = 1; i <= 9; i += 2)
        {
                for (int j = i + 6; j >= i + 4; j--)
                {
                    Console.WriteLine("I={0} J={1}", i, j);
                }
        }
    }
}