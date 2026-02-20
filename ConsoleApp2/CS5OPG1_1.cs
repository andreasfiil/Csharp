using System;
using System.Formats.Asn1;
using System.IO;

namespace ConsoleApp1;

public class Class1
{
    
    static void Main(string[] args)
    {
        using (StreamWriter writer = new StreamWriter("data.txt"))
        {
            writer.WriteLine("Navn: Andreas");
            writer.WriteLine(DateTime.Now.ToString("yyyy-MM-dd"));
            writer.WriteLine("balbalablabl");
        }

    }
}

