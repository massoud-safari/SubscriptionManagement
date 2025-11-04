namespace SubscriptionManagement.Domain.Contracts.Results;

public sealed class Result
{
    private Result()
    {
    }

    public bool IsSuccess { get; set; }
    public string? Message { get; set; }

    public static Result Success(string? message = null)
        => new Result() { IsSuccess = true, Message = message };
    
    public static Result Failure(string message)
        => new Result() { IsSuccess = false, Message = message };
}