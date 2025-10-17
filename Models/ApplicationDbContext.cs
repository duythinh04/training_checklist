using Microsoft.EntityFrameworkCore;

namespace training_checklist.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Store> Stores => Set<Store>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Checklist> Checklists => Set<Checklist>();
        public DbSet<ChecklistItem> ChecklistItems => Set<ChecklistItem>();
        public DbSet<StoreResponse> StoreResponses => Set<StoreResponse>();
        public DbSet<ResponseImage> ResponseImages => Set<ResponseImage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

            modelBuilder.Entity<Store>()
                .HasOne(s => s.User)
                .WithOne(u => u.Store)
                .HasForeignKey<User>(u => u.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChecklistItem>()
                .HasOne(ci => ci.StoreResponse)
                .WithOne(sr => sr.ChecklistItem)
                .HasForeignKey<StoreResponse>(sr => sr.ChecklistItemId);

            modelBuilder.Entity<ResponseImage>()
                .HasOne(ri => ri.StoreResponse)
                .WithMany(sr => sr.Images)
                .HasForeignKey(ri => ri.StoreResponseId);
        }
    }
}



