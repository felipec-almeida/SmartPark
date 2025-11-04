namespace SmartPark.Domain.Entities.ParkingRecord
{
    public record CustomerEntity
    {
        public string Name { get; init; }
        public string Cpf { get; init; }
    }
}
