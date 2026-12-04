namespace Ajo.Api.Model.Dto.Response;

public record BaseResponse<T>(bool Success, string Message, T? Data, DateTime TimestampUtc)
{
    public static BaseResponse<T> Ok(T? data, string message = "Success")
    {
        return new BaseResponse<T>(true, message, data, DateTime.UtcNow);
    }

    public static BaseResponse<T> Error(string message, T? data = default)
    {
        return new BaseResponse<T>(false, message, data, DateTime.UtcNow);
    }
}