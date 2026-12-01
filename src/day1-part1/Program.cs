class Program
{
    static void Main()
    {
        string[] lines = File.ReadAllLines("./resources/input.txt");
        Dictionary<int,int> numberDictionary = new Dictionary<int,int>();
        foreach (string line in lines)
        {
            var number = int.Parse(line);
            try
            {
                numberDictionary.Add(number, 1);
            }
            catch(ArgumentException)
            {
                numberDictionary[number]++;
            }
        }
        var top3 = numberDictionary.OrderByDescending(x => x.Value).Take(3).ToArray();
        var result = top3[0].Key * top3[1].Key * top3[2].Key;
        Console.WriteLine($"The result day 1 question 1 is: {result}");
    }
}