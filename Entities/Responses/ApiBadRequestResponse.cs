 


public abstract class ApiBadRequestResponse : ApiBaseResponse
{
    public ApiBadRequestResponse(string? message)
        : base(false, message)
    {
    }
}
