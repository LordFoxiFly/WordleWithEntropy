namespace EntrophyExplainedWithWordle.data
{
    internal abstract class WordData
    {

        public static string[] getAllWords()
        {
            //Change this to your location of the file
            return getWords("C:\\Users\\Testumgebung\\source\\repos\\EntropyExplainedWithWordle\\EntropyExplainedWithWordle\\data\\words.csv");
        }
        public static string[] getPopularWords()
        {
            //Change this to your location of the file
            return getWords("C:\\Users\\Testumgebung\\source\\repos\\EntropyExplainedWithWordle\\EntropyExplainedWithWordle\\data\\daily_words.csv");
        }

        private static string[] getWords(String path)
        {
            return File.ReadAllLines(path);
        }
    }
}
