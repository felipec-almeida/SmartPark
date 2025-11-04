using Microsoft.AspNetCore.Mvc;
using SmartPark.Api.Extensions;
using SmartPark.Borders.Dtos.ParkingRecord.Request;
using SmartPark.Borders.Dtos.ParkingRecord.Response;
using SmartPark.Borders.Interfaces.UseCases.ParkingRecord;
using SmartPark.Borders.Shared;
using SmartPark.Borders.Shared.Response;

namespace SmartPark.Api.Controllers
{
    [ApiController]
    [Route("api/parking-records")]
    public class ParkingRecordsController
    {
        private readonly ActionResultConverter _converter;

        private readonly IGetParkingRecordsUseCase _getParkingRecordsUseCase;
        private readonly IPostParkingRecordUseCase _postParkingRecordUseCase;
        private readonly IPutExitParkingRecordUseCase _putExitParkingRecordUseCase;

        public ParkingRecordsController
        (
            ActionResultConverter converter,
            IGetParkingRecordsUseCase getParkingRecordsUseCase,
            IPostParkingRecordUseCase postParkingRecordUseCase,
            IPutExitParkingRecordUseCase putExitParkingRecordUseCase
        )
        {
            _converter = converter;
            _getParkingRecordsUseCase = getParkingRecordsUseCase;
            _postParkingRecordUseCase = postParkingRecordUseCase;
            _putExitParkingRecordUseCase = putExitParkingRecordUseCase;
        }

        [HttpGet("get-list/{parkingLotId}")]
        [ProducesResponseType(typeof(PagedResult<ParkingRecordDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetListAsync([FromRoute] Guid parkingLotId, [FromQuery] GetParkingRecordsRequest request)
        {
            return await _converter.ExecuteActionAsync(_getParkingRecordsUseCase.Execute((parkingLotId, request)), typeof(ParkingRecordsController));
        }

        [HttpPost()]
        [ProducesResponseType(typeof(BasePostResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostAsync([FromBody] PostParkingRecordRequest request)
        {
            return await _converter.ExecuteActionAsync(_postParkingRecordUseCase.Execute(request), typeof(ParkingRecordsController));
        }

        [HttpPut("{parkingLotId}/{id}/exit")]
        [ProducesResponseType(typeof(BasePatchOrPutResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutExitAsync([FromRoute] Guid parkingLotId, [FromRoute] Guid id)
        {
            return await _converter.ExecuteActionAsync(_putExitParkingRecordUseCase.Execute((parkingLotId, id)), typeof(ParkingRecordsController));
        }
    }
}
