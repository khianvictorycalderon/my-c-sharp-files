public class ForEachLoop
{
    public static void Main()
    {
        // This is an array
        string[] names =
        {
            "Ana",
            "John",
            "Mark"
        };

        foreach (string name in names)
        {
            Console.WriteLine($"Hello {name}");
        }
    }
}