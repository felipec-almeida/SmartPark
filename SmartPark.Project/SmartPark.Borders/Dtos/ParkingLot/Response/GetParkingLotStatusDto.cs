namespace SmartPark.Borders.Dtos.ParkingLot.Response
{
    public record GetParkingLotStatusDto
    {
        public int TotalCarSpots { get; init; }
        public int OccupiedCarSpots { get; init; }
        public int AvaibleCarSpots { get; init; }
        public int TotalMotorSpots { get; init; }
        public int OccupiedMotorSpots { get; init; }
        public int AvailableMotorSpots { get; init; }
        public int TotalSpots { get; init; }
    }
}
