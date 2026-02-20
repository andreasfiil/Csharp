using System;
using System.Formats.Asn1;
using System.Xml;
using System.XML;

namespace ConsoleApp1;

public class Class1
{
    
    static void Main(string[] args)
    {
        using (XmlWriter writer = XmlWriter.Create("person.xml"))
        {
            writer.WriteStartDocument();
            writer.WriteStartElement("Person");
            
        
        }

    }
}

