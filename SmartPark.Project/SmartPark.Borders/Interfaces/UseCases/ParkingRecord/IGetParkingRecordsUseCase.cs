using SmartPark.Borders.Dtos.ParkingRecord.Request;
using SmartPark.Borders.Dtos.ParkingRecord.Response;
using SmartPark.Borders.Interfaces.UseCases.Base;
using SmartPark.Borders.Shared;

namespace SmartPark.Borders.Interfaces.UseCases.ParkingRecord
{
    public interface IGetParkingRecordsUseCase : IBaseUseCase<(Guid, GetParkingRecordsRequest), PagedResult<ParkingRecordDto>>
    {
    }
}
