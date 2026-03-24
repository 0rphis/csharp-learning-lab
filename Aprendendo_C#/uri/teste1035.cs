using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int  A, B, C, D;

        string[] vet = Console.ReadLine().Split(' ');
        A = int.Parse(vet[0]);
        B = int.Parse(vet[1]);
        C = int.Parse(vet[2]);
        D = int.Parse(vet[3]);

        if (B > C && D > A && (C + D) > (A + B) && C > 0 && D > 0 && A % 2 == 0)
        {
            Console.WriteLine("Valores aceitos");
        }
        else
        {
            Console.WriteLine("Valores nao aceitos");
        }


    }

}

/*
se B for maior que C 
e D maior que A 

a soma de A e B  
e soma de C e D 

forem positivos e a variável A for PAR 


RETORNA "Valores aceitos"

Se não "Valores não aceitos"
*/

