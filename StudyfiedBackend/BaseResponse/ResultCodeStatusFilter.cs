using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace StudyfiedBackend.BaseResponse
{
    // Sets the HTTP status from the response's ResultCode, so errors are not sent as 200.
    public class ResultCodeStatusFilter : IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is ObjectResult { Value: IWithResultCode response } result)
            {
                result.StatusCode = response.ResultCode switch
                {
                    ResultCodeEnum.Success => StatusCodes.Status200OK,
                    ResultCodeEnum.Created => StatusCodes.Status201Created,
                    ResultCodeEnum.BadRequest => StatusCodes.Status400BadRequest,
                    ResultCodeEnum.NotFound => StatusCodes.Status404NotFound,
                    _ => StatusCodes.Status500InternalServerError,
                };
            }
        }

        public void OnResultExecuted(ResultExecutedContext context) { }
    }
}
