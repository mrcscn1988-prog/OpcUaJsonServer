using OpcUaJsonServer.Helpers;
using OpcUaJsonServer.Models;
using OpcUaJsonServer.Services;
using System.Collections.ObjectModel;
using System.IO;

namespace OpcUaJsonServer.ViewModels;

public class MainViewModel
{
    public ObservableCollection<OpcVariable> Variables { get; set; }

    private readonly JsonStoreService _jsonService;

    public string ServerStatus { get; set; } = "Stopped";

    public RelayCommand AddVariableCommand { get; }

    public RelayCommand RemoveVariableCommand { get; }

    public string NewVariableName { get; set; } = "";

    public string NewVariableType { get; set; } = "Double";

    public object? NewVariableValue { get; set; }

    public List<string> DataTypes { get; } = new()
    {
        "Double",
        "Int32",
        "Boolean",
        "String"
    };

    private OpcUaServer? _server;


    public MainViewModel()
    {
        var jsonPath = Path.Combine(
          AppDomain.CurrentDomain.BaseDirectory,
          "Data",
          "variables.json");

        _jsonService = new JsonStoreService(jsonPath);

        var variables = _jsonService.LoadVariables();

        Variables = new ObservableCollection<OpcVariable>(variables);

        //INIT COMANDI
        AddVariableCommand =
        new RelayCommand(_ => AddVariable());

        RemoveVariableCommand =
            new RelayCommand(
                x => RemoveVariable(
                    x?.ToString() ?? ""));

        StartServer(variables);
    }

    private async void StartServer(List<OpcVariable> variables)
    {
        _server = new OpcUaServer();

        await _server.StartAsync(
            variables,
            _jsonService);

        ServerStatus = "Running";
    }

    private void AddVariable()
    {
        var variable = new OpcVariable
        {
            Name = NewVariableName,
            DataType = NewVariableType,
            Value = NewVariableValue,
            NodeId = $"ns=2;s={NewVariableName}"
        };

        Variables.Add(variable);

        // OPC
        var nodeManager =
            _server?.ServerInstance?.NodeManagerInstance;

        nodeManager?.AddVariable(variable);

        // JSON (QUI È IL PUNTO CHIAVE)
        _jsonService.SaveVariables(Variables.ToList());
    }

    private void RemoveVariable(string name)
    {
        var variable =
            Variables.FirstOrDefault(
                x => x.Name == name);

        if (variable == null)
            return;

        Variables.Remove(variable);

        _server?.NodeManager?.RemoveVariable(name);
    }
}