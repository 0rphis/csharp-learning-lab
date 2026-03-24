using System;

public class Void{
    public static void PrintNTimes(string message, int n) {
        for (int i = 0; i < n; i++) {
            Console.WriteLine(message);
        }
        // Write your code here
    }
    
    public static void Main(string[] args) {
        string msg = Console.ReadLine();
        int n = int.Parse(Console.ReadLine());

        PrintNTimes(msg, n);
    }
}