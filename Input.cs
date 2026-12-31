class Input
{
    static void Main()
    {
        Console.WriteLine("Enter your name: ");
        string name = Console.ReadLine(); // Input

        // Validation if input is null
        if (string.IsNullOrWhiteSpace(name)) name = "Unknown";

        Console.WriteLine($"Hello {name}");
    }
}