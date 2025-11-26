namespace GrpcBackup
{
    partial class ConfigurarBackup
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigurarBackup));
            treeView1 = new TreeView();
            button1 = new Button();
            textBox1 = new TextBox();
            button2 = new Button();
            listBox1 = new ListBox();
            button3 = new Button();
            label1 = new Label();
            notifyIcon1 = new NotifyIcon(components);
            contextMenuStrip1 = new ContextMenuStrip(components);
            abrirToolStripMenuItemToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItemToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // treeView1
            // 
            treeView1.CheckBoxes = true;
            treeView1.Location = new Point(451, 12);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(337, 426);
            treeView1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(370, 415);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "Salvar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(385, 23);
            textBox1.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(403, 11);
            button2.Name = "button2";
            button2.Size = new Size(42, 23);
            button2.TabIndex = 3;
            button2.Text = "...";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(12, 90);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(433, 319);
            listBox1.TabIndex = 4;
            // 
            // button3
            // 
            button3.Location = new Point(370, 61);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 5;
            button3.Text = "Limpar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(12, 59);
            label1.Name = "label1";
            label1.Size = new Size(142, 25);
            label1.TabIndex = 7;
            label1.Text = "Lista de Backup";
            // 
            // notifyIcon1
            // 
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "Backup gRPC";
            notifyIcon1.Visible = true;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { abrirToolStripMenuItemToolStripMenuItem, sairToolStripMenuItemToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(101, 48);
            // 
            // abrirToolStripMenuItemToolStripMenuItem
            // 
            abrirToolStripMenuItemToolStripMenuItem.Name = "abrirToolStripMenuItemToolStripMenuItem";
            abrirToolStripMenuItemToolStripMenuItem.Size = new Size(100, 22);
            abrirToolStripMenuItemToolStripMenuItem.Text = "Abrir";
            abrirToolStripMenuItemToolStripMenuItem.Click += abrirToolStripMenuItemToolStripMenuItem_Click;
            // 
            // sairToolStripMenuItemToolStripMenuItem
            // 
            sairToolStripMenuItemToolStripMenuItem.Name = "sairToolStripMenuItemToolStripMenuItem";
            sairToolStripMenuItemToolStripMenuItem.Size = new Size(100, 22);
            sairToolStripMenuItemToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItemToolStripMenuItem.Click += sairToolStripMenuItemToolStripMenuItem_Click;
            // 
            // ConfigurarBackup
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(listBox1);
            Controls.Add(button2);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(treeView1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ConfigurarBackup";
            Text = "Backup gRPC";
            Load += Form1_Load;
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView treeView1;
        private Button button1;
        private TextBox textBox1;
        private Button button2;
        private ListBox listBox1;
        private Button button3;
        private CheckBox checkBox1;
        private Label label1;
        private NotifyIcon notifyIcon1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem abrirToolStripMenuItemToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItemToolStripMenuItem;
    }
}
