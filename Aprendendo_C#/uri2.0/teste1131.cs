using System; 

class URI {

    static void Main(string[] args) { 

        /**
         * Escreva a sua solução aqui
         * Code your solution here
         * Escriba su solución aquí
         */

        int inter, gremio, X;

        int resultado = 0;
        int empate = 0;
        int gInter = 0;
        int gGremio = 0;
        int grenais = 0;
        X = 0;


        do
        {
            X = 0;
            inter = 0;
            
            gremio = 0;


            string[] gols = Console.ReadLine().Split(' ');
            inter = int.Parse(gols[0]);
            gremio = int.Parse(gols[1]);

            if (inter > gremio)
            {
                gInter++;
            }
            else if(gremio > inter)
            {
                gGremio++;
            }
            else
            {
                empate++;
            }

            grenais++;
            

            while (X < 1 || X > 2)
            {
                Console.WriteLine("Novo grenal (1-sim 2-nao)");
                X = int.Parse(Console.ReadLine());
            }
            



        } while (X !=2);

        

        Console.WriteLine(grenais + " grenais");
        Console.WriteLine("Inter:" + gInter);
        Console.WriteLine("Gremio:" + gGremio);
        Console.WriteLine("Empates:" + empate);

        if (gInter > gGremio)
            {
                Console.WriteLine("Inter venceu mais");
            }
            else if (gGremio > gInter)
            {
                Console.WriteLine("Gremio venceu mais");
            }
            else if (gInter == gGremio)
            {
                Console.WriteLine("Nao houve vencedor");
            }

    }

}