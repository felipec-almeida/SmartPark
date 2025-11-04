using FluentValidation;
using SmartPark.Borders.Dtos.ParkingLot.Request;
using SmartPark.Borders.Dtos.ParkingRecord.Request;
using SmartPark.Borders.Validators.ParkingLot;
using SmartPark.Borders.Validators.ParkingRecord;

namespace SmartPark.Api.Configuration
{
    public static class ValidatorConfiguration
    {
        public static IServiceCollection ConfigureValidators(this IServiceCollection services)
        {
            // Parking Lot
            services.AddScoped<IValidator<PostParkingLotRequest>, PostParkingLotRequestValidator>();
            services.AddScoped<IValidator<PatchParkingLotRequest>, PatchParkingLotRequestValidator>();

            // Parking Record
            services.AddScoped<IValidator<PostParkingRecordRequest>, PostParkingRecordRequestValidator>();

            return services;
        }
    }
}
