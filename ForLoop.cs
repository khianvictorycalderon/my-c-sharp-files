public class ForLoop
{
    public static void Main(string[] args)
    {
        int item = 1;
        for (int i = 1; i <= 15; i++)
        {
            Console.WriteLine($"iteration = {i}, exponentation = {item}");
            item *= 2;
        }

    }
}