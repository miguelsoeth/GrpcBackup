using Microsoft.Extensions.Hosting;
using System.Net.Sockets;
using System.Text;

namespace Servidor
{
    public class UdpDiscoveryHostedService : BackgroundService
    {
        private readonly int _port;
        private UdpClient? _udp;

        public UdpDiscoveryHostedService(int port)
        {
            _port = port;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _udp = new UdpClient(_port);

            while (!stoppingToken.IsCancellationRequested)
            {
                var result = await _udp.ReceiveAsync(stoppingToken);
                var msg = Encoding.UTF8.GetString(result.Buffer);

                if (msg == "DISCOVER_GRPC")
                {
                    var resp = Encoding.UTF8.GetBytes("GRPC_HERE");
                    await _udp.SendAsync(resp, resp.Length, result.RemoteEndPoint);
                }
            }
        }

        public override void Dispose()
        {
            _udp?.Dispose();
            base.Dispose();
        }
    }

}
