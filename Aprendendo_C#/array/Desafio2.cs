using System;
using System.Collections.Generic;

public class Desafio2
{
    public static void Main(string[] agrs)
    {
        // ler a linha de entrada
        string readLine = Console.ReadLine();

        // remover os colchetes e as aspas, e separar por vírgula
        readLine = readLine.Trim('[', ']');
        string[] parts = readLine.Split(',');

        // validar cada resposta e armazenar as válidas
        List<int> validResponses = new List<int>();
        
        // iterar sobre cada parte do array e validar
        for (int i = 0 ; i < parts.Length; i++)
        {
            string response = parts[i].Trim().Trim('\'');

            int repetValue;

            // tentar converter a resposta para inteiro
            if (int.TryParse(response, out repetValue))
            {
                validResponses.Add(repetValue);
                Console.WriteLine("valid");
            }
            else
            {
                Console.WriteLine("invalid");
            }
        }

        // ler o número de cancelamento
        int cancelNumber = Convert.ToInt32(Console.ReadLine());

        // remover todas as ocorrências do número de cancelamento das respostas válidas
        validResponses.RemoveAll(x => x == cancelNumber);

        // calcular a soma cumulativa e armazenar em uma nova lista
        int runningTotal = 0;
        List<int> cumulativeList = new List<int>();
        
        // iterar sobre as respostas válidas e calcular a soma cumulativa
        foreach (int count in validResponses)
        {
            runningTotal += count;
            cumulativeList.Add(runningTotal);
        }

        // imprimir a lista de soma cumulativa no formato solicitado
        Console.WriteLine("[" + string.Join(", ", cumulativeList) + "]");
    }
}