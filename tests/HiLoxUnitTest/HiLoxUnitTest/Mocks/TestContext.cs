using Microsoft.EntityFrameworkCore;
using RManuel.MySQL.EntityFrameworkCore.HiLo.Extensions;
using RManuel.MySQL.EntityFrameworkCore.HiLo.Metadata;

namespace HiLoxUnitTest.Mocks;

public class TestContext : DbContext
{
    private readonly string _connectionString = "Server=localhost;Database=hilo_test;User=root;Password=MySQL-Server_8032";

    public DbSet<Order> Orders => Set<Order>();

    public TestContext(DbContextOptions<TestContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseMySQL(_connectionString); ;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuración HiLo simulada en InMemory
        modelBuilder.UseMySqlHiLo(new HiLoOptions
        {
            BlockSize = 5,
            TableName = "hiLo"
        });

        modelBuilder.Entity<Order>(b =>
        {
            b.UseMySqlHiLoId();
        });
    }
}