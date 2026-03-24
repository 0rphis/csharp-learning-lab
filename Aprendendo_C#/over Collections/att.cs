using System;

public class Program {
    public static void Main(string[] args) {
        string text = Console.ReadLine();
        string[] arr = text.Split(',');
        // Write your code below


            string[] arr2 = text.Split(',');
            for ( int i= 0 ; i < arr2.Length; i++){
                if (arr2[i].Length <= 5);
            }

            Console.WriteLine(string.Join(", ", arr2));
        }
    }
