using SmartPark.Application.UseCases.ParkingLot;
using SmartPark.Application.UseCases.ParkingRecord;
using SmartPark.Borders.Interfaces.UseCases.ParkingLot;
using SmartPark.Borders.Interfaces.UseCases.ParkingRecord;

namespace SmartPark.Api.Configuration
{
    public static class UseCaseConfiguration
    {
        public static IServiceCollection ConfigureUseCases(this IServiceCollection services)
        {

            // Parking Lot
            services.AddScoped<IGetParkingLotsUseCase, GetParkingLotsUseCase>();
            services.AddScoped<IGetParkingLotByIdUseCase, GetParkingLotByIdUseCase>();
            services.AddScoped<IPostParkingLotUseCase, PostParkingLotUseCase>();
            services.AddScoped<IPatchParkingLotUseCase, PatchParkingLotUseCase>();
            services.AddScoped<IDeleteParkingLotUseCase, DeleteParkingLotUseCase>();
            services.AddScoped<IGetParkingLotStatusUseCase, GetParkingLotStatusUseCase>();

            // Parking Record
            services.AddScoped<IGetParkingRecordsUseCase, GetParkingRecordsUseCase>();
            services.AddScoped<IPostParkingRecordUseCase, PostParkingRecordUseCase>();
            services.AddScoped<IPutExitParkingRecordUseCase, PutExitParkingRecordUseCase>();

            return services;
        }
    }
}
