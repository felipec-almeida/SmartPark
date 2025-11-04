using SmartPark.Domain.Entities.ParkingLot;
using SmartPark.Domain.Entities.ParkingRecord;

namespace SmartPark.Borders.Interfaces.Services
{
    public interface ISpotsServices
    {
        int GetAvaibleCarSpots(IEnumerable<ParkingRecordEntity> parkingRecords, ParkingLotEntity parkingLot);
        int GetAvaibleMotorSpots(IEnumerable<ParkingRecordEntity> parkingRecords, ParkingLotEntity parkingLot);
        int GetOccupiedCarSpots(IEnumerable<ParkingRecordEntity> parkingRecords, ParkingLotEntity parkingLot);
        int GetOccupiedMotorSpots(IEnumerable<ParkingRecordEntity> parkingRecords, ParkingLotEntity parkingLot);
    }
}
