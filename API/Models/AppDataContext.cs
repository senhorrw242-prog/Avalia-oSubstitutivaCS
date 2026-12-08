using Microsoft.EntityFrameworkCore;

namespace API.Models;

public class AppDataContext : DbContext{

    public DbSet<Pessoa> Pessoas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=JoaoPedro.db");
    }

}