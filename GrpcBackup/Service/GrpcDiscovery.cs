using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace GrpcBackup.Service
{
    public static class GrpcDiscovery
    {
        public static async Task<string?> DiscoverAsync(int discoveryPort, int grpcPort)
        {
            Thread.Sleep(2000);
            using var udp = new UdpClient();
            udp.EnableBroadcast = true;

            var msg = Encoding.UTF8.GetBytes("DISCOVER_GRPC");
            var broadcast = new IPEndPoint(IPAddress.Broadcast, discoveryPort);

            await udp.SendAsync(msg, msg.Length, broadcast);

            var cts = new CancellationTokenSource(2000);

            try
            {
                var result = await udp.ReceiveAsync(cts.Token);

                if (Encoding.UTF8.GetString(result.Buffer) == "GRPC_HERE")
                {
                    var ip = result.RemoteEndPoint.Address.ToString();
                    return $"http://{ip}:{grpcPort}";
                }
            }
            catch
            {
                return null;
            }

            return null;
        }
    }
}
