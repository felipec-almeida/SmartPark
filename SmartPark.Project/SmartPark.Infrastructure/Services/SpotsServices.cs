using SmartPark.Borders.Interfaces.Services;
using SmartPark.Domain.Entities.ParkingLot;
using SmartPark.Domain.Entities.ParkingRecord;
using SmartPark.Domain.Enum;

namespace SmartPark.Infrastructure.Services
{
    public class SpotsServices : ISpotsServices
    {
        public int GetAvaibleCarSpots(IEnumerable<ParkingRecordEntity> parkingRecords, ParkingLotEntity parkingLot)
            => parkingLot.CarSpots - parkingRecords
                                        .Where(x => x.Vehicle.Type == VehicleType.Car && x.ExitTime == null)
                                        .ToList().Count;

        public int GetAvaibleMotorSpots(IEnumerable<ParkingRecordEntity> parkingRecords, ParkingLotEntity parkingLot)
            => parkingLot.MotorcycleSpots - parkingRecords
                                        .Where(x => x.Vehicle.Type == VehicleType.Motorcycle && x.ExitTime == null)
                                        .ToList().Count;

        public int GetOccupiedCarSpots(IEnumerable<ParkingRecordEntity> parkingRecords, ParkingLotEntity parkingLot)
            => parkingRecords
                    .Where(x => x.Vehicle.Type == VehicleType.Car && x.ExitTime == null)
                    .ToList().Count;

        public int GetOccupiedMotorSpots(IEnumerable<ParkingRecordEntity> parkingRecords, ParkingLotEntity parkingLot)
            => parkingRecords
                    .Where(x => x.Vehicle.Type == VehicleType.Motorcycle && x.ExitTime == null)
                    .ToList().Count;
    }
}
