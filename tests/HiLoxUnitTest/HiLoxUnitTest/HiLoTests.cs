using HiLoxUnitTest.Mocks;
using Microsoft.EntityFrameworkCore;

namespace HiLoxUnitTest;

public class HiLoTests
{
    [Fact]
    public void Insert_Should_Assign_Id()
    {
        var options = new DbContextOptionsBuilder<TestContext>().Options;

        using var context = new TestContext(options);
        var order = new Order { Name = "Test order" };

        context.Orders.Add(order);
        context.SaveChanges();

        Assert.True(order.Id > 0);
    }
}