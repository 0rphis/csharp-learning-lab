using System;

public class validate {
    public static bool is_valid(string username, string password) {
        if (username == "admin" )
        {
            return true;
        } return username == "user" && password == "qweasd";
        // Write your code below
        
    }

    
    public static void Main(string[] args) {
        string user = Console.ReadLine();
        string pass = Console.ReadLine();
        bool res = is_valid(user, pass);
        Console.WriteLine(res);
    }
}