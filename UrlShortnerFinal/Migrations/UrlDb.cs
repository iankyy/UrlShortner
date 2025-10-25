using Microsoft.EntityFrameworkCore;
using UrlShortnerFinal.Migrations.Models;

namespace UrlShortnerFinal.Migrations;

public class UrlDb : DbContext
{
    public UrlDb(DbContextOptions<UrlDb> options) : base(options) { }
    public DbSet<Url> Urls => Set<Url>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Url>()
            .Property(e => e.Id)
            .UseHiLo("EntityFrameworkHiLoSequence");
    }
}