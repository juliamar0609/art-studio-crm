using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Client> Clients { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>().HasData(
            new Client { Id = 1, Name = "Анна Петрова", Phone = "+79001112233", Course = "Рисование" },
            new Client { Id = 2, Name = "Иван Сидоров", Phone = "+79004445566", Course = "Скульптура" },
            new Client { Id = 3, Name = "Мария Козлова", Phone = "+79007778899", Course = "Фотография" }
        );
    }
}