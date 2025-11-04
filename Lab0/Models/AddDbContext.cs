using Microsoft.EntityFrameworkCore;


namespace Lab0.Models;

public class AddDbContext :DbContext
{
    public DbSet<Contact> Contacts { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(@"Data Source=D:\data\Contacts.db");
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var wsei = new Organization() { Id=100,Name="Wsei",Address="Filipa 187"};
        modelBuilder.Entity<Organization>().HasData(wsei);
        modelBuilder.Entity<Contact>().HasData(
            new Contact
            {
                Id = 1,
                Name = "Jan Kowalski",
                Email = "jan.kowalski@example.com",
                BirthDate = new DateOnly(1990, 5, 12)
                Organization = wsei,
            }
        );
    }

}