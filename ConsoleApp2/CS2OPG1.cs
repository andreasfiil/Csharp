using System;

namespace ConsoleApp1;

public class Class1
{
    static string ligeellerulige(int Tal)
    {

            if (Tal%2==0)
                return "lige";
            else
                return "ulige";

    }

    static int input()
    {
        Console.WriteLine("Test af ulige eller lige");
        Console.WriteLine("angiv tal");
        int x = Convert.ToInt16(Console.ReadLine());
        return x;
    }
    static void Main(string[] args)
    {
        Console.WriteLine(ligeellerulige(input()));
    }
}

