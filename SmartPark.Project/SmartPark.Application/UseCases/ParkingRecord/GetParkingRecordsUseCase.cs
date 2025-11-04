using SmartPark.Borders.Adapters;
using SmartPark.Borders.Dtos.ParkingRecord.Request;
using SmartPark.Borders.Dtos.ParkingRecord.Response;
using SmartPark.Borders.Interfaces.Repositories;
using SmartPark.Borders.Interfaces.UseCases.ParkingRecord;
using SmartPark.Borders.Shared;
using SmartPark.Borders.Shared.Extensions;

namespace SmartPark.Application.UseCases.ParkingRecord
{
    public class GetParkingRecordsUseCase : IGetParkingRecordsUseCase
    {
        private IParkingRecordRepository _parkingRecordRepository;

        public GetParkingRecordsUseCase(IParkingRecordRepository parkingRecordRepository)
        {
            _parkingRecordRepository = parkingRecordRepository;
        }

        public async Task<PagedResult<ParkingRecordDto>> Execute((Guid, GetParkingRecordsRequest) request)
        {
            var parkingRecordRequest = ParkingRecordAdapter.ToParkingRecordsRequest(request.Item1, request.Item2);
            var response = await _parkingRecordRepository.GetAllAsync(parkingRecordRequest);
            var pagedResult = ParkingRecordAdapter.ToParkingRecordsDtoList(response).ToPagedResult(request.Item2.PageNumber, request.Item2.PageSize);

            return pagedResult;
        }
    }
}
