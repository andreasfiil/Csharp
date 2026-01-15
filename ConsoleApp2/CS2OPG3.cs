using System;
using System.Runtime.Intrinsics.Arm;

namespace ConsoleApp1;

class MAT
{
    public void plus(double x, double y)
    {
        double z = x + y;
        Console.WriteLine("Plusser dine tal {0} & {1}", x, y);
        Console.WriteLine(z);
    }
    public void plus(string x, string y)
    {
        string z = x + y;
        Console.WriteLine("Plusser dine ord {0} & {1}", x, y);
        Console.WriteLine(z);
    }

    public void minus(double x, double y)
    {
        double z = x - y;
        Console.WriteLine("minus dine tal {0} & {1}", x, y);
        Console.WriteLine(z);
    }
    public void minus(string x, string y)
    {
        double lenght1 = x.Length;
        double lenght2 = y.Length;
        double z = lenght1 - lenght2;
        Console.WriteLine("minus længden af dine ord {0} & {1}", x, y);
        Console.WriteLine(z);
    }
    public void gange(double x, double y)
    {
        double z = x * y;
        Console.WriteLine("ganger dine tal {0} & {1}", x, y);
        Console.WriteLine(z);
    }
    public void gange(string x, string y)
    {
        double lenght1 = x.Length;
        double lenght2 = y.Length;
        double z = lenght1 * lenght2;
        Console.WriteLine("ganger længden af dine ord {0} & {1}", x, y);
        Console.WriteLine(z);
    }
        public void dividere(double x, double y)
    {
        double z = x / y;
        Console.WriteLine("dividere dine tal {0} & {1}", x, y);
        Console.WriteLine(z);
    }
    public void dividere(string x, string y)
    {
        double lenght1 = x.Length;
        double lenght2 = y.Length;
        double z = lenght1 / lenght2;
        Console.WriteLine("dividere længden af dine ord {0} & {1}", x, y);
        Console.WriteLine(z);
    }
}
public class Class1
{
/*
    static string inputs()
    {
        Console.WriteLine("Angiv første værdi: ");
        string inputx = Console.ReadLine();
        Console.WriteLine("Angiv anden værdi: ");
        string inputy = Console.ReadLine();


        return (inputx , inputy);
    }

*/
    static void Main(string[] args)
    {
        bool repeat = true;
        string option;
        
        do
        {
           Console.WriteLine();
           Console.WriteLine("MATEMATIK PROGRAMMET");
           Console.WriteLine("Vælg matematisk operatør:");
           Console.WriteLine();
           Console.WriteLine("+ | Addition");
           Console.WriteLine("- | Subtraction");
           Console.WriteLine("* | Multiplication");
           Console.WriteLine("/ | Division");
           Console.WriteLine("q | Afslut");
           option = Console.ReadLine();

           switch (option)
            {
                case "+":
                MAT regner = new MAT();
                
                Console.WriteLine("Angiv første værdi: ");
                string inputx = Console.ReadLine();
                Console.WriteLine("Angiv anden værdi: ");
                string inputy = Console.ReadLine();

                if (double.TryParse(inputx, out double x) &&
                    double.TryParse(inputy, out double y))                    
                    {
                        regner.plus(x, y);
                    }
                else
                    {
                      regner.plus(inputx, inputy);  
                    }
                    break;
                
                case "-":
                MAT regner2 = new MAT();

                Console.WriteLine("Angiv første værdi: ");
                string input2x = Console.ReadLine();
                Console.WriteLine("Angiv anden værdi: ");
                string input2y = Console.ReadLine();

                if (double.TryParse(input2x, out double x2) &&
                    double.TryParse(input2y, out double y2))                    
                    {
                        regner2.minus(x2, y2);
                    }
                else
                    {
                      regner2.minus(input2x, input2y);  
                    }
                    break;
                
                case "*":
                MAT regner3 = new MAT();

                Console.WriteLine("Angiv første værdi: ");
                string input3x = Console.ReadLine();
                Console.WriteLine("Angiv anden værdi: ");
                string input3y = Console.ReadLine();

                if (double.TryParse(input3x, out double x3) &&
                    double.TryParse(input3y, out double y3))                    
                    {
                        regner3.gange(x3, y3);
                    }
                else
                    {
                      regner3.gange(input3x, input3y);  
                    }
                    break;

                case "/":
                MAT regner4 = new MAT();

                Console.WriteLine("Angiv første værdi: ");
                string input4x = Console.ReadLine();
                Console.WriteLine("Angiv anden værdi: ");
                string input4y = Console.ReadLine();

                if (double.TryParse(input4x, out double x4) &&
                    double.TryParse(input4y, out double y4))                    
                    {
                        regner4.dividere(x4, y4);
                    }
                else
                    {
                      regner4.dividere(input4x, input4y);  
                    }
                    break;
                case "q":
                    repeat = false;
                    break;

            }
        }
        while(repeat);
    }
}


