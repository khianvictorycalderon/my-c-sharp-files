using System.Security.Cryptography.X509Certificates;

class ConvertingInput
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        string input = Console.ReadLine();

        float num; // Nah I want to declare it first

        if (float.TryParse(input, out num)) 
        {
            int age = (int)num;
            Console.WriteLine($"Your age is {age}");
        }
        else
        {
            Console.WriteLine("Invalid input!");
        }

    }
}