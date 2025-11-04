using SmartPark.Borders.Adapters;
using SmartPark.Borders.Interfaces.Repositories;
using SmartPark.Borders.Interfaces.UseCases.ParkingRecord;
using SmartPark.Borders.Shared.Response;

namespace SmartPark.Application.UseCases.ParkingRecord
{
    public class PutExitParkingRecordUseCase : IPutExitParkingRecordUseCase
    {
        private IParkingRecordRepository _parkingRecordRepository;

        public PutExitParkingRecordUseCase(IParkingRecordRepository parkingRecordRepository)
        {
            _parkingRecordRepository = parkingRecordRepository;
        }

        public async Task<BasePatchOrPutResponse?> Execute((Guid, Guid) request)
        {
            var putExitParkingRecordRequest = ParkingRecordAdapter.ToPutExitParkingRecordRequest(request);

            return await _parkingRecordRepository.PutExitAsync(putExitParkingRecordRequest);
        }
    }
}
