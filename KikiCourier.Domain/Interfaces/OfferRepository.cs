using KikiCourier.Domain.Entities;
using KikiCourier.Domain.Interfaces;

namespace KikiCourier.Infrastructure.Repositories;

public class OfferRepository : IOfferRepository
{
    private readonly List<Offer> _offers = new()
    {
        new Offer("OFR001", 10, 0, 200, 70, 200),
        new Offer("OFR002", 7, 50, 150, 100, 250),
        new Offer("OFR003", 5, 50, 250, 10, 150)
    };

    public Offer? GetByCode(string code)
    {
        return _offers.FirstOrDefault(o => o.Code == code);
    }
}