namespace SmartPark.Borders.Shared.Response
{
    public record BasePatchOrPutResponse : BaseResponse<object>
    {
        public bool IsUpdated { get; init; } = false;
    }
}
