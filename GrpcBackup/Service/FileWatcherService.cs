using System;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace GrpcBackup.Service
{
    public class FileWatcherService
    {
        private readonly GrpcManager _grpc;
        private readonly ConfigService _config;
        private readonly List<FileSystemWatcher> _watchers = new();

        // Eventos recentes para debounce
        private readonly ConcurrentDictionary<string, FileSystemEventArgs> _pendingEvents = new();
        private readonly System.Threading.Timer _debounceTimer;

        private readonly int _debounceMs = 500; // intervalo para agrupar eventos

        public FileWatcherService(ConfigService config, GrpcManager grpc)
        {
            _config = config;
            _grpc = grpc;

            _debounceTimer = new System.Threading.Timer(ProcessPendingEvents, null, Timeout.Infinite, Timeout.Infinite);
        }

        public void Start()
        {
            Stop(); // limpar watchers antigos
            var data = _config.Load();

            _ = InitialSyncAsync(data);

            foreach (var path in data)
                AddWatcher(path);
        }

        private async Task InitialSyncAsync(List<string> paths)
        {
            foreach (var path in paths)
            {
                if (File.Exists(path))
                {
                    await SyncFile(path);
                }
                else if (Directory.Exists(path))
                {
                    foreach (var file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                        await SyncFile(file);
                }
            }
        }

        private async Task SyncFile(string file)
        {
            try
            {
                var exists = await _grpc.CheckExistsAsync(file);   // precisa implementar no MirrorService
                var same = exists && await _grpc.CheckSameAsync(file); // comparar hash / tamanho

                if (!exists || !same)
                {
                    await _grpc.NotifyCreateAsync(file); // upload
                    Debug.WriteLine("[SYNC] Enviado: " + file);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[SYNC] Erro: " + ex.Message);
            }
        }

        private void AddWatcher(string path)
        {
            if (!Directory.Exists(path) && !File.Exists(path))
                return;

            var watcher = new FileSystemWatcher
            {
                Path = Directory.Exists(path) ? path : Path.GetDirectoryName(path)!,
                IncludeSubdirectories = true,
                EnableRaisingEvents = true,
                NotifyFilter = NotifyFilters.FileName |
                               NotifyFilters.DirectoryName |
                               NotifyFilters.LastWrite |
                               NotifyFilters.CreationTime |
                               NotifyFilters.Size
            };

            watcher.Changed += (s, e) => ScheduleEvent(e);
            watcher.Created += (s, e) => ScheduleEvent(e);
            watcher.Deleted += (s, e) => ScheduleEvent(e);
            watcher.Renamed += (s, e) => ScheduleEvent(e);

            _watchers.Add(watcher);
            Debug.WriteLine("Watch ativo: " + path);
        }

        private void ScheduleEvent(FileSystemEventArgs e)
        {
            // Guardar evento para processar depois do debounce
            _pendingEvents[e.FullPath] = e;
            _debounceTimer.Change(_debounceMs, Timeout.Infinite);
        }

        private void ProcessPendingEvents(object? state)
        {
            foreach (var e in _pendingEvents.Values.ToList())
            {
                _pendingEvents.TryRemove(e.FullPath, out _);

                switch (e)
                {
                    case RenamedEventArgs re:
                        HandleRename(re);
                        break;
                    default:
                        HandleEvent(e);
                        break;
                }
            }
        }

        private void HandleEvent(FileSystemEventArgs e)
        {
            switch (e.ChangeType)
            {
                case WatcherChangeTypes.Changed:
                    Debug.WriteLine($"Modificado: {e.FullPath}");
                    _config.AddOrModifyPath(e.FullPath);
                    _ = _grpc.NotifyModifyAsync(e.FullPath);
                    break;

                case WatcherChangeTypes.Created:
                    Debug.WriteLine($"Criado: {e.FullPath}");
                    _config.AddOrModifyPath(e.FullPath);
                    _ = _grpc.NotifyCreateAsync(e.FullPath);
                    break;

                case WatcherChangeTypes.Deleted:
                    Debug.WriteLine($"Deletado: {e.FullPath}");
                    _config.RemovePath(e.FullPath);
                    _ = _grpc.NotifyDeletionAsync(e.FullPath);
                    break;
            }
        }

        private void HandleRename(RenamedEventArgs e)
        {
            Console.WriteLine($"Renomeado: {e.OldFullPath} -> {e.FullPath}");

            var data = _config.Load();
            for (int i = 0; i < data.Count; i++)
            {
                if (data[i] == e.OldFullPath)
                {
                    data[i] = e.FullPath;
                    _config.Save(data);
                    Debug.WriteLine("INI atualizado.");
                    break;
                }
            }

            _ = _grpc.NotifyRenameAsync(e.OldFullPath, e.FullPath);
        }

        public void Stop()
        {
            foreach (var w in _watchers)
            {
                w.EnableRaisingEvents = false;
                w.Dispose();
            }
            _watchers.Clear();
        }

        public void ReloadWatchers()
        {
            Start();
        }
    }
}
