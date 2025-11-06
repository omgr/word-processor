using System.Diagnostics;
using WordProcessor.Core.Interfaces;
using WordProcessor.Core.Models;

namespace WordProcessor.Core.Services{
    public class WordService : IWordService{
        public string SortWord(string word){
            var charArray = word.ToLower().ToCharArray();
            Array.Sort(charArray);

            return new string(charArray);
        }

        public List<string> FindSubWords(string word,HashSet<string> dictionary) {

            return GetSubWordsOrAnagrams(word, dictionary);
        }

        public List<string> FindAnagrams(string word, HashSet<string> dictionary) {

                return GetSubWordsOrAnagrams(word,dictionary,true);
        }

        public WordResults ProcessWord(string word, HashSet<string> dictionary)
        {
            var stopwatch = Stopwatch.StartNew();
            
            var result = new WordResults
            {
                OriginalWord = word,
                SortedWord = SortWord(word),
                Anagrams = FindAnagrams(word, dictionary),
                SubWords = FindSubWords(word, dictionary)
            };
            
            stopwatch.Stop();
            result.ProcessingTimeMs = (int)stopwatch.ElapsedMilliseconds;
            
            return result;
        }

        private List<string> GetSubWordsOrAnagrams(string word, HashSet<string> dictionary, bool findAnagrams = false) {

            int[] wordFrequencyMap = new int[26];
            foreach (char c in word.ToLower())
            {
                wordFrequencyMap[c - 'a'] += 1;
            }

            var words = new List<string>();

            foreach (string w in dictionary)
            {
                if (findAnagrams && w.Length != word.Length) continue;
                int[] localWordFrequencyMap = new int[26];
                bool shouldKeep = true;
                foreach (char c in w.ToLower())
                {
                    localWordFrequencyMap[c - 'a'] += 1;
                    if (localWordFrequencyMap[c - 'a'] > wordFrequencyMap[c - 'a'])
                    {
                        shouldKeep = false;
                        break;
                    }
                }
                if (shouldKeep) words.Add(w);
            }

            return words;

        }


    }
}