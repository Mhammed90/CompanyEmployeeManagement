namespace Entities.Exceptions;

public class MaxAgeRangeBadRequestException : Exception
{
    public MaxAgeRangeBadRequestException()
        : base("Max age can't be less than min age.")
    {
    }
}