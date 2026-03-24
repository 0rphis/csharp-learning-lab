using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */
        int dias = int.Parse(Console.ReadLine());

        int anos = dias / 365;
        int meses = (dias % 365) / 30;
        int diasRestantes = (dias % 365) % 30;

        Console.WriteLine(anos + " ano(s)");
        Console.WriteLine(meses + " mes(es)");
        Console.WriteLine(diasRestantes + " dia(s)");
    }

}