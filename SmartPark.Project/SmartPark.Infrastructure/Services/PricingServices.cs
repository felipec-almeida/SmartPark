using SmartPark.Borders.Interfaces.Services;
using SmartPark.Domain.Enum;

namespace SmartPark.Infrastructure.Services
{
    public class PricingServices : IPricingServices
    {
        private readonly decimal _carPricePerHour = 10m;
        private readonly decimal _motorcyclePricePerHour = 7m;

        public decimal CalculatePrice(VehicleType type, int requestedHours)
        {
            return type switch
            {
                VehicleType.Car => requestedHours * _carPricePerHour,
                VehicleType.Motorcycle => requestedHours * _motorcyclePricePerHour,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}
