using System;

namespace ConsoleApp1;

public class Class1
{

    static int input()
    {
        Console.WriteLine("Angiv et tal og jeg tæller fra dit tal op til 100: ");
        int x = Convert.ToInt16(Console.ReadLine());
        return x;
    }
    static void Main(string[] args)
    {
        int y = input();
        while(y <= 100)
        {
            Console.WriteLine("{0}", y);
            y++;
        }
    }
}


