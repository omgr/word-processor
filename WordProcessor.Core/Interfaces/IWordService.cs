using WordProcessor.Core.Models;

namespace WordProcessor.Core.Interfaces{
    public interface IWordService{
        string SortWord(string word);
        List<string> FindSubWords(string word, HashSet<string> dictionary);
        List<string> FindAnagrams(string word, HashSet<string> dictionary);
        WordResults ProcessWord(string word, HashSet<string> dictionary);
    }
}