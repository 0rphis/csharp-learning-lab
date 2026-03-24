using System;

public class dynamic {
    public static void Main(string[] args) {
        int count = int.Parse(Console.ReadLine());
        // Write your code below

        int soma = 0;

        for (int i = 0; i < count; i++)
        {
            int number = int.Parse(Console.ReadLine());
            soma += number;
        }
        Console.WriteLine(soma);

        
    }
}