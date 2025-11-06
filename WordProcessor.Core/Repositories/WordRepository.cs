using Microsoft.EntityFrameworkCore;
using WordProcessor.Core.Data;
using WordProcessor.Core.Models;
using WordProcessor.Core.Repositories.Interfaces;
using WordProcessor.Core.Services;

namespace WordProcessor.Core.Repositories
{

    public class WordRepository : IWordRepository
    {
        private readonly WordContext _context;
        private WordService _wordService;

        public WordRepository(WordContext context, WordService wordService)
        {
            _context = context;
            _wordService = wordService;
        }

        public async Task<Word> AddWordAsync(string text)
        {
            // TODO: Implement
            // Steps:
            // 1. Check if word already exists
            // 2. Sort the word
            // 3. Find or create AnagramGroup
            // 4. Create Word entity
            // 5. Save to database
            if (!_context.Wrod.Any(x => x.Text == text)) { 
                _wordService.SortWord(text);
            }

            throw new NotImplementedException();
        }

        public async Task<List<Word>> GetAnagramsAsync(string word)
        {
            // TODO: Implement using IQueryable
            // Steps:
            // 1. Sort the input word
            // 2. Find all words with same SortedText
            // 3. Exclude the input word itself

            // INTERVIEW TIP: Explain that this translates to efficient SQL

            throw new NotImplementedException();
        }

        public async Task<List<Word>> GetWordsByLengthAsync(int length)
        {
            // TODO: Simple query - good practice
            throw new NotImplementedException();
        }

        public async Task<bool> WordExistsAsync(string text)
        {
            // TODO: Use AnyAsync for efficiency
            // QUESTION: Why AnyAsync instead of Where().Count() > 0?
            throw new NotImplementedException();
        }
    }
}