using System;
using System.IO;
using System.Threading.Tasks;
using Grpc.Net.Client;
using Google.Protobuf;
using Mirror;
using System.Net.Sockets;
using System.Net;
using System.Text;
using Google.Protobuf.Collections;
using Core;

namespace GrpcBackup.Service;

public class GrpcManager
{
    private readonly MirrorService.MirrorServiceClient _client;

    public GrpcManager(string grpcServerUrl)
    {
        var channel = GrpcChannel.ForAddress(grpcServerUrl);
        _client = new MirrorService.MirrorServiceClient(channel);
    }

    public async Task NotifyCreateAsync(string path)
    {
        if (!File.Exists(path)) return;
        await UploadAsync(path, "create");
    }

    public async Task NotifyModifyAsync(string path)
    {
        if (!File.Exists(path)) return;

        // modelo simples: sobrescrever direto
        await UploadAsync(path, "modify");

        // se quiser o modelo "delete e depois create", faça:
        // await NotifyDeletionAsync(path);
        // await NotifyCreateAsync(path);
    }

    public async Task NotifyDeletionAsync(string path)
    {
        try
        {
            var req = new FileDeletionRequest { Path = path };
            var resp = await _client.DeleteFileAsync(req);

            Console.WriteLine(resp.Success
                ? $"Remoto deletou: {path}"
                : $"Falha ao deletar remoto: {resp.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao deletar remoto {path}: {ex.Message}");
        }
    }

    public async Task NotifyRenameAsync(string oldPath, string newPath)
    {
        try
        {
            var req = new FileRenameRequest
            {
                OldPath = oldPath,
                NewPath = newPath
            };

            var resp = await _client.RenameFileAsync(req);

            Console.WriteLine(resp.Success
                ? $"Remoto renomeou: {oldPath} -> {newPath}"
                : $"Falha no rename remoto: {resp.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao renomear remoto {oldPath}: {ex.Message}");
        }
    }

    public async Task UploadAsync(string path, string action)
    {
        using var call = _client.UploadFile();

        byte[] buffer = new byte[512 * 1024];
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);

        bool first = true;
        int read;

        while ((read = await fs.ReadAsync(buffer, 0, buffer.Length)) > 0)
        {
            var chunk = new FileChunk
            {
                Data = ByteString.CopyFrom(buffer, 0, read)
            };

            if (first)
            {
                chunk.Path = path;
                chunk.Action = action;
                first = false;
            }

            await call.RequestStream.WriteAsync(chunk);
        }

        await call.RequestStream.CompleteAsync();

        var resp = await call;
        Console.WriteLine(resp.Message);
    }

    public async Task<bool> CheckExistsAsync(string file)
    {
        var exists = await _client.CheckExistsAsync(new FileCheckRequest { Path = file });

        if (!exists.Exists)
            return false;

        return true;
    }

    public async Task<bool> CheckSameAsync(string file)
    {
        var localBytes = await File.ReadAllBytesAsync(file);
        var shaLocal = GlobalHelper.ComputeSha256(localBytes);

        var same = await _client.CheckSameAsync(new FileCheckRequest { Path = file });

        if (same.Message != shaLocal)
            return false;

        return true;

    }
}
