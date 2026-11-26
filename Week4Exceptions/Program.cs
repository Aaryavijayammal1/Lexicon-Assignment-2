using System.IO;
using assignments4Part1;

Athlete athlete = new Athlete();

athlete.Sport = "Running";

Console.WriteLine(athlete.Sport);

athlete.Jump();
athlete.Climb();
athlete.Walk();

NumberParser parser = new NumberParser();

var result = parser.ParseNumbers("10,50,abc,20,100");

foreach (int number in result)
{
    Console.WriteLine(number);
}
WordsFileReader reader = new WordsFileReader();

string filePath = Path.Combine(
    AppContext.BaseDirectory,
    "words.txt"
);

WordsFile fileResult = reader.ReadWordsFile(filePath);

Console.WriteLine(fileResult.Message);

foreach (string word in fileResult.Words)
{
    Console.WriteLine(word);
}