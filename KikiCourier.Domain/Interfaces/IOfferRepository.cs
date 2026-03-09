using KikiCourier.Domain.Entities;

namespace KikiCourier.Domain.Interfaces;

public interface IOfferRepository
{
    Offer? GetByCode(string code);
}