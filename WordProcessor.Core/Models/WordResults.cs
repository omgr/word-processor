namespace WordProcessor.Core.Models
{
    public class WordResults{
        public string OriginalWord { get; set; }
        public string SortedWord { get; set; }
        public List<string> Anagrams { get; set; }
        public List<string> SubWords {get; set; }
        public int ProcessingTimeMs { get; set; }
    }
}