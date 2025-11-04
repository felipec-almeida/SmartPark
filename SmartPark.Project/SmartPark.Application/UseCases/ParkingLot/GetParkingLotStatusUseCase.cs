using SmartPark.Borders.Dtos.ParkingLot.Response;
using SmartPark.Borders.Interfaces.Repositories;
using SmartPark.Borders.Interfaces.UseCases.ParkingLot;
namespace SmartPark.Application.UseCases.ParkingLot
{
    public class GetParkingLotStatusUseCase : IGetParkingLotStatusUseCase
    {
        private readonly IParkingLotRepository _parkingLotRepository;

        public GetParkingLotStatusUseCase(IParkingLotRepository parkingLotRepository)
        {
            _parkingLotRepository = parkingLotRepository;
        }

        public async Task<GetParkingLotStatusDto?> Execute(Guid request)
        {
            var response = await _parkingLotRepository.GetParkingLotStatusAsync(request);

            if (response == null)
                return null;

            return response;
        }
    }
}
