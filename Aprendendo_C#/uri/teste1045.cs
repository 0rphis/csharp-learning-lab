using System; 
using System.Globalization;

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */
        
        String[] input = Console.ReadLine().Split(' ');
        double[] vet = new double [3];
        vet[0] = double.Parse(input[0], CultureInfo.InvariantCulture);
        vet[1] = double.Parse(input[1], CultureInfo.InvariantCulture);
        vet[2] = double.Parse(input[2], CultureInfo.InvariantCulture);

        Array.Sort(vet);

        double A, B, C;

        A = vet[2];
        B = vet[1];
        C = vet[0];
        
        if (A >= B + C)
        {
            Console.WriteLine("NAO FORMA TRIANGULO");
            return;
        }

        if (Math.Pow(A, 2) == Math.Pow(B, 2) + Math.Pow(C, 2)){
            Console.WriteLine("TRIANGULO RETANGULO");
        }
        else if (Math.Pow(A, 2) > Math.Pow(B, 2) + Math.Pow(C, 2))
        {
            Console.WriteLine("TRIANGULO OBTUSANGULO");
        }
        else if (Math.Pow(A, 2) < Math.Pow(B, 2) + Math.Pow(C, 2))
        {
            Console.WriteLine("TRIANGULO ACUTANGULO");
        }

        if ( A == B && B == C && C == A)
        {
            Console.WriteLine("TRIANGULO EQUILATERO");
        }
        else if ( A == B && C != A || A == C && B != C || C == B && A != C)
        {
            Console.WriteLine("TRIANGULO ISOSCELES");
        }

    }

}