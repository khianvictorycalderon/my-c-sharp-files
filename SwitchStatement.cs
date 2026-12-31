public class SwitchStatement
{
    public static void Main(string[] args)
    {
        
        Console.WriteLine("Which one are you? \n a. Smart\n b. Handsome/Beautiful\n c. Both");
        string inp = Console.ReadLine();

        switch (inp)
        {
            case "a":
                Console.WriteLine("Wow, congrats genius!");
                break;
            case "b":
                Console.WriteLine("Hey there, what's up?");
                break;
            case "c":
                Console.WriteLine("What a lucky person");
                break;
            default:
                Console.WriteLine("Maybe you're a robot?");
                break;
        }

    }
}