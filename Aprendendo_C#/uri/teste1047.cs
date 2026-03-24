using System;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        String[] vet = Console.ReadLine().Split(' ');
        int h1, h2, h3, h4, horas, minutos, resultado, total1, total2;

        h1 = int.Parse(vet[0]);
        h2 = int.Parse(vet[1]);
        h3 = int.Parse(vet[2]);
        h4 = int.Parse(vet[3]);

        total1 = h1 * 60 + h2;
        total2 = h3 * 60 + h4;

        resultado = total2 - total1;

        if (resultado <= 0)
        {
            resultado += 1440;
        }

        horas = resultado / 60;
        minutos = resultado % 60;

        Console.WriteLine("O JOGO DUROU " + horas + " HORA(S) E "  + minutos + " MINUTO(S)");
    }

}