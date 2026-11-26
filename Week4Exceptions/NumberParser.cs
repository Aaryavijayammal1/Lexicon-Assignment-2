using System.Collections.Generic;
using System.Linq;
namespace assignments4Part1;

public class NumberParser
{
    public List<int> ParseNumbers(string input)
    {
        string[] values = input.Split(',');
        List<int> numbers = new List<int>();
        foreach (string value in values)
        {
            try
            {
                int number = int.Parse(value);
                numbers.Add(number);
            }
            catch (FormatException)
            {
                Console.WriteLine("Entry discarded");
            }
        }

// Return AFTER foreach
        return numbers.OrderByDescending(number => number).ToList();
    }
}