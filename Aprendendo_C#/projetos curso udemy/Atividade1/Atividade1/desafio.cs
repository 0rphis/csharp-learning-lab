using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade1
{
    internal class desafio
    {
        public static void Main(string[] args)
        {
            // Read the package price (as a decimal number)
            double price = Convert.ToDouble(Console.ReadLine());

            // Read the quantity of items in the package
            int quantity = Convert.ToInt32(Console.ReadLine());

            // Read the number of table arrangements
            int tableArrangements = Convert.ToInt32(Console.ReadLine());

            // Read the 12-digit ISBN prefix (as a string)
            string isbnPrefix = Console.ReadLine();


            // TODO: Calculate the price per unit (price divided by quantity)

            double pricePerUnit = price / quantity;

            // TODO: Calculate how many people can sit (triangular number: 1+2+3+...+N)

            int totalSeats = tableArrangements * (tableArrangements + 1) / 2;

            // TODO: Calculate the ISBN-13 check digit from the 12-digit prefix
            // Hint: Multiply odd position digits by 1, even position digits by 3, sum them, then find (10 - (sum % 10)) % 10

            int soma = 0;

            for (int i = 0; i < 12; i++)
            {
                int digito = isbnPrefix[i] - '0';
                if (i % 2 == 0)
                    soma += digito * 1;
                else
                    soma += digito * 3;
            }

            int checkDigit = (10 - (soma % 10)) % 10;



             // Output the three results
             Console.WriteLine(pricePerUnit);
             Console.WriteLine(totalSeats);
             Console.WriteLine(checkDigit);
        }
    }
}


