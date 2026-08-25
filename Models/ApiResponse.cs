namespace TalentAcquisition.Api.Models;

public class ApiResponse<T>
{
    public T? Data { get; set; }
    public string? Error { get; set; }
    public int Status { get; set; }
    public string? Message { get; set; }

    public static ApiResponse<T> Success(T data, string? message = null, int status = 200)
    {
        return new ApiResponse<T>
        {
            Data = data,
            Status = status,
            Message = message,
            Error = null
        };
    }

    public static ApiResponse<T> Fail(string error, int status = 400)
    {
        return new ApiResponse<T>
        {
            Data = default,
            Status = status,
            Error = error,
            Message = null
        };
    }
}
