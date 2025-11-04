using FluentValidation;
using SmartPark.Borders.Adapters;
using SmartPark.Borders.Dtos.ParkingRecord.Request;
using SmartPark.Borders.Interfaces.Repositories;
using SmartPark.Borders.Interfaces.UseCases.ParkingRecord;
using SmartPark.Borders.Shared.Messages;
using SmartPark.Borders.Shared.Response;
using SmartPark.Domain.Exceptions;
using System.Data.Common;

namespace SmartPark.Application.UseCases.ParkingRecord
{
    public class PostParkingRecordUseCase : IPostParkingRecordUseCase
    {
        private IParkingRecordRepository _parkingRecordRepository;
        private readonly IValidator<PostParkingRecordRequest> _validator;

        public PostParkingRecordUseCase(IParkingRecordRepository parkingRecordRepository, IValidator<PostParkingRecordRequest> validator)
        {
            _parkingRecordRepository = parkingRecordRepository;
            _validator = validator;
        }

        public async Task<BasePostResponse?> Execute(PostParkingRecordRequest request)
        {
            await _validator.ValidateAndThrowAsync(request, default);

            var parkingRecordEntity = ParkingRecordAdapter.ToParkingRecordEntity(request);

            var response = await _parkingRecordRepository.PostAsync(parkingRecordEntity);

            if (response == null)
                return null;

            if (response.IsCreated == false)
                throw new BadRequestException(ErrorMessages.NoAvaibleSpots);

            return response;
        }
    }
}
