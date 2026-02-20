using System;
using System.Formats.Asn1;
using System.IO;

namespace ConsoleApp1;

public class Class1
{
    
    static void Main(string[] args)
    {
        var products = new List<(string Name, int Price, bool Lager)>
        {
          ("mayo", 20, true),  
          ("æg", 200, false),
          ("brød", 10, true),
          ("skyr", 22, false),
          ("kost", 1111, true)
        };
        using (StreamWriter writer = new StreamWriter("products.csv"))
        {
            writer.WriteLine("Name, Price, LagerStatus\n");
            foreach (var product in products)
        {
            writer.WriteLine($"{product.Name},{product.Price},{product.Lager}");
        }
        }

    }
}

