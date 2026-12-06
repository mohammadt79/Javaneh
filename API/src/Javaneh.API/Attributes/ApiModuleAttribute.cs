namespace Javaneh.API.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class ApiModuleAttribute : Attribute
{
    public string Name { get; }

    public ApiModuleAttribute(string name)
    {
        Name = name;
    }
}