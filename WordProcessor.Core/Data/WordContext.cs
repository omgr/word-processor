using Microsoft.EntityFrameworkCore;
using WordProcessor.Core.Models;

namespace WordProcessor.Core.Data
{
    public class WordContext : DbContext
    {
        public DbSet<Word> Wrod { get; set; }
        public DbSet<AnagramGroup> AnagramGroups { get; set; }

        public WordContext(DbContextOptions<WordContext> options) : base(options) { 

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Word>()
                .HasOne(w => w.AnagramGroup)
                .WithMany(ag => ag.Words)
                .HasForeignKey(w => w.AnagramGroupId);

            modelBuilder.Entity<Word>()
                .HasIndex(w => w.Text);

            modelBuilder.Entity<AnagramGroup>()
                .HasMany(ag => ag.Words);


        }
    }
}
