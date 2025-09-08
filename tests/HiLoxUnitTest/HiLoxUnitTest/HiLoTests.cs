using HiLoxUnitTest.Mocks;
using Microsoft.EntityFrameworkCore;

namespace HiLoxUnitTest;

public class HiLoTests
{
    [Fact]
    public void LongOrder_Should_Assign_Id()
    {
        var options = new DbContextOptionsBuilder<TestContext>().Options;

        using var context = new TestContext(options);
        // Crear base de datos si no existe
        context.Database.ExecuteSqlRaw(@"
            CREATE DATABASE IF NOT EXISTS hilo_test;
            USE hilo_test;
        ");
        // Crear tabla HiLo
        context.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS hiLo (
                EntityName VARCHAR(128) NOT NULL PRIMARY KEY,
                NextHi BIGINT NOT NULL
            );
        ");
        // Crear tabla LongOrders directamente
        context.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS long_orders (
                Id BIGINT NOT NULL PRIMARY KEY,
                Name VARCHAR(255) NOT NULL
            );
        ");


        var order = new LongOrder { Name = "Test order" };

        context.LongOrders.Add(order);
        context.SaveChanges();

        Assert.True(order.Id > 0);
    }

    [Fact]
    public void IntOrder_Should_Assign_Id()
    {
        var options = new DbContextOptionsBuilder<TestContext>().Options;

        using var context = new TestContext(options);
        // Crear base de datos si no existe
        context.Database.ExecuteSqlRaw(@"
            CREATE DATABASE IF NOT EXISTS hilo_test;
            USE hilo_test;
        ");
        // Crear tabla HiLo
        context.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS hiLo (
                EntityName VARCHAR(128) NOT NULL PRIMARY KEY,
                NextHi BIGINT NOT NULL
            );
        ");
        // Crear tabla LongOrders directamente
        context.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS int_orders (
                Id INT NOT NULL PRIMARY KEY,
                Name VARCHAR(255) NOT NULL
            );
        ");


        var order = new IntOrder { Name = "Test order" };

        context.IntOrders.Add(order);
        context.SaveChanges();

        Assert.True(order.Id > 0);
    }
}