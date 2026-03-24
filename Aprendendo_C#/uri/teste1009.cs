using System; 
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        string name = Console.ReadLine();
        double  salary, totalSalary, totalSell;
        salary = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        totalSell = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        totalSalary = salary + (totalSell * 0.15);

        Console.WriteLine("TOTAL = R$ " + totalSalary.ToString("F2", CultureInfo.InvariantCulture));


    }

}