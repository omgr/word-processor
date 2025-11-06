using WordProcessor.Core.Services;
using WordProcessor.Core.Models;

namespace WordProcessor.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Word Processor Demo ===\n");

            var wordService = new WordService();
            var dictionary = LoadDictionary();

            // Demo 1: Process a word
            Console.WriteLine("Demo 1: Word Processing");
            var result = wordService.ProcessWord("listen", dictionary);
            DisplayResult(result);

            // Demo 2: Duplicate Removal
            Console.WriteLine("\nDemo 2: Duplicate Removal");
            DemoDuplicateRemoval();

            // Demo 3: Data Structure Performance
            //Console.WriteLine("\nDemo 3: Collection Performance");
            //var demo = new DataStructureDemo();
            //demo.CompareCollections();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static HashSet<string> LoadDictionary()
        {
            // TODO: Load from file or create test set
            return new HashSet<string>
            {
                "listen", "silent", "enlist", "inlets",
                "cat", "act", "tac",
                "sit", "its", "list", "slit", "ten", "net"
            };
        }

        static void DisplayResult(WordResults result)
        {
            Console.WriteLine($"Original: {result.OriginalWord}");
            Console.WriteLine($"Sorted: {result.SortedWord}");
            Console.WriteLine($"Anagrams: {string.Join(", ", result.Anagrams)}");
            Console.WriteLine($"Sub-words: {string.Join(", ", result.SubWords)}");
            Console.WriteLine($"Processing time: {result.ProcessingTimeMs}ms");
        }

        static void DemoDuplicateRemoval()
        {
            var list1 = new List<int> { 1, 2, 3, 4, 5,9 };
            var list2 = new List<int> { 4, 5, 6, 7, 8,9,10,11 };

            Console.WriteLine($"List 1: [{string.Join(", ", list1)}]");
            Console.WriteLine($"List 2: [{string.Join(", ", list2)}]");

            var result = DuplicateRemover.RemoveDuplicatesEfficient(list1, list2);
            Console.WriteLine($"Merged (no duplicates): [{string.Join(", ", result)}]");
        }
    }
}