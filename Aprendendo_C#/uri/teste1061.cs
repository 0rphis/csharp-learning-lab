using System; 
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */
        
        int dia1, dia2;

        double time1, minutes1, seconds1;
        

        string [] vet1 = Console.ReadLine().Split(' ');
        dia1 = int.Parse(vet1[1]);

        string [] vet2 = Console.ReadLine().Split(' ');
        time1 = double.Parse(vet2[0]);
        minutes1 = double.Parse(vet2[2]);
        seconds1 = double.Parse(vet2[4]);

        double time2, minutes2, seconds2;

        string [] vet3 = Console.ReadLine().Split(' ');
        dia2 = int.Parse(vet3[1]);

        string [] vet4 = Console.ReadLine().Split(' ');
        time2 = double.Parse(vet4[0]);
        minutes2 = double.Parse(vet4[2]);
        seconds2 = double.Parse(vet4[4]);

        double calc_D1 = dia1 * 86400 + time1 * 3600 + minutes1 * 60 + seconds1;
        double calc_D2 = dia2 * 86400 + time2 * 3600 + minutes2 * 60 + seconds2;

        double result = calc_D2 - calc_D1;

        int days = (int)(result / 86400);
        result %= 86400;
        int hours = (int)(result / 3600);
        result %= 3600;
        int minutes = (int)(result / 60);
        int seconds = (int)(result % 60);

        Console.WriteLine(days + " dia(s)");
        Console.WriteLine(hours + " hora(s)");
        Console.WriteLine(minutes + " minuto(s)");
        Console.WriteLine(seconds + " segundo(s)");

    }

}