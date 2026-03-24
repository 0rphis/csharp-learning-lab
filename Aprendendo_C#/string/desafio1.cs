using System;
using System.Globalization;

public class Program {
    public static string CreateFormattedString(string productName, int quantity, double unitPrice) {
        // Write your code here
        productName = char.ToUpperInvariant(productName[0]) + productName.Substring(1).ToLowerInvariant();
        string formattedString = $"Product: {productName}, Quantity: {quantity}.0, Unit Price: {unitPrice}";
        return formattedString;
    }

    public static void Main(string[] args) {
        string product = Console.ReadLine();
        int qty = int.Parse(Console.ReadLine());
        double price = double.Parse(Console.ReadLine());
        string formattedString = CreateFormattedString(product, qty, price);
        Console.WriteLine(formattedString);
    }
}