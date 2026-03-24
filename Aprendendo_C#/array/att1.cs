using System;

public class att1 {
    public static int Prod(int[] arr) {
        // Write your code below

        int total = 1;
        foreach (int n in arr)
{
    total *= n; // multiplica o total pelo número atual
}
        return total;
    }

    public static void Main(string[] args) {
        string text = Console.ReadLine();
        string[] stringArr = text.Split(',');
        int[] arr = new int[stringArr.Length];
        for (int i = 0; i < stringArr.Length; i++) {
            arr[i] = int.Parse(stringArr[i]);
        }
        
        int result = Prod(arr);
        Console.WriteLine("Product of array elements: " + result);
    }
}