using Microsoft.EntityFrameworkCore;
using InvestSmart.API.Models;

namespace InvestSmart.API.Data;

public class AppDbContext : DbContext
{
    public DbSet<Investimento> Investimentos { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Investimento>()
            .Property(i => i.ValorInicial)
            .HasPrecision(18, 2);
    }
}