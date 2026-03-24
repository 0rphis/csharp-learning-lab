using System;
using System.Linq;
using System.Collections.Generic;

public class Desafio3
{
    public static string[] Merge(string[] arr1, string[] arr2)
    {
        // Junta os dois arrays de string
        string[] merged = arr1.Concat(arr2).ToArray();

        List<int> numbers = new List<int>();
        List<string> letters = new List<string>();

        // Separa números e letras
        foreach (string item in merged)
        {
            int n;
            if (int.TryParse(item.Trim(), out n))
            {
                numbers.Add(n);
            }
            else
            {
                letters.Add(item.Trim());
            }
        }

        // Ordena cada grupo
        numbers.Sort();
        letters.Sort();

        // Combina o resultado
        List<string> result = new List<string>();
        result.AddRange(numbers.Select(x => x.ToString()));
        result.AddRange(letters);

        return result.ToArray();
    }

    public static void Main(string[] args)
    {
        string textArr1 = Console.ReadLine();
        string textArr2 = Console.ReadLine();
        string[] arr1 = textArr1.Split(",");
        string[] arr2 = textArr2.Split(",");

        string[] mergedArray = Merge(arr1, arr2);
        Console.WriteLine(string.Join(", ", mergedArray));
    }
}