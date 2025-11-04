using Microsoft.EntityFrameworkCore;
using SmartPark.Borders.Interfaces.Repositories;
using SmartPark.Borders.Interfaces.Services;
using SmartPark.Borders.Shared.Response;
using SmartPark.Domain.Entities.ParkingRecord;
using SmartPark.Domain.Entities.ParkingRecord.Request;
using SmartPark.Domain.Enum;
using SmartPark.Infrastructure.Context.ParkingLot;

namespace SmartPark.Infrastructure.Repositories
{
    public class ParkingRecordRepository : IParkingRecordRepository
    {
        private readonly SmartParkDbContext _context;
        private readonly IPricingServices _pricingServices;

        public ParkingRecordRepository(SmartParkDbContext context, IPricingServices pricingServices)
        {
            _context = context;
            _pricingServices = pricingServices;
        }

        public async Task<IEnumerable<ParkingRecordEntity>> GetAllAsync(ParkingRecordsRequest request)
        {
            return await _context.ParkingRecords
                .AsNoTracking()
                .Where(x => x.ParkingLotId.Equals(request.ParkingLotId))
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();
        }

        public async Task<BasePostResponse?> PostAsync(ParkingRecordEntity request)
        {
            var parkingLot = await _context.ParkingLots
                                        .FirstOrDefaultAsync(x => x.Id == request.ParkingLotId);

            if (parkingLot == null)
                return null;

            var occupiedSpots = await _context.ParkingRecords
                                            .Where(x => x.ParkingLotId == request.ParkingLotId &&
                                                        x.Vehicle.Type == request.Vehicle.Type &&
                                                        x.ExitTime == null)
                                            .ToListAsync();

            switch (request.Vehicle.Type)
            {
                case VehicleType.Car:
                    if (occupiedSpots.Count >= parkingLot.CarSpots)
                        return new BasePostResponse
                        {
                            Result = request,
                            IsCreated = false
                        };
                    break;
                case VehicleType.Motorcycle:
                    if (occupiedSpots.Count >= parkingLot.MotorcycleSpots)
                        return new BasePostResponse
                        {
                            Result = request,
                            IsCreated = false
                        };
                    break;
            }

            request.EstimatedPrice = _pricingServices
                                        .CalculatePrice(request.Vehicle.Type, request.RequestedHours);

            await _context.ParkingRecords.AddAsync(request);
            await _context.SaveChangesAsync();

            return new BasePostResponse
            {
                Result = request,
                IsCreated = true
            };
        }

        public async Task<BasePatchOrPutResponse?> PutExitAsync(PutExitParkingRecordRequest request)
        {
            var parkingRecord = await _context.ParkingRecords
                                            .Where(records => records.ParkingLotId == request.ParkingLotId)
                                            .FirstOrDefaultAsync(record => record.Id == request.Id);

            if (parkingRecord == null)
                return null;

            parkingRecord.ExitTime = DateTime.Now;

            await _context.SaveChangesAsync();

            return new BasePatchOrPutResponse
            {
                Result = parkingRecord,
                IsUpdated = true
            };
        }
    }
}
