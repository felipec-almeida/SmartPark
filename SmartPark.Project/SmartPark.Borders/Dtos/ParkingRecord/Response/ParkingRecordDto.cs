using SmartPark.Domain.Entities.ParkingRecord;

namespace SmartPark.Borders.Dtos.ParkingRecord.Response
{
    public record ParkingRecordDto
    {
        public Guid Id { get; init; }
        public CustomerEntity Customer { get; init; }
        public VehicleEntity Vehicle { get; init; }
        public DateTime EntryTime { get; init; }
        public int RequestedHours { get; init; }
        public DateTime EstimatedTime { get; init; }
        public DateTime? ExitTime { get; set; }
        public decimal EstimatedPrice { get; set; }
    }
}
