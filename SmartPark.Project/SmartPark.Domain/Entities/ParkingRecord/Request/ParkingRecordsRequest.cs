namespace SmartPark.Domain.Entities.ParkingRecord.Request
{
    public record ParkingRecordsRequest
    {
        public Guid ParkingLotId { get; init; }
        public int PageNumber { get; init; } = 0;
        public int PageSize { get; init; } = 10;
    }
}
