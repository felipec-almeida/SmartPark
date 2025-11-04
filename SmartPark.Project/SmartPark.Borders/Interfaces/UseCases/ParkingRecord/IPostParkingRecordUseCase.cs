using SmartPark.Borders.Dtos.ParkingRecord.Request;
using SmartPark.Borders.Interfaces.UseCases.Base;
using SmartPark.Borders.Shared.Response;

namespace SmartPark.Borders.Interfaces.UseCases.ParkingRecord
{
    public interface IPostParkingRecordUseCase : IBaseUseCase<PostParkingRecordRequest, BasePostResponse?>
    {
    }
}
