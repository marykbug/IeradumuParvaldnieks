using Microsoft.EntityFrameworkCore;

namespace IeradumuParvaldnieksInfrastructure
{
    public class IeradumuDbContext : DbContext
    {
        public IeradumuDbContext(
            DbContextOptions<IeradumuDbContext> options)
            : base(options)
        {
        }
        public DbSet<IeradumsEntity> Ieradumi { get; set; }
        public DbSet<IeradumaIzpildeEntity> IeradumaIzpildes { get; set; }
        public DbSet<IeradumaNedelasDienaEntity> IeradumaNedelasDienas { get; set; }
        public DbSet<LietotajsEntity> Lietotaji { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Lietotajs
            modelBuilder.Entity<LietotajsEntity>()
                .HasKey(l => l.Id);

            modelBuilder.Entity<LietotajsEntity>()
                .Property(l => l.Lietotajvards)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<LietotajsEntity>()
                .HasIndex(l => l.Lietotajvards)
                .IsUnique();

            modelBuilder.Entity<LietotajsEntity>()
                .Property(l => l.ParolesHash)
                .IsRequired();

            // Ieradums
            modelBuilder.Entity<IeradumsEntity>()
                .HasKey(i => i.Id);
            modelBuilder.Entity<IeradumsEntity>()
                .Property(i => i.Nosaukums)
                .IsRequired()
                .HasMaxLength(100);
            modelBuilder.Entity<IeradumsEntity>()
                .Property(i => i.LietotajsID)
                .IsRequired();
            // Ieraduma izpilde
            modelBuilder.Entity<IeradumaIzpildeEntity>()
                .HasKey(i => i.Id);
            modelBuilder.Entity<IeradumaIzpildeEntity>()
                .HasOne(i => i.Ieradums)
                .WithMany(i => i.Izpildes)
                .HasForeignKey(i => i.IeradumsID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<IeradumaIzpildeEntity>()
                .HasIndex(i => new
                {
                    i.IeradumsID,
                    i.Datums
                })
                .IsUnique();
            // Ieraduma nedēļas dienas
            modelBuilder.Entity<IeradumaNedelasDienaEntity>()
                .HasKey(i => new
                {
                    i.IeradumsID,
                    i.Diena
                });
            modelBuilder.Entity<IeradumaNedelasDienaEntity>()
                .HasOne(i => i.Ieradums)
                .WithMany(i => i.NedelasDienas)
                .HasForeignKey(i => i.IeradumsID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}