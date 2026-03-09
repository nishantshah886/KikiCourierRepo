using KikiCourier.Application.Services;
using KikiCourier.Infrastructure.Repositories;
using KikiCourier.Domain.Entities;
using Xunit;

public class DeliveryCostServiceTests
{
    [Fact]
    public void Should_Apply_Discount_When_Valid()
    {
        var repo = new OfferRepository();
        var service = new DeliveryCostService(repo);

        var package = new Package("PKG3", 10, 100, "OFR003");

        var result = service.Calculate(100, package);

        Assert.True(result.Discount > 0);
    }
}