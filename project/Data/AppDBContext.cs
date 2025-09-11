using Microsoft.EntityFrameworkCore;
using MyProject.Models;

namespace MyProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // DbSets
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Note> Notes { get; set; } = null!;
        public DbSet<Tag> Tags { get; set; } = null!;
        public DbSet<NoteTag> NoteTags { get; set; } = null!;
        public DbSet<Attachment> Attachments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Many-to-many: Note <-> Tag
            modelBuilder.Entity<NoteTag>().HasKey(nt => new { nt.NoteId, nt.TagId });

            modelBuilder
                .Entity<NoteTag>()
                .HasOne(nt => nt.Note)
                .WithMany(n => n.NoteTags)
                .HasForeignKey(nt => nt.NoteId);

            modelBuilder
                .Entity<NoteTag>()
                .HasOne(nt => nt.Tag)
                .WithMany(t => t.NoteTags)
                .HasForeignKey(nt => nt.TagId);

            // One-to-one: Note <-> Attachment
            modelBuilder
                .Entity<Note>()
                .HasOne(n => n.Attachment)
                .WithOne(a => a.Note)
                .HasForeignKey<Attachment>(a => a.NoteId);
        }
    }
}
