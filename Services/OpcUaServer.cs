using Opc.Ua;
using Opc.Ua.Configuration;
using Opc.Ua.Server;
using OpcUaJsonServer.Models;

namespace OpcUaJsonServer.Services;

public class OpcUaServer
{
    private ApplicationInstance? _application;

    public CustomServer? ServerInstance { get; private set; }

    public OpcNodeManager? NodeManager
    {
        get;
        private set;
    }
    public async Task StartAsync(
        List<OpcVariable> variables,
        JsonStoreService jsonStore)
    {
        var config = new ApplicationConfiguration()
        {
            ApplicationName = "OpcUaJsonServer",

            ApplicationUri =
                $"urn:{Utils.GetHostName()}:OpcUaJsonServer",

            ApplicationType = ApplicationType.Server,

            SecurityConfiguration = new SecurityConfiguration
            {
                ApplicationCertificate = new CertificateIdentifier
                {
                    StoreType = "Directory",

                    StorePath =
                        "CertificateStores/MachineDefault",

                    SubjectName =
                        "CN=OpcUaJsonServer"
                },

                TrustedPeerCertificates =
                    new CertificateTrustList
                    {
                        StoreType = "Directory",

                        StorePath =
                            "CertificateStores/UA Applications"
                    },

                TrustedIssuerCertificates =
                    new CertificateTrustList
                    {
                        StoreType = "Directory",

                        StorePath =
                            "CertificateStores/UA Certificate Authorities"
                    },

                RejectedCertificateStore =
                    new CertificateTrustList
                    {
                        StoreType = "Directory",

                        StorePath =
                            "CertificateStores/RejectedCertificates"
                    },

                AutoAcceptUntrustedCertificates = true,

                AddAppCertToTrustedStore = true
            },

            ServerConfiguration = new ServerConfiguration
            {
                BaseAddresses = new StringCollection
                {
                    "opc.tcp://localhost:4840"
                },

                SecurityPolicies = new ServerSecurityPolicyCollection
                {
                    new ServerSecurityPolicy
                    {
                        SecurityMode = MessageSecurityMode.None,
                        SecurityPolicyUri =
                            SecurityPolicies.None
                    }
                }
            },

            TransportQuotas = new TransportQuotas
            {
                OperationTimeout = 15000
            },

            TraceConfiguration = new TraceConfiguration()
        };

        await config.Validate(ApplicationType.Server);

        config.CertificateValidator.CertificateValidation +=
            (s, e) =>
            {
                e.Accept = true;
            };

        //
        // CREAZIONE CERTIFICATO
        //
        var application = new ApplicationInstance
        {
            ApplicationName = "OpcUaJsonServer",

            ApplicationType = ApplicationType.Server,

            ApplicationConfiguration = config
        };

        var certificate = await application.CheckApplicationInstanceCertificates(
            false,
            2048);

        if (!certificate)
        {
            throw new Exception(
                "Impossibile creare il certificato OPC UA");
        }

        _application = application;

        var server =
            new CustomServer(
                variables,
                jsonStore);

        ServerInstance = new CustomServer(variables, jsonStore);

        await _application.Start(server);

        NodeManager = server.NodeManager;
    }
}