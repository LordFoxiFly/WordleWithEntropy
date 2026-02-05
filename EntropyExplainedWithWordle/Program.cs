using EntrophyExplainedWithWordle.data;
using EntrophyExplainedWithWordle.src.Entrophy;
using System.Collections.Concurrent;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
namespace testYou
{
    //The base game is a modified version to run the entropy algorithm taken from : https://github.com/CjDave/Wordle_Console 
    class Program
    {
        enum Color { gray, yellow, green }
        enum MessageType { error, info, success }
        private static Entropy entropy;
        //Initialize the parameters of the game
        static void Main(string[] args)
        {
            entropy = new();
            int tries, letter, currentTry;
            string[] words;
            string answer;
            List<char> alreadyUsedChars;
            List<char> pattern = new List<char>();
            void init(int Tries, int Letter)
            {
                tries = Tries;
                letter = Letter;
                currentTry = 0;
                words = WordData.getAllWords();
                answer = setAnswer();
                alreadyUsedChars = new();
            }
            init(6, 5);
            bool correct = false;

            while (!correct && currentTry < tries)
            {
                if (pattern != null) pattern.Clear();
                string temp = entropy.FindBestWord(words.ToList());
                Console.WriteLine(entropy.WordsEntropy.Count);
                printMessage("Enter A Five Letter Word \t Current try is:" + currentTry.ToString() + " ", MessageType.info);
                Console.WriteLine(printList(words, entropy));
                printMessage("Current best guess is:" + temp + $"[{entropy.WordsEntropy[temp]}]", MessageType.info);
                string input = Console.ReadLine().ToLower();
                if (input.Length != 5)
                {
                    printMessage("This is not a five letter word", MessageType.error);
                }
                else if (words.Contains(input))
                {
                    correct = checkWord(input, answer, letter, ref pattern,ref words,  ref alreadyUsedChars);
                    currentTry++;
                }
                else
                {
                    printMessage("Word is not in list", MessageType.error);
                }
            }
            if (correct == false)
            {
                printMessage("Sorry, You Failed, The Word was:", MessageType.info);

                printMessage(answer, MessageType.success);

            }
        }
        //Set A random word
        static string setAnswer()
        {
            Random rnd = new Random();
            int r = rnd.Next(0, WordData.getPopularWords().Length);
            return WordData.getPopularWords()[r];
        }

        //Check A Word
        static bool checkWord(string input, string a, int count, ref List<char> pattern, ref string[] words, ref List<char> alreadyUsedChars)
        {

            if (input == a)//If guess is right
            {
                printMessage(input, MessageType.success);
                printMessage("Congratulations You Won", MessageType.success);
                return true;
            }
            char[] answer = a.ToCharArray();
            char[] inputArray = input.ToCharArray();
            Color color;  //default color
            for (int i = 0; i < count; i++)
            {
                color = Color.gray;
                //If letter is in word
                for (int d = 0; d < answer.Length; d++)
                {
                    if (inputArray[i] == answer[d])
                    {

                        color = d == i ? Color.green : Color.yellow;
                        if (color == Color.green)
                        {
                            answer[d] = ' ';
                            break;
                        }
                    }
                }
                printLetter(color, inputArray[i]);
                pattern.Add(colorToChar(color));
                
            }
            Console.WriteLine();
            Console.WriteLine(new string(pattern.ToArray()));
            Console.WriteLine();
            //Console.WriteLine(printSolutions(input, entropy));
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            words = entropy.removeWords(ref words, input, new string(pattern.ToArray()), ref alreadyUsedChars);
            //Console.WriteLine(printList(words, entropy));
            return false;
        }

        private static char colorToChar(Color color)
        {
            switch (color)
            {
                case Color.green: return 'G';
                case Color.yellow: return 'Y';
                case Color.gray: return 'X';
            }

            return ' ';
        }

        //Print A Letter
        static void printLetter(Color color, char letter)
        {
            switch (color)
            {
                case Color.green:
                    printText(letter.ToString(), ConsoleColor.Green, ConsoleColor.White, false);
                    break;
                case Color.yellow:
                    printText(letter.ToString(), ConsoleColor.Yellow, ConsoleColor.Black, false);
                    break;
                case Color.gray:
                    printText(letter.ToString(), ConsoleColor.Gray, ConsoleColor.Black, false);
                    break;
            }

        }
        //Print Text
        static void printText(string text, ConsoleColor bColor, ConsoleColor fColor, bool isLine)
        {
            Console.BackgroundColor = bColor;
            Console.ForegroundColor = fColor;
            if (isLine)
            {
                Console.WriteLine(text);
            }
            else
            {
                Console.Write(text);
            }
            Console.ResetColor();
        }
        //Print Messages
        static void printMessage(string message, MessageType type)
        {
            switch (type)
            {
                case MessageType.error:
                    printText(message, ConsoleColor.Red, ConsoleColor.White, true);
                    break;
                case MessageType.info:
                    printText(message, ConsoleColor.White, ConsoleColor.Black, true);
                    break;
                case MessageType.success:
                    printText(message, ConsoleColor.Green, ConsoleColor.Black, true);
                    break;
            }
        }

        static string printSolutions(string word, Entropy entropy)
        {
            List<string> solution = entropy.PossibleWords[word];
            ConcurrentDictionary<string, double> entropyWord = entropy.WordsEntropy;
            StringBuilder stringBuilder = new StringBuilder("");
            foreach (string solutionItem in solution) stringBuilder.Append(solutionItem + $" [{entropyWord[solutionItem]} , ");
            return stringBuilder.ToString();
        }

        static string printList(string[] words, Entropy entropy)
        {
            Dictionary<string, double> entropyWord = entropy.WordsEntropy.ToDictionary();
            StringBuilder stringBuilder = new StringBuilder("");
            var sorted = entropyWord.OrderByDescending(kv => kv.Value);
            for (int i = 0; i < 10; i++)
            {
                if (sorted.Count() <= i) break;
                KeyValuePair<string, double> pair = sorted.ElementAt(i);
                stringBuilder.Append(pair.Key + $" [{pair.Value}] , ");
            }

            //To display all of the words and their EntropyMax
            //foreach (KeyValuePair<string, double> pair in sorted) stringBuilder.Append(pair.Key + $" [{pair.Value}] , ");

            //foreach (string word in words) stringBuilder.Append(word + $" [{entropyWord[word]}] , ");
            return stringBuilder.ToString();
        }

    }
}