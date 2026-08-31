using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using LiteNetLib;

namespace Server
{
    public class NetworkServer : INetEventListener
    {
        private NetManager _netManager;

        private Dictionary<int, NetPeer> _connections;

        public void Start()
        {
            _connections = new Dictionary<int, NetPeer>();

            _netManager = new NetManager(this)
            {
                DisconnectTimeout = 100000
            };

            bool started = _netManager.Start(9050);

            if (!started)
            {
                Console.WriteLine("Failed to start server!");
                return;
            }

            Console.WriteLine("Server listening on port 9050");
        }

        public void PollEvents()
        {
            _netManager.PollEvents();
        }

        public void OnConnectionRequest(ConnectionRequest request)
        {
            Console.WriteLine(
                $"Incoming Connection from {request.RemoteEndPoint}"
            );

            request.Accept();
        }

        public void OnPeerConnected(NetPeer peer)
        {
            Console.WriteLine(
                $"Client Connected to Server: {peer.Address}. Id: {peer.Id}"
            );

            _connections.Add(peer.Id, peer);
        }

        public void OnPeerDisconnected(
            NetPeer peer,
            DisconnectInfo disconnectInfo)
        {
            Console.WriteLine(
                $"Client {peer.Id} disconnected: {disconnectInfo.Reason}"
            );

            _connections.Remove(peer.Id);
        }

        public void OnNetworkReceive(
            NetPeer peer,
            NetPacketReader reader,
            byte channelNumber,
            DeliveryMethod deliveryMethod)
        {
            var data = Encoding.UTF8.GetString(reader.RawData);

            Console.WriteLine(
                $"Data received from client {peer.Id}: '{data}'"
            );

            var reply = "Parham";
            var bytes = Encoding.UTF8.GetBytes(reply);

            peer.Send(bytes, DeliveryMethod.ReliableOrdered);

            reader.Recycle();
        }

        public void OnNetworkLatencyUpdate(
            NetPeer peer,
            int latency)
        {
            Console.WriteLine(
                $"Client {peer.Id} latency: {latency} ms"
            );
        }

        public void OnNetworkError(
            IPEndPoint endPoint,
            SocketError socketError)
        {
            Console.WriteLine(
                $"Network Error: {endPoint} - {socketError}"
            );
        }

        public void OnNetworkReceiveUnconnected(
            IPEndPoint remoteEndPoint,
            NetPacketReader reader,
            UnconnectedMessageType messageType)
        {
            Console.WriteLine(
                $"Unconnected packet from {remoteEndPoint}"
            );

            reader.Recycle();
        }
    }
}