using System;

class orchbearingNumbers {
    public static void Main(String[] args) {
        int number = Convert.ToInt32(Console.ReadLine());
        // Don't touch above this line
        // Write code here
        
        if (number > 0)
        {
            Console.WriteLine("The number is positive");
        }
        else if (number < 0)
        {
            Console.WriteLine("The number is negative");
        }
        else
        {
            Console.WriteLine("The number is zero");
        }

    }
}