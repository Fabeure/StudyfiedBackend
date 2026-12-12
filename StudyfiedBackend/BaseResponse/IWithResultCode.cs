using StudyfiedBackend.BaseResponse;

namespace StudyfiedBackend.BaseResponse
{
    public interface IWithResultCode
    {
        ResultCodeEnum ResultCode { get; set; }
    }

    public static class IWithResultCodeExtensions
    {
        public static bool IsSuccess(this IWithResultCode response)
            => response.ResultCode is ResultCodeEnum.Success or ResultCodeEnum.Created;

        public static bool IsFailed(this IWithResultCode response)
            => !response.IsSuccess();
    }
}