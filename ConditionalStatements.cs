public class ConditionalStatement
{
    public static void Main(string[] args)
    {
        Console.Write("Enter your age: ");
        string inp = Console.ReadLine();
        string output = "";

        if (float.TryParse(inp, out float num))
        {
            // Converts the float to int data type
            int age = (int)num;

            if (age < 0)
            {
                output = "Bro, you're from the future!";
            }
            else if (age <= 12)
            {
                output = "You are a child";
            }
            else if (age <= 17)
            {
                output = "You are a teenager";
            }
            else if (age <= 29)
            {
                output = "You are a young adult";
            }
            else if (age <= 59)
            {
                output = "You are an adult";
            }
            else if (age <= 120)
            {
                output = "You are a senior citizen";
            }
            else
            {
                output = "You are an immortal being";
            }

            Console.WriteLine(output);
        }
        else
        {
            Console.WriteLine("Invalid input!");
        }
    }
}