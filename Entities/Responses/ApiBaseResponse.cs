
public abstract class ApiBaseResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }

    protected ApiBaseResponse(bool success, string? message = null)
    {
        Success = success;
        Message = message;
    }
}
