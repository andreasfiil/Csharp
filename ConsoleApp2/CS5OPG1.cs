using System;
using System.Formats.Asn1;
using System.IO;

namespace ConsoleApp1;

public class Class1
{
    
    static void Main(string[] args)
    {
        string dato = DateTime.Now.ToString("yyyy-MM-dd");
        string[] lines =
        {
            "Andreas",
            dato,
            "kort besked"
        };
        File.WriteAllLines("lines.txt", lines);

    }
}

