using Core;
using Grpc.Core;
using Mirror;

namespace Servidor
{
    public class MirrorServiceImpl : MirrorService.MirrorServiceBase
    {
        private readonly string _root;

        public MirrorServiceImpl(string rootDirectory)
        {
            _root = rootDirectory;

            if (!Directory.Exists(_root))
                Directory.CreateDirectory(_root);
        }

        private string MapToServerPath(string fullPath)
        {
            // mantém a mesma estrutura do cliente
            var relative = fullPath.TrimStart(Path.GetPathRoot(fullPath)!.ToCharArray());
            return Path.Combine(_root, relative);
        }

        public override async Task<FileResponse> UploadFile(IAsyncStreamReader<FileChunk> requestStream, ServerCallContext context)
        {
            string? targetPath = null;
            FileStream? fs = null;

            try
            {
                await foreach (var chunk in requestStream.ReadAllAsync())
                {
                    if (targetPath == null)
                    {
                        targetPath = MapToServerPath(chunk.Path);
                        var dir = Path.GetDirectoryName(targetPath)!;

                        if (!Directory.Exists(dir))
                            Directory.CreateDirectory(dir);

                        fs = new FileStream(targetPath, FileMode.Create, FileAccess.Write, FileShare.None);
                    }

                    if (chunk.Data != null)
                        await fs!.WriteAsync(chunk.Data.Memory);
                }

                fs?.Close();

                return new FileResponse { Success = true, Message = $"OK: {targetPath}" };
            }
            catch (Exception ex)
            {
                fs?.Close();
                return new FileResponse { Success = false, Message = ex.Message };
            }
        }

        public override Task<FileResponse> DeleteFile(FileDeletionRequest request, ServerCallContext context)
        {
            try
            {
                var path = MapToServerPath(request.Path);

                if (File.Exists(path))
                    File.Delete(path);

                return Task.FromResult(new FileResponse
                {
                    Success = true,
                    Message = $"Arquivo removido: {path}"
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult(new FileResponse
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        public override Task<FileResponse> RenameFile(FileRenameRequest request, ServerCallContext context)
        {
            try
            {
                var oldPath = MapToServerPath(request.OldPath);
                var newPath = MapToServerPath(request.NewPath);

                var newDir = Path.GetDirectoryName(newPath)!;
                if (!Directory.Exists(newDir))
                    Directory.CreateDirectory(newDir);

                if (File.Exists(oldPath))
                    File.Move(oldPath, newPath, overwrite: true);

                return Task.FromResult(new FileResponse
                {
                    Success = true,
                    Message = $"Renomeado: {oldPath} -> {newPath}"
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult(new FileResponse
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        public override Task<FileCheckResponse> CheckExists(FileCheckRequest request, ServerCallContext context)
        {
            var serverPath = MapToServerPath(request.Path);

            bool exists = File.Exists(serverPath);

            return Task.FromResult(new FileCheckResponse
            {
                Exists = exists,
                Same = false,
                Message = exists ? "Existe" : "Não existe"
            });
        }

        public override async Task<FileCheckResponse> CheckSame(FileCheckRequest request, ServerCallContext context)
        {
            var serverPath = MapToServerPath(request.Path);

            if (!File.Exists(serverPath))
            {
                return new FileCheckResponse
                {
                    Exists = false,
                    Same = false,
                    Message = "Arquivo não existe"
                };
            }

            try
            {
                var localBytes = await File.ReadAllBytesAsync(serverPath);
                var shaServer = GlobalHelper.ComputeSha256(localBytes);

                // cliente deve mandar o hash no request? se não, tira daqui
                return new FileCheckResponse
                {
                    Exists = true,
                    Same = false,
                    Message = shaServer
                };
            }
            catch (Exception ex)
            {
                return new FileCheckResponse
                {
                    Exists = true,
                    Same = false,
                    Message = ex.Message
                };
            }
        }
    }
}
