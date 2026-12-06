namespace Javaneh.API.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class ApiMessageAttribute : Attribute
{
    public string Message { get; }

    public ApiMessageAttribute(string message)
    {
        Message = message;
    }
}