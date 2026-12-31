
using System;

public class Methods
{
    public static void Greet(string? name = null, int? age = 18)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("It seems that you don't have a name, how can I greet you?");
        }
        else if (age == null)
        {
            Console.WriteLine($"Hello {name}, I don't know how old you are!");
        }
        else if (age < 0)
        {
            Console.WriteLine($"Hello {name}, you can't have a negative age!");
        }
        else
        {
            Console.WriteLine($"Hello {name}, you are {age} years old!");
        }
    }

    public static void Main()
    {
        Greet("John Doe", 18);
        Greet();
        Greet("Jane Doe", null);
        Greet("Peter", -5);
    }
}