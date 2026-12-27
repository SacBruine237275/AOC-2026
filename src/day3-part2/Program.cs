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

        Console.WriteLine($"The result day 3 part 2 is: {result}");
    }

    private static int searchNewHash(List<List<char>> input, int defaultLine, int defaultColumn, int result)
    {
        var distance = 0;
        for (var line = defaultLine; line < input.Count; line++)
        {
            for (var column = defaultColumn + 1; column < input[defaultLine].Count; column++)
            {
                distance++;
                var element = input[line][column];
                if (element == '#')
                {
                    var newHashLine = line - defaultLine;
                    var newHashColumn = column - defaultColumn;

                    var hashC = isHash(input, line + newHashColumn, column - newHashLine);
                    var hashD = isHash(input, defaultLine + newHashColumn, defaultColumn - newHashLine);
                    if (hashC && hashD)
                        result++;
                }
            }
        }
        return result;
    }

    private static bool isHash(List<List<char>> input, int line, int column)
    {
        if (line < 0 || line >= input.Count)
        {
            return false;
        }

        var row = input[line];

        if (column < 0 || column >= row.Count)
        {
            return false;
        }

        return row[column] == '#';
    }
}