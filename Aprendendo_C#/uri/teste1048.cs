using System; 
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        double salary, gain, adj;
        int pct1, pct2, pct3, pct4, pct5;


        salary = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        pct1 = 15;
        pct2 = 12;
        pct3 = 10;
        pct4 = 7;
        pct5 = 4;

        if (salary <= 400.00)
        {
            adj = salary * pct1 / 100;
            gain = adj + salary;
            Console.WriteLine("Novo salario: " + gain.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Reajuste ganho: " + adj.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Em percentual: " + pct1 + " %");
        }
        else if (salary >= 400.01 && salary <= 800.00)
        {
            adj = salary * pct2 / 100;
            gain = adj + salary;
            Console.WriteLine("Novo salario: " + gain.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Reajuste ganho: " + adj.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Em percentual: " + pct2 + " %");
        }
        else if (salary >= 800.01 && salary <= 1200.00)
        {
            adj = salary * pct3 / 100;
            gain = adj + salary;
            Console.WriteLine("Novo salario: " + gain.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Reajuste ganho: " + adj.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Em percentual: " + pct3 + " %");
        }
        else if (salary >= 1200.01 && salary <= 2000.00)
        {
            adj = salary * pct4 / 100;
            gain = adj + salary;
            Console.WriteLine("Novo salario: " + gain.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Reajuste ganho: " + adj.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Em percentual: " + pct4 + " %");
        }
        else if (salary >= 2000.00)
        {
            adj = salary * pct5 / 100;
            gain = adj + salary;
            Console.WriteLine("Novo salario: " + gain.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Reajuste ganho: " + adj.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Em percentual: " + pct5 + " %");
        }

    }

}