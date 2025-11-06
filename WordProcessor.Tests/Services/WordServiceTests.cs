using FluentAssertions;
using Xunit;
using WordProcessor.Core.Services;

namespace WordProcessor.Tests.Services
{
    public class WordServiceTests
    {
        private readonly WordService _wordService;
        private readonly HashSet<string> _testDictionary;

        public WordServiceTests()
        {
            _wordService = new WordService();
            _testDictionary = new HashSet<string>
            {
                "listen", "silent", "enlist", "inlets",
                "cat", "act", "tac",
                "dog", "god",
                "post", "stop", "tops", "pots"
            };
        }

        [Fact]
        public void SortWord_Alphabetically() {
            var word = "listen";

            var result = _wordService.SortWord(word);

            result.Should().Be("eilnst");
        }

        [Theory]
        [InlineData("listen", new[] {"enlist", "inlets", "cat", "act"}, new[] { "enlist", "inlets" })]
        [InlineData("cat", new[] { "enlist", "inlets", "cat", "act" }, new[] { "cat", "act" })]
        public void FindAnagrams_ShouldFindCorrectAnagrams(string word, string[] wordsList, string[] expected)
        {
            // TODO: Implement test
            // Steps:
            // 1. Act: Call FindAnagrams
            // 2. Assert: Should contain expectedAnagram
            // 3. Assert: Should not contain the original word
            HashSet<string> wordList = new HashSet<string>(wordsList);
            List<string> expectedList = new List<string>(expected);
            var result = _wordService.FindAnagrams(word,wordList);
            result.Should().BeEquivalentTo(expectedList);

        }

    }
}
