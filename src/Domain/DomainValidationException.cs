namespace Domain;

public sealed class DomainValidationException : Exception
{
    public string Code { get; }

    public DomainValidationException(string code, string message) : base(message)
    {
        Code = code;
    }
}
