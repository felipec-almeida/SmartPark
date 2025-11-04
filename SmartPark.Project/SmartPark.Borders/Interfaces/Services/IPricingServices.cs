using SmartPark.Domain.Enum;

namespace SmartPark.Borders.Interfaces.Services
{
    public interface IPricingServices
    {
        decimal CalculatePrice(VehicleType vehicleType, int requestedHours);
    }
}
