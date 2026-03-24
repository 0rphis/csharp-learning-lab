// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;
using System.Globalization;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        int[] valores = new int[n];

        double soma = 0;
        double media = 0;
        int par = 0, imp = 0, pos = 0, neg = 0;

        for (int i = 0; i < 7; i++)
        {
            valores[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 7; i++)
        {
            int valor = int.Parse(Console.ReadLine());

            if (valor % 2 == 0)
                par++;
            else
                imp++;

            if (valor < 0)
                neg++;

            if (valor > 0)
            {
                pos++;
                soma += valor;
            }
        }

        if (pos > 0)
            media = soma / pos;

        Console.WriteLine(par + " valor(es) par(es)");
        Console.WriteLine(imp + " valor(es) impar(es)");
        Console.WriteLine(pos + " valor(es) positivo(s)");
        Console.WriteLine(neg + " valor(es) negativo(s)");
        Console.WriteLine(media.ToString("F1", CultureInfo.InvariantCulture));
    }
}