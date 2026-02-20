using System;
using System.Collections.Generic;

public class InteractiveMenu
{
    public static void Main(string[] args)
    {
        string[] menuItems = { "Add New Data", "View All Data", "Edit Data", "Delete Data", "Exit" };
        int selectedIndex = 0;
        bool menuOpen = true;
        

        Console.CursorVisible = false; // Hide the cursor for a cleaner look

        while (menuOpen)
        {
            Console.Clear();
            Console.WriteLine("Welcome to the CRUD Terminal Program!\n");
            Console.WriteLine("Please select an option:\n");

            for (int i = 0; i < menuItems.Length; i++)
            {
                if (i == selectedIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(" >> " + menuItems[i] + " <<");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("    " + menuItems[i]);
                }
            }

            ConsoleKeyInfo keyInfo = Console.ReadKey(true); // 'true' hides the key from the console

            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow:
                    selectedIndex--;
                    if (selectedIndex < 0)
                    {
                        selectedIndex = menuItems.Length - 1; // Wrap around to the last item
                    }
                    break;
                case ConsoleKey.DownArrow:
                    selectedIndex++;
                    if (selectedIndex >= menuItems.Length)
                    {
                        selectedIndex = 0; // Wrap around to the first item
                    }
                    break;
                case ConsoleKey.Enter:
                    menuOpen = false; // Exit the loop when Enter is pressed
                    break;
            }
        }

        Console.Clear();
        Console.CursorVisible = true; // Show cursor again
        Console.WriteLine($"You selected: {menuItems[selectedIndex]}");

        // Here you would call your CRUD functions based on selectedIndex
        // For example:
        switch (selectedIndex)
         {
             case 0: Console.WriteLine("test1"); break;
             case 1: Console.WriteLine("test2"); break;
             case 2: Console.WriteLine("test3"); break;
             case 3: Console.WriteLine("test4"); break;
             case 4: Console.WriteLine("Exiting program. Goodbye!"); break;
         }

        Console.WriteLine("\nPress any key to finish...");
        Console.ReadKey();
    }
}

