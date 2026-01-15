using System;

namespace ConsoleApp1;

public class Class1
{
    static void Main(string[] args)
    {
        double penge = 117.50;
        string x = "Jeg har kun ";
        string y = " kr. i banken";
        Console.ForegroundColor = ConsoleColor.Green;
        System.Console.WriteLine(x + "\r\n" + penge + y);
    }
}

