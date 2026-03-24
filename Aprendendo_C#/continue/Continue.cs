using System;

public class Continue {
    public static void Main(string[] args) {
        for (int i = 1; i <= 20; i++) {
            if (i == 1)
                {
                    continue;
                } else if ( i % 2 == 1)
                {
                    continue;
                }
            Console.WriteLine(i);
        }
    }
}