using System;
using System.Globalization;

public class atividade02
{
    static void Main(string[] args)
    {
        double idade, soma = 0.0, media = 0;
        int quant = 0;


        idade = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        while ( idade >= 0)
        {
            soma = soma + idade;
            quanti = quanti + 1;
            idade = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        }
        if (quant == 0)
        {
            Console.WriteLine("Impossivel calcular");
        }
        else
        {
            media = soma / quant;
            Console.WriteLine(media.ToString("F2", CultureInfo.InvariantCulture));
        }
        Console.ReadLine();
    }
}