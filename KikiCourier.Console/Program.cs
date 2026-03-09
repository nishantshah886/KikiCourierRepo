using KikiCourier.Application.Services;
using KikiCourier.Domain.Entities;
using KikiCourier.Infrastructure.Repositories;

var offerRepo = new OfferRepository();
var service = new DeliveryCostService(offerRepo);

double baseCost = 100;

var package = new Package("PKG1", 5, 5, "OFR001");

var result = service.Calculate(baseCost, package);

Console.WriteLine($"{package.Id} {result.Discount} {result.TotalCost}");