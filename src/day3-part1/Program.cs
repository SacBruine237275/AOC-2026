using System.Text;

class Program
{
    static void Main()
    {
        var result = 0;

        var input = File.ReadAllLines("./resources/input.txt").Select(l => l.ToList()).ToList();

        for (var line = 0; line < input.Count; line++)
        {
            for (var column = 0; column < input[line].Count; column++)
            {
                var element = input[line][column];
                if (element == '#')
                {
                    result = searchNewHash(input, line, column, result);
                }
            }
        }

        Console.WriteLine($"The result day 3 part 1 is: {result}");
    }

    private static int searchNewHash(List<List<char>> input, int defaultLine, int defaultColumn, int result)
    {
        var distance = 0;
        for (var column = defaultColumn + 1; column < input[defaultLine].Count; column++)
        {
            distance++;
            var element = input[defaultLine][column];
            if (element == '#')
            {
                int line = defaultLine + distance;

                if (line < input.Count)
                {
                    var row = input[line];

                    if (row[defaultColumn] == '#' && row[column] == '#')
                    {
                        result++;
                    }
                }
            }
        }
        return result;
    }
}