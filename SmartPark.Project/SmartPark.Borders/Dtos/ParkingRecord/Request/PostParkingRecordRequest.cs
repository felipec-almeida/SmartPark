using SmartPark.Domain.Entities.ParkingRecord;

namespace SmartPark.Borders.Dtos.ParkingRecord.Request
{
    public record PostParkingRecordRequest
    {
        public Guid ParkingLotId { get; init; }
        public CustomerEntity Customer { get; init; }
        public VehicleEntity Vehicle { get; init; }
        public DateTime EntryTime { get; init; }
        public int RequestedHours { get; init; }
    }
}
