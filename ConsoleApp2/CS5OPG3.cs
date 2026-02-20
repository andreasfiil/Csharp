using System;
using System.Formats.Asn1;
using System.IO;

namespace ConsoleApp1;

public class Class1
{
    
    static void Main(string[] args)
    {
        using (StreamWriter writer = new StreamWriter("numbers.txt"))
        {
            for (int i = 1; i <= 10; i++)
        {
            writer.WriteLine(i);
        }
        }

    }
}

