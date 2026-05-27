namespace OpcUaJsonServer.Models;

public class OpcVariable
{
    public string Name { get; set; } = string.Empty;

    public string DataType { get; set; } = "Double";

    public object? Value { get; set; }

    public string NodeId { get; set; } = string.Empty;
}
