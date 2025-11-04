using SmartPark.Borders.Dtos.ParkingRecord.Request;
using SmartPark.Borders.Dtos.ParkingRecord.Response;
using SmartPark.Borders.Shared.Extensions;
using SmartPark.Domain.Entities.ParkingRecord;
using SmartPark.Domain.Entities.ParkingRecord.Request;

namespace SmartPark.Borders.Adapters
{
    public static class ParkingRecordAdapter
    {
        public static IEnumerable<ParkingRecordDto> ToParkingRecordsDtoList(IEnumerable<ParkingRecordEntity> entities)
        {
            return entities.Select(entity => new ParkingRecordDto
            {
                Id = entity.Id,
                Customer = entity.Customer,
                EntryTime = entity.EntryTime,
                ExitTime = entity.ExitTime,
                EstimatedPrice = entity.EstimatedPrice,
                RequestedHours = entity.RequestedHours,
                EstimatedTime = entity.EstimatedTime,
                Vehicle = entity.Vehicle
            });
        }

        public static ParkingRecordsRequest ToParkingRecordsRequest(Guid id, GetParkingRecordsRequest request)
        {
            return new ParkingRecordsRequest
            {
                ParkingLotId = id,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        public static ParkingRecordEntity ToParkingRecordEntity(PostParkingRecordRequest request)
        {
            return new ParkingRecordEntity
            {
                Id = Guid.NewGuid(),
                Customer = request.Customer,
                EntryTime = request.EntryTime,
                EstimatedTime = request.EntryTime.AddHours(request.RequestedHours),
                ParkingLotId = request.ParkingLotId,
                RequestedHours = request.RequestedHours,
                Vehicle = request.Vehicle
            };
        }

        public static PutExitParkingRecordRequest ToPutExitParkingRecordRequest((Guid, Guid) request)
        {
            return new PutExitParkingRecordRequest
            {
                Id = request.Item2,
                ParkingLotId = request.Item1
            };
        }
    }
}
