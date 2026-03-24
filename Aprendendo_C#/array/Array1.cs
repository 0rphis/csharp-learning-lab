using System;

public class Array1
{
        public static void Values(int[] arr) {
        for (int i = 0; i < arr.Length; i++) {
            System.Console.WriteLine(arr[i]);
        }
        // Write code here
    }

    public static void Main(string[] args) {
        int[] numbers = {10, 20, 30, 40, 50};
        Values(numbers);
    }
}
