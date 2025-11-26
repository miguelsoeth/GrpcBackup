using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrpcBackup.Service
{
    public class DirectoryTreeLoader
    {
        public void LoadRoot(TreeView tree, string path, ListBox list)
        {
            tree.Nodes.Clear();
            var di = new DirectoryInfo(path);

            foreach (var d in di.GetDirectories())
                AddNodeLazy(tree, d.FullName, null, list);

            foreach (var f in di.GetFiles())
                AddFileNode(tree, f.FullName, null, list);
        }

        public void AddNodeLazy(TreeView tree, string path, TreeNode parent, ListBox list)
        {
            var di = new DirectoryInfo(path);

            TreeNode node = new TreeNode(di.Name)
            {
                Tag = di.FullName,
                Checked = list.Items.Contains(di.FullName)
            };

            node.Nodes.Add("...");

            if (parent == null)
                tree.Nodes.Add(node);
            else
                parent.Nodes.Add(node);
        }

        public void AddFileNode(TreeView tree, string path, TreeNode parent, ListBox list)
        {
            var fi = new FileInfo(path);

            TreeNode node = new TreeNode(fi.Name)
            {
                Tag = fi.FullName,
                Checked = list.Items.Contains(fi.FullName)
            };

            if (parent == null)
                tree.Nodes.Add(node);
            else
                parent.Nodes.Add(node);
        }

        public void ExpandNode(TreeNode node, ListBox list)
        {
            if (node.Nodes.Count == 1 && node.Nodes[0].Text == "...")
            {
                node.Nodes.Clear();

                string path = node.Tag.ToString();
                DirectoryInfo di = new DirectoryInfo(path);

                foreach (var d in di.GetDirectories())
                    AddNodeLazy(null, d.FullName, node, list);

                foreach (var f in di.GetFiles())
                    AddFileNode(null, f.FullName, node, list);

                foreach (TreeNode child in node.Nodes)
                    child.Checked = node.Checked;
            }
        }

        public void EnsureExpandedRecursive(TreeNode node, ListBox list)
        {
            // Se for nó dummy, carrega 1º nível e marca filhos conforme lista
            if (node == null) return;

            // Se estiver com o dummy, carregar conteúdo deste nó
            if (node.Nodes.Count == 1 && node.Nodes[0].Text == "...")
            {
                node.Nodes.Clear();

                string path = node.Tag?.ToString();
                if (path == null) return;

                DirectoryInfo di;
                try { di = new DirectoryInfo(path); }
                catch { return; }

                DirectoryInfo[] dirs;
                try { dirs = di.GetDirectories(); }
                catch { dirs = Array.Empty<DirectoryInfo>(); }

                foreach (var d in dirs)
                    AddNodeLazy(node.TreeView, d.FullName, node, list);

                FileInfo[] files;
                try { files = di.GetFiles(); }
                catch { files = Array.Empty<FileInfo>(); }

                foreach (var f in files)
                    AddFileNode(node.TreeView, f.FullName, node, list);

                // manter checagem do filho igual ao pai
                foreach (TreeNode child in node.Nodes)
                    child.Checked = node.Checked;
            }

            // Recurse para todos os filhos: garante carga completa até o final
            foreach (TreeNode child in node.Nodes)
                EnsureExpandedRecursive(child, list);
        }

    }
}
