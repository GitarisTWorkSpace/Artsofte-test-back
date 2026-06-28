namespace Domain.Results;

public sealed record AccountError(string Code, string Message, string? FieldName = null);
