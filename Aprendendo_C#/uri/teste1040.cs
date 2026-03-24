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

        String[] vet = Console.ReadLine().Split(' ');

        double N1, N2, N3, N4, media, recuperacao = 0;

        N1 = double.Parse(vet[0], CultureInfo.InvariantCulture);
        N2 = double.Parse(vet[1], CultureInfo.InvariantCulture);
        N3 = double.Parse(vet[2], CultureInfo.InvariantCulture);
        N4 = double.Parse(vet[3], CultureInfo.InvariantCulture);


        media = Math.Truncate((N1 * 2.0 + N2 * 3.0 + N3 * 4.0 + N4 * 1.0) / 10.0 * 10) / 10;

        if (media >= 7)
        {
            Console.WriteLine("Media: " + media.ToString("F1", CultureInfo.InvariantCulture));
            Console.WriteLine("Aluno aprovado.");
        }
        else if (media < 5.0)
        {
            Console.WriteLine("Media: " + media.ToString("F1", CultureInfo.InvariantCulture));
            Console.WriteLine("Aluno reprovado.");
        }
        else if (media >= 5.0 && media < 7.0)
        {
            double exame = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            recuperacao = (media + exame) / 2;
            Console.WriteLine("Media: " + media.ToString("F1", CultureInfo.InvariantCulture));
            Console.WriteLine("Aluno em exame.");
            Console.WriteLine("Nota do exame: " + exame.ToString("F1", CultureInfo.InvariantCulture));
            if (recuperacao >= 5)
            {
                Console.WriteLine("Aluno aprovado.");
            }
            else
            {
                Console.WriteLine("Aluno reprovado.");
            }
            Console.WriteLine("Media final: " + recuperacao.ToString("F1", CultureInfo.InvariantCulture));
        }

    }

}