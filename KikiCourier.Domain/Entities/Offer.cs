namespace KikiCourier.Domain.Entities;

public class Offer
{
    public string Code { get; }
    public double DiscountPercentage { get; }
    public double MinDistance { get; }
    public double MaxDistance { get; }
    public double MinWeight { get; }
    public double MaxWeight { get; }

    public Offer(string code,
                 double discountPercentage,
                 double minDistance,
                 double maxDistance,
                 double minWeight,
                 double maxWeight)
    {
        Code = code;
        DiscountPercentage = discountPercentage;
        MinDistance = minDistance;
        MaxDistance = maxDistance;
        MinWeight = minWeight;
        MaxWeight = maxWeight;
    }

    public bool IsApplicable(double weight, double distance)
    {
        return weight >= MinWeight &&
               weight <= MaxWeight &&
               distance >= MinDistance &&
               distance <= MaxDistance;
    }
}