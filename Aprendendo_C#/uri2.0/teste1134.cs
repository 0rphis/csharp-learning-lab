using System;

class URI
{

    static void Main(string[] args)
    {

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int gasolina, alcool, diesel, codigo;

        codigo = 0;
        gasolina = 0;
        alcool = 0;
        diesel = 0;

        codigo = int.Parse(Console.ReadLine());

        while (codigo != 4)
        {
            switch (codigo)
            {
                case 1:
                    alcool++;
                    break;

                case 2:
                    gasolina++;
                    break;

                case 3:
                    diesel++;
                    break;

                case 4:
                break;
            }

            codigo = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("MUITO OBRIGADO");
        Console.WriteLine("Alcool: " + alcool);
        Console.WriteLine("Gasolina: " + gasolina);
        Console.WriteLine("Diesel: " + diesel);
    }

}