using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordProcessor.Core.Services
{
    public class DataStructureDemo
    {
        private readonly List<string> _words;

        public DataStructureDemo()
        {
            // Load large word list
            _words = LoadWords();
        }

        private List<string> LoadWords()
        {
            // Simulating large dataset
            var words = new List<string>();
            for (int i = 0; i < 100000; i++)
            {
                words.Add($"word{i}");
            }
            return words;
        }

        /// <summary>
        /// IEnumerable: In-memory querying, deferred execution
        /// Good for: LINQ to Objects
        /// </summary>
        public void DemonstrateIEnumerable()
        {
            IEnumerable<string> query = _words
                .Where(w => w.StartsWith("word1"))
                .Take(10);

            // TODO: Add logging to see when execution happens
            Console.WriteLine("Query defined (not executed yet)");

            // Execution happens here
            foreach (var word in query)
            {
                Console.WriteLine(word);
            }
        }

        /// <summary>
        /// IQueryable: Expression trees, can be translated to SQL
        /// Good for: Entity Framework queries
        /// </summary>
        public void DemonstrateIQueryable()
        {
            // TODO: Show how IQueryable builds expression trees
            // This would be used with EF Core to translate to SQL

            IQueryable<string> query = _words.AsQueryable()
                .Where(w => w.StartsWith("word1"))
                .Take(10);

            // INTERVIEW QUESTION: When would you use IQueryable over IEnumerable?
        }

        /// <summary>
        /// IObservable: Push-based async streams (like Redux Observable)
        /// Good for: Event streams, real-time data
        /// </summary>
        public void DemonstrateIObservable()
        {
            // TODO: Create an observable that emits words every 100ms
            // Use System.Reactive.Linq (Rx.NET)

            var observable = Observable.Interval(TimeSpan.FromMilliseconds(100))
                .Select(i => $"word{i}")
                .Take(10);

            // Subscribe to the stream
            observable.Subscribe(
                onNext: word => Console.WriteLine($"Received: {word}"),
                onCompleted: () => Console.WriteLine("Stream completed")
            );

            // INTERVIEW QUESTION: How is IObservable different from IEnumerable?
            // Answer: Pull vs Push model
        }

        /// <summary>
        /// Performance comparison: List vs HashSet vs Dictionary
        /// </summary>
        public void CompareCollections()
        {
            const int iterations = 10000;
            var random = new Random();

            // Setup
            var list = Enumerable.Range(0, 10000).ToList();
            var hashSet = new HashSet<int>(list);
            var dictionary = list.ToDictionary(x => x, x => x);

            // TODO: Measure lookup performance for each collection type
            // Use Stopwatch to measure time

            // List lookup: O(n)
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                var contains = list.Contains(random.Next(10000));
            }
            sw.Stop();
            Console.WriteLine($"List lookups: {sw.ElapsedMilliseconds}ms");

            // TODO: Add HashSet lookup measurement (O(1))
            // TODO: Add Dictionary lookup measurement (O(1))

            // INTERVIEW QUESTION: Explain the time complexity differences
        }
    }
}
