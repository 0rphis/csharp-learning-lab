using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    public static void Main(string[] agr)
    {
        Console.WriteLine("Entre com seu nome completo: ");
        string name = Console.ReadLine();

        Console.WriteLine("Quantos quartos tem na sua casa?");
        string quartos = Console.ReadLine();


        Console.WriteLine("Entre com o preço de produto:");
        string preco = Console.ReadLine();

        Console.WriteLine("Entre com seu último nome, idade e altura (mesma linha):");
        string[] dados = Console.ReadLine().Split(' ');
        string sobrenome = dados[0];
        int idade = int.Parse(dados[1]);
        double altura = double.Parse(dados[2], CultureInfo.InvariantCulture);



        double precoProduto = double.Parse(preco, CultureInfo.InvariantCulture);


        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();


        Console.WriteLine(name);
        Console.WriteLine(quartos);
        Console.WriteLine(precoProduto.ToString("F2", CultureInfo.InvariantCulture));
        Console.WriteLine(sobrenome);
        Console.WriteLine(idade);
        Console.WriteLine(altura.ToString("f2" , CultureInfo.InvariantCulture));
    }
}