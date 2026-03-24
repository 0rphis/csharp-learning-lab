using System;
using System.Collections.Generic;

class Desafio
{
    public static void Main(string[] args)
    {
        // Lê a linha no formato ['3', '5', '2', '4']
        string inputLine = Console.ReadLine();

        // Remove colchetes e aspas, separa por vírgula
        inputLine = inputLine.Trim('[', ']');
        string[] parts = inputLine.Split(',');

        // Read each RSVP response and validate
        List<int> validResponses = new List<int>();
        for (int i = 0; i < parts.Length; i++)
        {
            string response = parts[i].Trim().Trim('\'');

            int dishCount;
            if (int.TryParse(response, out dishCount))
            {
                validResponses.Add(dishCount);
                Console.WriteLine("valid");
            }
            else
            {
                Console.WriteLine("invalid");
            }
        }

        // Read the cancellation number
        int cancelNumber = Convert.ToInt32(Console.ReadLine());

        // Remove all instances of cancelNumber from validResponses
        validResponses.RemoveAll(x => x == cancelNumber);

        // Calculate and print cumulative sum
        int runningTotal = 0;
        List<int> cumulativeList = new List<int>();

        foreach (int count in validResponses)
        {
            runningTotal += count;
            cumulativeList.Add(runningTotal);
        }

        Console.WriteLine("[" + string.Join(", ", cumulativeList) + "]");
    }
}


/*
Console.ReadLine()

Lê uma linha inteira digitada pelo usuário como string
Usado para capturar o array ['3', '5', '2', '4'] e o número de cancelamento


inputLine.Trim('[', ']')

Remove caracteres específicos do início e fim da string
['3', '5', '2', '4'] → '3', '5', '2', '4'


inputLine.Split(',')

Divide a string em um array de partes usando a vírgula como separador
'3', '5', '2', '4' → ["'3'", " '5'", " '2'", " '4'"]


part.Trim().Trim('\'')

Primeiro Trim() → remove espaços em branco
Segundo Trim('\'') → remove as aspas simples '
" '3'" → "3"


int.TryParse(response, out dishCount)

Tenta converter a string para int com segurança
Retorna true se conseguir, false se não conseguir
O out dishCount recebe o número convertido caso funcione
Nunca quebra o programa, diferente do Convert.ToInt32


validResponses.Add(dishCount)

Adiciona o número na lista validResponses
Só é chamado quando o TryParse retorna true


Convert.ToInt32(Console.ReadLine())

Converte a string lida para int
Usado só no cancelNumber pois a entrada é um número simples, sem risco de quebrar


validResponses.RemoveAll(x => x == cancelNumber)

Remove todos os elementos da lista que forem iguais ao cancelNumber
O x => x == cancelNumber é uma lambda — uma função curta que diz "remova onde x é igual ao cancelNumber"


string.Join(", ", cumulativeList)

Junta todos os elementos da lista em uma única string separada por ", "
[3, 8, 12] → "3, 8, 12"


Fluxo completo resumido:
Entrada: ['3', '5', '2', '4']
            ↓
        Remove [ ] e '
            ↓
    Divide por vírgula → ["3","5","2","4"]
            ↓
        TryParse cada um → valid/invalid
            ↓
    Lista: [3, 5, 2, 4]
            ↓
    Cancela o 2 → [3, 5, 4]
            ↓
    Soma cumulativa → [3, 8, 12]
            ↓
    Imprime: [3, 8, 12]
    */
