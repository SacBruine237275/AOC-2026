using System.Text;

class Program
{
    private static readonly string[] colorPath = { "r", "o", "y", "g", "b", "v" };
    static void Main()
    {
        byte[] input = File.ReadAllBytes("./resources/input.txt");
        int result = 0;
        int i = 0;
        string oldValue = colorPath[0];
        foreach(var byteValue in input)
        {
            int gap = 0;
            string value = Encoding.ASCII.GetString(new byte[] { byteValue });
            if (value == "\r")
                break;
            do
            {
                if (i >= colorPath.Length)
                {
                    i = 0;
                }
                if (colorPath[i] == value && oldValue != colorPath[i])
                {
                    result += gap;
                    oldValue = colorPath[i];
                    break;
                }
                oldValue = colorPath[i];
                i++;
                gap++;
            } while (true);

        }

        Console.WriteLine($"The result day 2 part 1 is: {result}");
    }
}