using Microsoft.EntityFrameworkCore;
using Lab0.Models;

namespace Lab0.Models;

public class AppDbContext: DbContext
{
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Organization> Organization { get; set; }
    public DbSet<EmployeeModel> Employees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=app.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contact>()
            .HasData(
                new Contact()
                {
                    Id = 1,
                    Email = "adam@wsei.edu.pl",
                    Name = "Adam"
                },
                new Contact()
                {
                    Id = 2,
                    Email = "ewa@wsei.edu.pl",
                    Name = "Ewa"
                },
                new Contact()
                {
                    Id = 3,
                    Email = "karol@op.pl",
                    Name = "Karol"
                }
            );

        modelBuilder.Entity<Organization>()
            .HasData(
                new Organization()
                {
                    Id = 101,
                    Name = "WSEI",
                    Address = "Św. Filipa 17, Kraków"
                    
                },
                new Organization()
                {
                    Id = 102,
                    Name = "PKP",
                    Address = "Polska"
                    
                }
            );
        modelBuilder.Entity<EmployeeModel>()
            .HasData(
                new EmployeeModel
                {
                    Id = 2,
                    FirstName = "Jan",
                    LastName = "Kowalski",
                    PESEL = "90010112345",
                    Position = "Kierownik",
                    Department = "Administracja",
                    HireDate = new DateTime(2015, 4, 12),
                    TerminationDate = null
                },
                new EmployeeModel
                {
                    Id = 3,
                    FirstName = "Anna",
                    LastName = "Nowak",
                    PESEL = "92031554321",
                    Position = "Specjalista ds. HR",
                    Department = "Zasoby Ludzkie",
                    HireDate = new DateTime(2019, 8, 1),
                    TerminationDate = null
                }
            );
    }
    
}