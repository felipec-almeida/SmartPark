using SmartPark.Borders.Dtos.ParkingRecord.Request;
using SmartPark.Borders.Shared.Response;
using SmartPark.Domain.Entities.ParkingRecord;
using SmartPark.Domain.Entities.ParkingRecord.Request;

namespace SmartPark.Borders.Interfaces.Repositories
{
    public interface IParkingRecordRepository
    {
        Task<IEnumerable<ParkingRecordEntity>> GetAllAsync(ParkingRecordsRequest request);

        Task<BasePostResponse?> PostAsync(ParkingRecordEntity request);

        Task<BasePatchOrPutResponse?> PutExitAsync(PutExitParkingRecordRequest request);
    }
}
