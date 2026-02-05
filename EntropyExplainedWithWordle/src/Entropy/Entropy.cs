using System.Collections.Concurrent;

namespace EntrophyExplainedWithWordle.src.Entrophy
{
    internal class Entropy
    {
        private ConcurrentDictionary<string, List<string>> possibleWords = new();
        private ConcurrentDictionary<string, double> wordsEntropy = new();
        public ConcurrentDictionary<string, List<string>> PossibleWords { get => possibleWords; set => possibleWords = value; }
        public ConcurrentDictionary<string, double> WordsEntropy { get => wordsEntropy; set => wordsEntropy = value; }

        public Entropy() { }

        /// <summary>
        /// Removes all Words that cant be possible anymore
        /// </summary>
        /// <param name="words">The old words</param>
        /// <param name="word">the users guess word</param>
        /// <param name="patternOfWord">pattern of <paramref name="word"/></param>
        /// <param name="alrUsedChars"></param>
        /// <returns></returns>
        public string[] removeWords(ref string[] words, string word, string patternOfWord, ref List<char> alrUsedChars)
        {
            List<string> newWords = new List<string>();
            List<char> alrUsedCharsList = alrUsedChars;
            // Loop through each word if it can  be removed
            foreach (string current in words) {
                bool isGoodWord = true;
                for (int i = 0; i < 5; i++)
                {
                    
                    if (current[i] != word[i] && patternOfWord[i] == 'G')
                    {
                        isGoodWord = false;
                        break;
                    }
                    if (patternOfWord[i] == 'G') continue;
                    if (patternOfWord[i] == 'X' && !alrUsedCharsList.Contains(word[i]))
                    {
                        alrUsedCharsList.Add(word[i]);
                    }
                    if (patternOfWord[i] == 'X' && alrUsedCharsList.Contains(current[i]))
                    {
                        isGoodWord = false;
                        break;
                    }
                    if (patternOfWord[i] == 'Y')
                    {
                        if (!current.Contains(word[i]) || current[i] == word[i])
                        {
                            isGoodWord = false;
                            break;
                        }
                    }
                }
                //Addes the current word to the newWords when it is possible
                if (isGoodWord) newWords.Add(current);
            }
            alrUsedChars = alrUsedCharsList;
            return newWords.ToArray();
        }

        public string FindBestWord(List<string> words)
        {
            // Variable to set how many Threads should run at the same time. 
            int threadCount = 16;
            List<Thread> threads = new List<Thread>();
            // Initialize variables to track the best word and its entropy score
            WordsEntropy.Clear();
            string bestWord = null;
            double bestEntropy = double.MinValue;
            List<List<String>> listes = new List<List<String>>();
            //Splits the list into threadcount amount of lists
            SplitList(words, out listes, threadCount);
            //Sets up all the threads to get them running. 
            for (int i = 0; i < threadCount; i++)
            {
                //Can on realy rare conditions make issues if the main thread should change copy while the SubThread accses listes.ElementAt(copy).
                int copy = i;
                Thread thread = new Thread(() =>
                {
                    calculateEntropy(ref bestWord, ref bestEntropy, listes.ElementAt(copy),words);
                });
                thread.Name = "Thread: " + copy;
                thread.Start();
                threads.Add(thread);
            }
            foreach (Thread thread in threads)
            {
                thread.Join();
            }
            return bestWord;
        }

        /// <summary>
        /// Splits the List into <paramref name="split"/> amout of Lists
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source">The list that should be split</param>
        /// <param name="output">/>></param>
        /// <param name="split"></param>
        public static void SplitList<T>(List<T> source, out List<List<T>> output, int split)
        {
            List<List<T>> temp = new List<List<T>>();
            int newListCount = source.Count / split;
            int currentCount = 0;
            for (int i = 0; i < split; i++) {
                
                if(i == split - 1 && source.Count % split != 0)
                {
                    // To prevent data lost if the source.Count % split != 0
                    temp.Add(source.GetRange(i * newListCount, source.Count - currentCount));
                    continue;
                }
                Thread current = Thread.CurrentThread;
                
                temp.Add(source.GetRange(i * newListCount, newListCount));
                currentCount +=  newListCount;
               
            }
            output = temp;
            
           
        }


        private void calculateEntropy(ref string bestWord, ref double bestEntropy, List<string> words, List<string> totalWords)
        {
            double currentbest = bestEntropy;
            // Loop through each word as a potential guess
            foreach (var guess in words)
            {
                // Dictionary to group patterns and their counts
                var patternGroups = new Dictionary<string, int>();
                // Compare the guess against every possible solution
                foreach (var solution in totalWords)
                {
                    if (!possibleWords.ContainsKey(guess))
                    {
                        possibleWords[guess] = new List<string>();
                    }
                    possibleWords[guess].Add(solution);
                    // Generate feedback pattern (e.g., "GYYGG")
                    string pattern = GetPattern(guess, solution);

                    // Count how many solutions share this pattern
                    if (!patternGroups.ContainsKey(pattern))
                        patternGroups[pattern] = 0;
                    patternGroups[pattern]++;
                }

                // Calculate entropy for this guess
                double entropy = 0;
                foreach (var count in patternGroups.Values)
                {
                    // Probability of each pattern
                    double p = (double)count / totalWords.Count;

                    // Shannon entropy contribution: -p * log2(p)
                    entropy -= p * Math.Log(p, 2);
                }

                // Update best word if this guess has higher entropy.
                // While to prevent possible data races. 
                while (entropy > currentbest)
                {
                    double orignal = Interlocked.CompareExchange(ref bestEntropy, entropy, currentbest);
                    if (orignal == currentbest)
                    {
                        Interlocked.Exchange(ref bestWord, guess);
                        break;
                    }
                    currentbest = orignal;
                }
                wordsEntropy.TryAdd(guess, entropy);

            }
        }

        private string GetPattern(string guess, string solution)
        {
            // Creates a feedback pattern for Wordle:
            // 'G' = correct letter and position (green)
            // 'Y' = correct letter wrong position (yellow)
            // 'X' = letter not in solution (gray)
            char[] pattern = new char[5];
            for (int i = 0; i < 5; i++)
            {
                if (guess[i] == solution[i]) pattern[i] = 'G';
                else if (solution.Contains(guess[i])) pattern[i] = 'Y';
                else pattern[i] = 'X';
            }
            return new string(pattern);
        }
    }


}

