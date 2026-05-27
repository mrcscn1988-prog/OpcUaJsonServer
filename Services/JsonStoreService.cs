using Newtonsoft.Json;
using OpcUaJsonServer.Models;
using System.IO;

namespace OpcUaJsonServer.Services;

public class JsonStoreService
{
    private readonly string _filePath;

    public JsonStoreService(string filePath)
    {
        _filePath = filePath;
    }

    public List<OpcVariable> LoadVariables()
    {
        if (!File.Exists(_filePath))
            return new List<OpcVariable>();

        var json = File.ReadAllText(_filePath);

        return JsonConvert.DeserializeObject<List<OpcVariable>>(json)
               ?? new List<OpcVariable>();
    }

    public void SaveVariables(List<OpcVariable> variables)
    {
        var json = JsonConvert.SerializeObject(variables, Formatting.Indented);

        File.WriteAllText(_filePath, json);
    }
}
