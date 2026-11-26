using System.IO;

namespace assignments4Part1;

public class WordsFileReader
{
    public WordsFile ReadWordsFile(string filePathParameter)
    {
        WordsFile result = new WordsFile();

        try
        {
            string commaSeparatedText = "";

            using (StreamReader getText = new StreamReader(filePathParameter))
            {
                commaSeparatedText = getText.ReadToEnd();
            }

            result.Words = commaSeparatedText.Split(',');
            result.Success = true;
            result.Message = "Success";
        }
        catch (FileNotFoundException)
        {
            result.Success = false;
            result.Message = "File not found";
        }

        return result;
    }
}