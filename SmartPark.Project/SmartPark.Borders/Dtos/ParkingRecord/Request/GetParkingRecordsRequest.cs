namespace SmartPark.Borders.Dtos.ParkingRecord.Request
{
    public record GetParkingRecordsRequest
    {
        public int PageNumber { get; init; } = 0;
        public int PageSize { get; init; } = 10;
    }
}
