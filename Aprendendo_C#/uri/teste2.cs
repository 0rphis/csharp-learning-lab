using System;
using System.Formats.Asn1;
using System.Globalization;


public class teste2
{
    static void Main(string[] args)
    {
    double b, a, diagonal, perimetro, area;

    b = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
    a = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

    area = a * b;
    perimetro = 2 * (a + b);
    diagonal = Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2));

    Console.WriteLine("Área: " + area.ToString("F4", CultureInfo.InvariantCulture));
    Console.WriteLine("Perímetro: " + perimetro.ToString("F4", CultureInfo.InvariantCulture));
    Console.WriteLine("Diagonal: " + diagonal.ToString("F4", CultureInfo.InvariantCulture));

}
}
