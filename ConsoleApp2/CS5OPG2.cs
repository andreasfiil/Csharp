using System;
using System.Formats.Asn1;
using System.IO;

namespace ConsoleApp1;

public class Class1
{
    
    static void Main(string[] args)
    {
        string dato = DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss");
        string text = " - program started\n";
        string log = dato + text;
        File.AppendAllText("log.txt", log);

    }
}

