using System;
using System.Security.Cryptography.X509Certificates;
public class opcao
{
    public static void DisplayMessage(string message, int repeatCount = 1)
    {
        for (int i = 0; i < repeatCount; i++)
    {
        Console.WriteLine(message);
    }
    }

    public static void Main(string[] args)
    {
        DisplayMessage("Hello!"); // This will print "Hello, World!" once
        DisplayMessage("Coddy, 3");
    }   
}