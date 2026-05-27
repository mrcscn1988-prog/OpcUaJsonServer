using Opc.Ua;
using Opc.Ua.Server;
using OpcUaJsonServer.Models;

namespace OpcUaJsonServer.Services;

public class OpcNodeManager : CustomNodeManager2
{
    private readonly List<OpcVariable> _variables;

    private readonly JsonStoreService _jsonStore;

    private FolderState? _rootFolder;

    private readonly Dictionary<string, BaseDataVariableState>
        _runtimeNodes = new();

    public OpcNodeManager(
        IServerInternal server,
        ApplicationConfiguration configuration,
        List<OpcVariable> variables,
        JsonStoreService jsonStore)
        : base(
            server,
            configuration,
            "http://samples.org/OpcUaJsonServer")
    {
        _variables = variables;

        _jsonStore = jsonStore;

        SystemContext.NodeIdFactory = this;
    }

    public override NodeId New(
        ISystemContext context,
        NodeState node)
    {
        return node.NodeId;
    }

    public override void CreateAddressSpace(
        IDictionary<NodeId, IList<IReference>> externalReferences)
    {
        //
        // ROOT FOLDER
        //
        var root = new FolderState(null)
        {
            SymbolicName = "Variables",

            NodeId =
                new NodeId("Variables", NamespaceIndex),

            BrowseName =
                new QualifiedName(
                    "Variables",
                    NamespaceIndex),

            DisplayName = "Variables",

            TypeDefinitionId =
                ObjectTypeIds.FolderType
        };

        _rootFolder = root;

        //
        // LINK ALLA ROOT OPC
        //
        root.AddReference(
            ReferenceTypeIds.Organizes,
            true,
            ObjectIds.ObjectsFolder);

        if (!externalReferences.TryGetValue(
                ObjectIds.ObjectsFolder,
                out IList<IReference>? references))
        {
            externalReferences[
                ObjectIds.ObjectsFolder] =
                    references =
                        new List<IReference>();
        }

        references.Add(
            new NodeStateReference(
                ReferenceTypeIds.Organizes,
                false,
                root.NodeId));

        //
        // REGISTRA FOLDER
        //
        AddPredefinedNode(
            SystemContext,
            root);

        //
        // CREA VARIABILI
        //
        foreach (var model in _variables)
        {
            var variable =
                new BaseDataVariableState(root)
                {
                    SymbolicName = model.Name,

                    NodeId =
                        new NodeId(
                            model.Name,
                            NamespaceIndex),

                    BrowseName =
                        new QualifiedName(
                            model.Name,
                            NamespaceIndex),

                    DisplayName =
                        model.Name,

                    Description =
                        model.Name,

                    WriteMask =
                        AttributeWriteMask.None,

                    UserWriteMask =
                        AttributeWriteMask.None,

                    DataType =
                        GetOpcDataType(
                            model.DataType),

                    ValueRank =
                        ValueRanks.Scalar,

                    AccessLevel =
                        AccessLevels.CurrentReadOrWrite,

                    UserAccessLevel =
                        AccessLevels.CurrentReadOrWrite,

                    Historizing = false,

                    Value = model.Value,

                    StatusCode =
                        StatusCodes.Good,

                    Timestamp =
                        DateTime.UtcNow
                };

            //
            // CALLBACK WRITE
            //
            variable.OnSimpleWriteValue =
                (ISystemContext context, NodeState node, ref object value) =>
                {
                    model.Value = value;
                    _jsonStore.SaveVariables(_variables);
                    return ServiceResult.Good;
                };

            //
            // AGGANCIO GERARCHIA
            //
            root.AddChild(variable);

            //
            // REGISTRAZIONE OPC
            //
            AddPredefinedNode(
                SystemContext,
                variable);
        }
    }

    public void AddVariable(OpcVariable model)
    {
        if (_rootFolder == null)
            return;

        // 1. CREA NODO OPC UA
        var variable = new BaseDataVariableState(_rootFolder)
        {
            SymbolicName = model.Name,

            NodeId = new NodeId(model.Name, NamespaceIndex),

            BrowseName = new QualifiedName(model.Name, NamespaceIndex),

            DisplayName = model.Name,

            DataType = GetOpcDataType(model.DataType),

            ValueRank = ValueRanks.Scalar,

            AccessLevel = AccessLevels.CurrentReadOrWrite,

            UserAccessLevel = AccessLevels.CurrentReadOrWrite,

            Value = model.Value,

            StatusCode = StatusCodes.Good,

            Timestamp = DateTime.UtcNow,

            TypeDefinitionId = VariableTypeIds.BaseDataVariableType
        };

        // 2. WRITE CALLBACK (sync OPC → JSON model)
        variable.OnSimpleWriteValue =
            (ISystemContext context, NodeState node, ref object value) =>
            {
                model.Value = value;

                _jsonStore.SaveVariables(_variables);

                return ServiceResult.Good;
            };

        // 3. AGGANCIO GERARCHIA OPC
        _rootFolder.AddChild(variable);

        // 4. REGISTRAZIONE NEL NODEMANAGER (FONDAMENTALE)
        AddPredefinedNode(SystemContext, variable);

        // 5. FORZA CONSISTENZA BROWSE TREE
        variable.ClearChangeMasks(SystemContext, true);

        // 6. AGGIUNTA LISTA RUNTIME
        _runtimeNodes[model.Name] = variable;

        // 7. AGGIUNTA MODELLO IN MEMORIA
        _variables.Add(model);

        // 8. SALVATAGGIO JSON
        _jsonStore.SaveVariables(_variables);
    }

    public void RemoveVariable(string name)
    {
        if (!_runtimeNodes.ContainsKey(name))
            return;

        var node = _runtimeNodes[name];

        DeleteNode(
            SystemContext,
            node.NodeId);

        _runtimeNodes.Remove(name);

        var model =
            _variables.FirstOrDefault(
                x => x.Name == name);

        if (model != null)
        {
            _variables.Remove(model);
        }

        _jsonStore.SaveVariables(_variables);
    }

    private NodeId GetOpcDataType(
        string dataType)
    {
        return dataType switch
        {
            "Boolean" => DataTypeIds.Boolean,
            "Int32" => DataTypeIds.Int32,
            "Double" => DataTypeIds.Double,
            "String" => DataTypeIds.String,
            _ => DataTypeIds.String
        };
    }

    private void AddRootReference(
        IDictionary<NodeId, IList<IReference>>
            externalReferences,

        FolderState folder)
    {
        if (!externalReferences.TryGetValue(
                ObjectIds.ObjectsFolder,
                out IList<IReference>? references))
        {
            externalReferences[
                ObjectIds.ObjectsFolder] =
                    references =
                        new List<IReference>();
        }

        references.Add(
            new NodeStateReference(
                ReferenceTypeIds.Organizes,
                false,
                folder.NodeId));
    }
}
