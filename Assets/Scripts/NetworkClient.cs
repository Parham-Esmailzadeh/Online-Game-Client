using System.Net;
using System.Net.Sockets;
using LiteNetLib;
using LiteNetLib.Utils;
using UnityEngine;

public class NetworkClient : MonoBehaviour, INetEventListener
{
    private NetManager _netManager;
    private NetPeer _server;
    private NetDataWriter _writer;

    private static NetworkClient _instance;

    public static NetworkClient Instance => _instance;

    public bool IsConnected => _server != null;
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        Init();
    }
    
    private void Update()
    {
        if (_netManager != null)
        {
            _netManager.PollEvents();
        }
    }

    public void Init()
    {
        Debug.Log("Initializing Network Client...");

        _writer = new NetDataWriter();

        _netManager = new NetManager(this)
        {
            DisconnectTimeout = 10000
        };

        if (!_netManager.Start())
        {
            Debug.LogError("Failed to start Network Client!");
            return;
        }

        Debug.Log("Network Client Started!");
    }
    
    public void Connect()
    {
        if (_netManager == null)
        {
            Debug.LogError("Network Manager is not initialized!");
            return;
        }

        if (_server != null)
        {
            Debug.Log("Already connected to server.");
            return;
        }

        Debug.Log("Trying to connect to server...");

        _netManager.Connect("localhost", 9050, "");
    }
    
    public void OnPeerConnected(NetPeer peer)
    {
        Debug.Log($"Connected to server: {peer.Address}");

        _server = peer;
    }

    public void OnPeerDisconnected(
        NetPeer peer,
        DisconnectInfo disconnectInfo)
    {
        Debug.Log(
            $"Disconnected from server: {disconnectInfo.Reason}"
        );

        _server = null;
    }

    public void OnNetworkError(
        IPEndPoint endPoint,
        SocketError socketError)
    {
        Debug.LogError(
            $"Network Error: {endPoint} | {socketError}"
        );
    }

    public void OnNetworkReceive(
        NetPeer peer,
        NetPacketReader reader,
        byte channelNumber,
        DeliveryMethod deliveryMethod)
    {
        string message = reader.GetString();

        Debug.Log($"Received from server: {message}");

        reader.Recycle();
    }

    public void OnNetworkReceiveUnconnected(
        IPEndPoint remoteEndPoint,
        NetPacketReader reader,
        UnconnectedMessageType messageType)
    {
        Debug.Log(
            $"Received unconnected message from {remoteEndPoint}"
        );

        reader.Recycle();
    }

    public void OnNetworkLatencyUpdate(
        NetPeer peer,
        int latency)
    {
        Debug.Log($"Latency: {latency} ms");
    }
    
    public void OnConnectionRequest(ConnectionRequest request)
    {
        // Client does not accept incoming connections.
    }
}