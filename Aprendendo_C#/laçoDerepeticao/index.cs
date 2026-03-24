using System;
class Program
{
    public static void Main(string[] args)
    {
        int sum = 0;
        int number = 1;

        // Your code here
        do
        {
            sum += number;
            Console.WriteLine("Sum is: " + sum);
            
            number+=2;
            Console.WriteLine("Num is: " + number);
        } while (number <= 50);

        // Print the final sum
        Console.WriteLine("Final Sum : " + sum );


        for (int i = 1; i <= 5; i++){
            Console.WriteLine(i);
        }
    }
}