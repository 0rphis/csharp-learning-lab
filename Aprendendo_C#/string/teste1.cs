using System;

public class teste1 {
    public static void AnalyzeString(string str) {
        

        string count = str.Length.ToString();
        string subString = str.Substring(7);
        string subString2 = str.Substring(0, 5);
        bool startsWith = str.StartsWith("Hello");
        string lowerCase = str.ToLower();

        Console.WriteLine("Length: " + count);
        Console.WriteLine("Substring: " + subString);
        Console.WriteLine("Substring 2: " + subString2);
        Console.WriteLine("Starts with 'Hello': " + startsWith);
        Console.WriteLine("Lowercase: " + lowerCase);
    }

    public static void Main(string[] args) {
        string message = Console.ReadLine();
        AnalyzeString(message);
    }
}