using System; 
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */
        
        int numberFun = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        int timerFunc = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        double salary = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        double totalSalary = timerFunc * salary;

        Console.WriteLine("NUMBER = " + numberFun);
        Console.WriteLine("SALARY = U$" + totalSalary.ToString("F2", CultureInfo.InvariantCulture));

    }

}