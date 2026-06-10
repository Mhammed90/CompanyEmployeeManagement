

public sealed class CompanyNotFoundResponse : ApiNotFoundResponse
{
     
     public CompanyNotFoundResponse(Guid id) : 
     base($"Company with id: {id} was not found.") 
     {
     }
}