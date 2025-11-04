using SmartPark.Borders.Interfaces.UseCases.Base;
using SmartPark.Borders.Shared.Response;

namespace SmartPark.Borders.Interfaces.UseCases.ParkingRecord
{
    public interface IPutExitParkingRecordUseCase : IBaseUseCase<(Guid, Guid), BasePatchOrPutResponse?>
    {
    }
}
