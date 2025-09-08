using Microsoft.EntityFrameworkCore;
using RManuel.MySQL.EntityFrameworkCore.HiLo.Extensions;
using RManuel.MySQL.EntityFrameworkCore.HiLo.Metadata;

namespace HiLoConsoleSample;

public class SampleContext : DbContext
{
    private readonly string _connectionString = "Server=localhost;Database=hilo_test;User=root;Password=MySQL-Server_8032";

    public DbSet<Order> Orders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySQL(_connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseMySqlHiLo(new HiLoOptions
        {
            BlockSize = 10,
            TableName = "HiLo"
        });
        modelBuilder.Entity<Order>(b =>
        {
            b.UseMySqlHiLoId("HiLo", blockSize: 20);
        });
    }
}
