using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrpcBackup.Service
{
    public class ConfigService
    {
        private readonly string _iniPath;

        public ConfigService(string iniPath)
        {
            _iniPath = iniPath;
        }

        public List<string> Load()
        {
            var result = new List<string>();

            if (!File.Exists(_iniPath))
                return result;

            bool inBackup = false;

            foreach (var line in File.ReadAllLines(_iniPath))
            {
                var l = line.Trim();

                if (l.StartsWith("[Backup]")) { inBackup = true; continue; }

                if (inBackup)
                {
                    result.Add(l);
                }
            }

            return result;
        }

        public void Save(IEnumerable<string> paths)
        {
            using var sw = new StreamWriter(_iniPath, false);
            sw.WriteLine("[Backup]");
            foreach (var p in paths)
                sw.WriteLine(p);
        }

        public void AddOrModifyPath(string path)
        {
            var data = Load();
            if (!data.Contains(path))
            {
                data.Add(path);
                Save(data);
            }                
        }

        public void RemovePath(string path)
        {
            var data = Load();
            if (data.Contains(path))
                data.Remove(path);

            Save(data);
        }

        public void UpdatePath(string oldPath, string newPath)
        {
            var data = Load();

            int idx = data.IndexOf(oldPath);
            if (idx >= 0)
            {
                data[idx] = newPath;
                Save(data);
            }
        }
    }
}
