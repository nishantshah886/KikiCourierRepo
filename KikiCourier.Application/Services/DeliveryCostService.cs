using KikiCourier.Domain.Entities;
using KikiCourier.Domain.Interfaces;


namespace KikiCourier.Application.Services;

public class DeliveryCostService
{
    private readonly IOfferRepository _offerRepository;

    private const double WeightMultiplier = 10;
    private const double DistanceMultiplier = 5;

    public DeliveryCostService(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;
    }

    public (double Discount, double TotalCost) Calculate(double baseCost, Package package)
    {
        var deliveryCost =
            baseCost +
            (package.Weight * WeightMultiplier) +
            (package.Distance * DistanceMultiplier);

        double discount = 0;

        var offer = _offerRepository.GetByCode(package.OfferCode);

        if (offer != null &&
            offer.IsApplicable(package.Weight, package.Distance))
        {
            discount = deliveryCost * (offer.DiscountPercentage / 100);
        }

        return (discount, deliveryCost - discount);
    }
}