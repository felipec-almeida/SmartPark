namespace SmartPark.Domain.Entities.ParkingRecord.Request
{
    public record PutExitParkingRecordRequest
    {
        public Guid Id { get; init; }
        public Guid ParkingLotId { get; init; }
    }
}
