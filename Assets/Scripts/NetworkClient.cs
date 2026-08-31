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

    public static NetworkClient Instance
    {
        get { return _instance; }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    private void Start()
    {
        Init();
    }

    private void Update()
    {
        _netManager.PollEvents();
    }

    public void Init()
    {
        Debug.Log("Initializing Network Client...");

        _writer = new NetDataWriter();

        _netManager = new NetManager(this)
        {
            DisconnectTimeout = 10000
        };

        _netManager.Start();

        Debug.Log("Network Client Started!");
    }

    public void Connect()
    {
        Debug.Log("Trying to connect to server...");

        _netManager.Connect("localhost", 9050, "");
    }

    public void OnPeerConnected(NetPeer peer)
    {
        Debug.Log("Connected to server!");

        _server = peer;
    }

    public void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
    {
        Debug.Log($"Disconnected from server: {disconnectInfo.Reason}");

        _server = null;
    }

    public void OnNetworkError(IPEndPoint endPoint, SocketError socketError)
    {
        Debug.LogError($"Network Error: {endPoint} | {socketError}");
    }

    public void OnNetworkReceive(
        NetPeer peer,
        NetPacketReader reader,
        byte channelNumber,
        DeliveryMethod deliveryMethod)
    {
        Debug.Log("Received data from server!");

        reader.Recycle();
    }

    public void OnNetworkReceiveUnconnected(
        IPEndPoint remoteEndPoint,
        NetPacketReader reader,
        UnconnectedMessageType messageType)
    {
        Debug.Log("Received unconnected message");

        reader.Recycle();
    }

    public void OnNetworkLatencyUpdate(NetPeer peer, int latency)
    {
        Debug.Log($"Latency: {latency} ms");
    }

    public void OnConnectionRequest(ConnectionRequest request)
    {
        Debug.Log("Connection request received");
    }
}