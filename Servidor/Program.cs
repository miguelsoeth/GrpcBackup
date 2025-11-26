using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Servidor;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5000, o =>
    {
        o.Protocols = HttpProtocols.Http2;
    });
});

builder.Services.AddGrpc();
builder.Services.AddSingleton(new MirrorServiceImpl("C:\\MirrorStorage"));
builder.Services.AddHostedService(provider => new UdpDiscoveryHostedService(40000));

var app = builder.Build();

app.MapGrpcService<MirrorServiceImpl>();

app.Run();
