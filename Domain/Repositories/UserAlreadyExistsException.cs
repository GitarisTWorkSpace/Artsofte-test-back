namespace Domain.Repositories;

public sealed class UserAlreadyExistsException : Exception
{
    public UserAlreadyExistsException(string fieldName, string message)
        : base(message)
    {
        FieldName = fieldName;
    }

    public string FieldName { get; }
}
