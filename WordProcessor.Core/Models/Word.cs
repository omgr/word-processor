using System.ComponentModel.DataAnnotations;

namespace WordProcessor.Core.Models
{
    public class Word
    {
        [Key]
        public string Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Text { get; set; }

        [MaxLength(100)]
        public string SortedText { get; set; }

        public int Length { get; set; }
        
        public DateTime CreateAt { get; set; }

        public int? AnagramGroupId { get; set; }

        public AnagramGroup AnagramGroup { get; set; }
    }

    public class AnagramGroup {
        [Key]
        public string Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string SortedKey { get; set; }

        public List<Word> Words { get; set; } = new List<Word> ();
    }
}
