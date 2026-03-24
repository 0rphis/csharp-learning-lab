using System;
using System.Globalization;

class URI
{

    static void Main(string[] args)
    {

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        double salario = double.Parse(Console.ReadLine());
        double imposto = 0;

        if (salario <= 2000)
        {
            Console.WriteLine("Isento");
        }
        else
        {
            // Faixa 8% (2000 até 3000)
            if (salario > 2000)
            {
                if (salario < 3000)
                    imposto += (salario - 2000) * 0.08;
                else
                    imposto += (3000 - 2000) * 0.08; // 1000 * 8% = 80
            }

            // Faixa 18% (3000 até 4500)
            if (salario > 3000)
            {
                if (salario < 4500)
                    imposto += (salario - 3000) * 0.18;
                else
                    imposto += (4500 - 3000) * 0.18; // 1500 * 18% = 270
            }

            // Faixa 28% (acima de 4500)
            if (salario > 4500)
            {
                imposto += (salario - 4500) * 0.28;
            }

            Console.WriteLine("R$ " + imposto.ToString("F2"));
        }
    }
}