using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrpcBackup.Service
{
    public class TreeSelectionManager
    {
        public void Cascade(TreeNode node, bool value)
        {
            foreach (TreeNode child in node.Nodes)
            {
                child.Checked = value;
                Cascade(child, value);
            }
        }

        public void AddAll(TreeNode node, ListBox list)
        {
            if (node.Tag == null) return;
            var p = node.Tag.ToString();
            if (!list.Items.Contains(p))
                list.Items.Add(p);

            foreach (TreeNode child in node.Nodes)
                AddAll(child, list);
        }

        public void RemoveAll(TreeNode node, ListBox list)
        {
            if (node.Tag == null) return;
            list.Items.Remove(node.Tag.ToString());

            foreach (TreeNode child in node.Nodes)
                RemoveAll(child, list);
        }

        public void UncheckAll(TreeView tree)
        {
            foreach (TreeNode node in tree.Nodes)
                Uncheck(node);
        }

        private void Uncheck(TreeNode n)
        {
            n.Checked = false;
            foreach (TreeNode c in n.Nodes)
                Uncheck(c);
        }
    }

}
