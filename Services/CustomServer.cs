using Opc.Ua;
using Opc.Ua.Configuration;
using Opc.Ua.Server;
using OpcUaJsonServer.Models;

namespace OpcUaJsonServer.Services;

public class CustomServer : StandardServer
{
    private readonly List<OpcVariable> _variables;
    private readonly JsonStoreService _jsonStore;

    public OpcNodeManager? NodeManagerInstance { get; private set; }

    public OpcNodeManager? NodeManager
    {
        get;
        private set;
    }

    public CustomServer(
        List<OpcVariable> variables,
        JsonStoreService jsonStore)
    {
        _variables = variables;
        _jsonStore = jsonStore;
    }

    protected override MasterNodeManager CreateMasterNodeManager(
        IServerInternal server,
        ApplicationConfiguration configuration)
    {
        NodeManagerInstance = new OpcNodeManager(
            server,
            configuration,
            _variables,
            _jsonStore);

        var nodeManagers = new List<INodeManager>
    {
        NodeManagerInstance
    };

        return new MasterNodeManager(
            server,
            configuration,
            null,
            nodeManagers.ToArray());
    }
}
