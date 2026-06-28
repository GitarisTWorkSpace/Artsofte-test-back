namespace Domain.Results;

public sealed class AccountResult
{
    private AccountResult(bool succeeded, AccountError? error)
    {
        Succeeded = succeeded;
        Error = error;
    }

    public bool Succeeded { get; }

    public AccountError? Error { get; }

    public static AccountResult Success() => new(true, null);

    public static AccountResult Failure(string code, string message, string? fieldName = null) =>
        new(false, new AccountError(code, message, fieldName));
}
