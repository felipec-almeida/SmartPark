using System.Text.Json.Serialization;

namespace SmartPark.Domain.Entities.ParkingRecord
{
    public record ParkingRecordEntity
    {
        public Guid Id { get; init; }
        public Guid ParkingLotId { get; init; }
        public CustomerEntity Customer { get; init; }
        public VehicleEntity Vehicle { get; init; }
        public DateTime EntryTime { get; init; }
        public int RequestedHours { get; init; }
        public DateTime EstimatedTime { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateTime? ExitTime { get; set; }
        public decimal EstimatedPrice { get; set; }
    }
}


