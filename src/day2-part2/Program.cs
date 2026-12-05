using System.Text;

class Program
{
    private static readonly string[] colorPath = { "r", "o", "y", "g", "b", "v" };
    static void Main()
    {
        byte[] input = File.ReadAllBytes("./resources/input.txt");
        List<char> charValue = Encoding.ASCII.GetChars(input).ToList();
        charValue.Remove('\n');
        charValue.Remove('\r');
        int result = 0;
        int maxDistance = 0;
        int removeIndex = 0;
        int defautPosition = 0;
        do
        {
            for (int i = 0; i < charValue.Count; i++)
            {
                int distance = EstimateDistance(charValue[i], defautPosition);
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    removeIndex = i;
                }
            }
            result += maxDistance;
            char defaultCharValue = charValue[removeIndex];
            defautPosition = Array.IndexOf(colorPath, defaultCharValue.ToString());
            charValue.RemoveAt(removeIndex);
            maxDistance = 0;
        } while (charValue.Count > 0);



        Console.WriteLine($"The result day 2 part 2 is: {result}");
    }

    private static int EstimateDistance(char value, int defautPosition)
    {
        string oldValue = colorPath[defautPosition];
        int gap = 0;
        do
        {
            if (defautPosition >= colorPath.Length)
            {
                defautPosition = 0;
            }
            if (defautPosition >= colorPath.Length)
            {
                defautPosition = 0;
            }
            if (colorPath[defautPosition] == value.ToString() && oldValue != colorPath[defautPosition])
            {
                break;
            }
            oldValue = colorPath[defautPosition];
            defautPosition++;
            gap++;
        } while (true);
        return gap;
    }
}