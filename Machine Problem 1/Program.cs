using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your name here: ");
        string name = Console.ReadLine()!; // Remove ! if the code doesn't work. It ignores the warning in visual studio but doesn't when used in other languages or sites.
        Console.WriteLine("Welcome, " + name + ". Enjoy learning C#. We hope coding wasn't too hard for you :)");
    }
}



