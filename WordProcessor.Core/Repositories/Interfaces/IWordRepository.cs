using WordProcessor.Core.Models;

namespace WordProcessor.Core.Repositories.Interfaces
{
    public interface IWordRepository
    {
        Task<Word> AddWordAsync(string text);
        Task<List<Word>> GetAnagramsAsync(string word);
        Task<List<Word>> GetWordsByLengthAsync(int length);
        Task<bool> WordExistsAsync(string text);
    }
}
