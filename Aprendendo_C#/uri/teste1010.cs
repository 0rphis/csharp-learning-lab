using System;
using System.Globalization; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int cod1, cod2, qnt1, qnt2;
        double valor1, valor2, total;

        string[] vet = Console.ReadLine().Split(' ');
        cod1 = int.Parse(vet[0]);
        qnt1 = int.Parse(vet[1]);
        valor1 = double.Parse(vet[2], CultureInfo.InvariantCulture);

        vet = Console.ReadLine().Split(' ');
        cod2 = int.Parse(vet[0]);
        qnt2 = int.Parse(vet[1]);
        valor2 = double.Parse(vet[2], CultureInfo.InvariantCulture);

        total = (qnt1 * valor1) + (qnt2 * valor2);

        Console.WriteLine("VALOR A PAGAR: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));

    }

}