using GrpcBackup.Service;

namespace GrpcBackup
{
    public partial class ConfigurarBackup : Form
    {
        private bool _internalCheck = false;

        private ConfigService _config;
        private DirectoryTreeLoader _loader;
        private TreeSelectionManager _sel;
        private FileWatcherService _watcher;
        private GrpcManager _grpc;

        public ConfigurarBackup()
        {
            InitializeComponent();

            notifyIcon1.DoubleClick += notifyIcon1_DoubleClick;
            this.Resize += Form1_Resize;
            this.FormClosing += Form1_FormClosing;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;          // cancela o fechamento
                this.Hide();              // esconde
                notifyIcon1.Visible = true;
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
            ShowInTaskbar = false;
            Hide();

            var url = await GrpcDiscovery.DiscoverAsync(40000, 5000);

            if (url == null)
            {
                MessageBox.Show("Nenhum servidor gRPC encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            _grpc = new GrpcManager(url);

            string iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.ini");
            _config = new ConfigService(iniPath);
            _loader = new DirectoryTreeLoader();
            _sel = new TreeSelectionManager();
            _watcher = new FileWatcherService(_config, _grpc);
            _watcher.Start();

            LoadConfigIntoUI();

            textBox1.Text = @"C:\";
            _loader.LoadRoot(treeView1, textBox1.Text, listBox1);

            treeView1.BeforeExpand += treeView1_BeforeExpand;
            treeView1.AfterCheck += treeView1_AfterCheck;
            treeView1.CheckBoxes = true;

            notifyIcon1.ContextMenuStrip = contextMenuStrip1;
        }

        private void LoadConfigIntoUI()
        {
            var cfg = _config.Load();

            listBox1.Items.Clear();

            foreach (var p in cfg)
                listBox1.Items.Add(p);
        }

        private void notifyIcon1_DoubleClick(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                Hide();
                ShowInTaskbar = false;
            }
        }

        private void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            _loader.ExpandNode(e.Node, listBox1);
        }

        private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (_internalCheck) return;

            try
            {
                _internalCheck = true;

                _sel.Cascade(e.Node, e.Node.Checked);
                _loader.EnsureExpandedRecursive(e.Node, listBox1);

                if (e.Node.Checked)
                    _sel.AddAll(e.Node, listBox1);
                else
                    _sel.RemoveAll(e.Node, listBox1);
            }
            finally
            {
                _internalCheck = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var selected = new string[listBox1.Items.Count];
            listBox1.Items.CopyTo(selected, 0);

            _config.Save(selected);
            _watcher.ReloadWatchers();

            MessageBox.Show("Configurações de backup salvas!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Selecione a pasta";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    textBox1.Text = dialog.SelectedPath;
                    SetarDiretorio();
                }                    
            }
        }

        private void SetarDiretorio()
        {
            if (Directory.Exists(textBox1.Text))
            {
                _loader.LoadRoot(treeView1, textBox1.Text, listBox1);
            }
            else
            {
                MessageBox.Show("Caminho inválido.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _internalCheck = true;
            _sel.UncheckAll(treeView1);
            _internalCheck = false;

            listBox1.Items.Clear();
        }

        private void sairToolStripMenuItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void abrirToolStripMenuItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;

            SetarDiretorio();
            LoadConfigIntoUI(); // atualiza listBox1

            // marca nós conforme os itens salvos
            var selecionados = new HashSet<string>(
                listBox1.Items.Cast<string>(),
                StringComparer.OrdinalIgnoreCase
            );

            _internalCheck = true;
            try
            {
                MarcarNós(treeView1.Nodes, selecionados);
            }
            finally
            {
                _internalCheck = false;
            }
        }

        private void MarcarNós(TreeNodeCollection nodes, HashSet<string> selecionados)
        {
            foreach (TreeNode node in nodes)
            {
                // Tag deve conter o caminho completo
                if (node.Tag is string path)
                    node.Checked = selecionados.Contains(path);

                if (node.Nodes.Count > 0)
                    MarcarNós(node.Nodes, selecionados);
            }
        }
    }
}
