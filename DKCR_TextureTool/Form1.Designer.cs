namespace DKCR_TextureTool
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.arquivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abrirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ferramentasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportarPNGToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importarPNGToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.extrairSelecionadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importarEmMassaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.idiomaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.portuguesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.englishToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.espanolToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.listBoxArquivos = new System.Windows.Forms.ListBox();
            this.panelBusca = new System.Windows.Forms.Panel();
            this.groupBoxOCR = new System.Windows.Forms.GroupBox();
            this.btnLimparOCR = new System.Windows.Forms.Button();
            this.btnBuscarOCR = new System.Windows.Forms.Button();
            this.txtBuscaOCR = new System.Windows.Forms.TextBox();
            this.progressBarOCR = new System.Windows.Forms.ProgressBar();
            this.lblFiltroNome = new System.Windows.Forms.Label();
            this.txtFiltroNome = new System.Windows.Forms.TextBox();
            this.labelInfo = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panelBusca.SuspendLayout();
            this.groupBoxOCR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.arquivoToolStripMenuItem,
            this.ferramentasToolStripMenuItem,
            this.idiomaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1008, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // arquivoToolStripMenuItem
            // 
            this.arquivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.abrirToolStripMenuItem});
            this.arquivoToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.arquivoToolStripMenuItem.Name = "arquivoToolStripMenuItem";
            this.arquivoToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.arquivoToolStripMenuItem.Text = "Arquivo";
            // 
            // abrirToolStripMenuItem
            // 
            this.abrirToolStripMenuItem.Name = "abrirToolStripMenuItem";
            this.abrirToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.abrirToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.abrirToolStripMenuItem.Text = "Abrir arquivos...";
            this.abrirToolStripMenuItem.Click += new System.EventHandler(this.menuAbrir_Click);
            // 
            // ferramentasToolStripMenuItem
            // 
            this.ferramentasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exportarPNGToolStripMenuItem,
            this.importarPNGToolStripMenuItem,
            this.toolStripSeparator1,
            this.extrairSelecionadosToolStripMenuItem,
            this.importarEmMassaToolStripMenuItem});
            this.ferramentasToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.ferramentasToolStripMenuItem.Name = "ferramentasToolStripMenuItem";
            this.ferramentasToolStripMenuItem.Size = new System.Drawing.Size(84, 20);
            this.ferramentasToolStripMenuItem.Text = "Ferramentas";
            // 
            // exportarPNGToolStripMenuItem
            // 
            this.exportarPNGToolStripMenuItem.Name = "exportarPNGToolStripMenuItem";
            this.exportarPNGToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.exportarPNGToolStripMenuItem.Text = "Exportar (Único)...";
            this.exportarPNGToolStripMenuItem.Click += new System.EventHandler(this.menuExportar_Click);
            // 
            // importarPNGToolStripMenuItem
            // 
            this.importarPNGToolStripMenuItem.Name = "importarPNGToolStripMenuItem";
            this.importarPNGToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.importarPNGToolStripMenuItem.Text = "Importar (Único)...";
            this.importarPNGToolStripMenuItem.Click += new System.EventHandler(this.menuImportar_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(196, 6);
            // 
            // extrairSelecionadosToolStripMenuItem
            // 
            this.extrairSelecionadosToolStripMenuItem.Name = "extrairSelecionadosToolStripMenuItem";
            this.extrairSelecionadosToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.extrairSelecionadosToolStripMenuItem.Text = "Extrair Selecionados...";
            this.extrairSelecionadosToolStripMenuItem.Click += new System.EventHandler(this.extrairSelecionadosToolStripMenuItem_Click);
            // 
            // importarEmMassaToolStripMenuItem
            // 
            this.importarEmMassaToolStripMenuItem.Name = "importarEmMassaToolStripMenuItem";
            this.importarEmMassaToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.importarEmMassaToolStripMenuItem.Text = "Importar em Massa...";
            this.importarEmMassaToolStripMenuItem.Click += new System.EventHandler(this.importarEmMassaToolStripMenuItem_Click);
            // 
            // idiomaToolStripMenuItem
            // 
            this.idiomaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.portuguesToolStripMenuItem,
            this.englishToolStripMenuItem,
            this.espanolToolStripMenuItem});
            this.idiomaToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.idiomaToolStripMenuItem.Name = "idiomaToolStripMenuItem";
            this.idiomaToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.idiomaToolStripMenuItem.Text = "Idioma";
            // 
            // portuguesToolStripMenuItem
            // 
            this.portuguesToolStripMenuItem.Name = "portuguesToolStripMenuItem";
            this.portuguesToolStripMenuItem.Size = new System.Drawing.Size(128, 22);
            this.portuguesToolStripMenuItem.Text = "Português";
            this.portuguesToolStripMenuItem.Click += new System.EventHandler(this.MudarIdioma_Click);
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new System.Drawing.Size(128, 22);
            this.englishToolStripMenuItem.Text = "English";
            this.englishToolStripMenuItem.Click += new System.EventHandler(this.MudarIdioma_Click);
            // 
            // espanolToolStripMenuItem
            // 
            this.espanolToolStripMenuItem.Name = "espanolToolStripMenuItem";
            this.espanolToolStripMenuItem.Size = new System.Drawing.Size(128, 22);
            this.espanolToolStripMenuItem.Text = "Español";
            this.espanolToolStripMenuItem.Click += new System.EventHandler(this.MudarIdioma_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 24);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.listBoxArquivos);
            this.splitContainer1.Panel1.Controls.Add(this.panelBusca);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.splitContainer1.Panel2.Controls.Add(this.labelInfo);
            this.splitContainer1.Panel2.Controls.Add(this.pictureBox1);
            this.splitContainer1.Size = new System.Drawing.Size(1008, 637);
            this.splitContainer1.SplitterDistance = 300;
            this.splitContainer1.TabIndex = 1;
            // 
            // listBoxArquivos
            // 
            this.listBoxArquivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.listBoxArquivos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBoxArquivos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxArquivos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listBoxArquivos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.listBoxArquivos.FormattingEnabled = true;
            this.listBoxArquivos.IntegralHeight = false;
            this.listBoxArquivos.ItemHeight = 17;
            this.listBoxArquivos.Location = new System.Drawing.Point(0, 135);
            this.listBoxArquivos.Name = "listBoxArquivos";
            this.listBoxArquivos.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listBoxArquivos.Size = new System.Drawing.Size(300, 502);
            this.listBoxArquivos.TabIndex = 1;
            this.listBoxArquivos.SelectedIndexChanged += new System.EventHandler(this.listBoxArquivos_SelectedIndexChanged);
            // 
            // panelBusca
            // 
            this.panelBusca.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.panelBusca.Controls.Add(this.groupBoxOCR);
            this.panelBusca.Controls.Add(this.lblFiltroNome);
            this.panelBusca.Controls.Add(this.txtFiltroNome);
            this.panelBusca.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBusca.Location = new System.Drawing.Point(0, 0);
            this.panelBusca.Name = "panelBusca";
            this.panelBusca.Padding = new System.Windows.Forms.Padding(10);
            this.panelBusca.Size = new System.Drawing.Size(300, 135);
            this.panelBusca.TabIndex = 0;
            // 
            // groupBoxOCR
            // 
            this.groupBoxOCR.Controls.Add(this.btnLimparOCR);
            this.groupBoxOCR.Controls.Add(this.btnBuscarOCR);
            this.groupBoxOCR.Controls.Add(this.txtBuscaOCR);
            this.groupBoxOCR.Controls.Add(this.progressBarOCR);
            this.groupBoxOCR.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBoxOCR.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.groupBoxOCR.ForeColor = System.Drawing.Color.Silver;
            this.groupBoxOCR.Location = new System.Drawing.Point(10, 55);
            this.groupBoxOCR.Name = "groupBoxOCR";
            this.groupBoxOCR.Size = new System.Drawing.Size(280, 70);
            this.groupBoxOCR.TabIndex = 6;
            this.groupBoxOCR.TabStop = false;
            this.groupBoxOCR.Text = "Busca por Conteúdo (OCR)";
            // 
            // btnLimparOCR
            // 
            this.btnLimparOCR.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLimparOCR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnLimparOCR.FlatAppearance.BorderSize = 0;
            this.btnLimparOCR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimparOCR.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnLimparOCR.ForeColor = System.Drawing.Color.White;
            this.btnLimparOCR.Location = new System.Drawing.Point(245, 20);
            this.btnLimparOCR.Name = "btnLimparOCR";
            this.btnLimparOCR.Size = new System.Drawing.Size(29, 23);
            this.btnLimparOCR.TabIndex = 5;
            this.btnLimparOCR.Text = "X";
            this.btnLimparOCR.UseVisualStyleBackColor = false;
            this.btnLimparOCR.Click += new System.EventHandler(this.btnLimparOCR_Click);
            // 
            // btnBuscarOCR
            // 
            this.btnBuscarOCR.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscarOCR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnBuscarOCR.FlatAppearance.BorderSize = 0;
            this.btnBuscarOCR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarOCR.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnBuscarOCR.ForeColor = System.Drawing.Color.White;
            this.btnBuscarOCR.Location = new System.Drawing.Point(185, 20);
            this.btnBuscarOCR.Name = "btnBuscarOCR";
            this.btnBuscarOCR.Size = new System.Drawing.Size(57, 23);
            this.btnBuscarOCR.TabIndex = 4;
            this.btnBuscarOCR.Text = "Buscar";
            this.btnBuscarOCR.UseVisualStyleBackColor = false;
            this.btnBuscarOCR.Click += new System.EventHandler(this.btnBuscarOCR_Click);
            // 
            // txtBuscaOCR
            // 
            this.txtBuscaOCR.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscaOCR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.txtBuscaOCR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscaOCR.ForeColor = System.Drawing.Color.White;
            this.txtBuscaOCR.Location = new System.Drawing.Point(6, 21);
            this.txtBuscaOCR.Name = "txtBuscaOCR";
            this.txtBuscaOCR.Size = new System.Drawing.Size(173, 22);
            this.txtBuscaOCR.TabIndex = 3;
            this.txtBuscaOCR.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBuscaOCR_KeyDown);
            // 
            // progressBarOCR
            // 
            this.progressBarOCR.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBarOCR.Location = new System.Drawing.Point(3, 64);
            this.progressBarOCR.Name = "progressBarOCR";
            this.progressBarOCR.Size = new System.Drawing.Size(274, 3);
            this.progressBarOCR.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBarOCR.TabIndex = 5;
            // 
            // lblFiltroNome
            // 
            this.lblFiltroNome.AutoSize = true;
            this.lblFiltroNome.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFiltroNome.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblFiltroNome.Location = new System.Drawing.Point(10, 5);
            this.lblFiltroNome.Name = "lblFiltroNome";
            this.lblFiltroNome.Size = new System.Drawing.Size(126, 13);
            this.lblFiltroNome.TabIndex = 0;
            this.lblFiltroNome.Text = "Filtrar Nome (Arquivo):";
            // 
            // txtFiltroNome
            // 
            this.txtFiltroNome.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFiltroNome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.txtFiltroNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFiltroNome.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFiltroNome.ForeColor = System.Drawing.Color.White;
            this.txtFiltroNome.Location = new System.Drawing.Point(10, 22);
            this.txtFiltroNome.Name = "txtFiltroNome";
            this.txtFiltroNome.Size = new System.Drawing.Size(280, 25);
            this.txtFiltroNome.TabIndex = 1;
            this.txtFiltroNome.TextChanged += new System.EventHandler(this.txtFiltroNome_TextChanged);
            // 
            // labelInfo
            // 
            this.labelInfo.AutoSize = true;
            this.labelInfo.BackColor = System.Drawing.Color.Transparent;
            this.labelInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelInfo.ForeColor = System.Drawing.Color.Silver;
            this.labelInfo.Location = new System.Drawing.Point(3, 595);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(0, 15);
            this.labelInfo.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(704, 615);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 615);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(704, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(52, 17);
            this.lblStatus.Text = "Pronto...";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(1008, 661);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DKCR Texture Tool - By Heitor Spectre";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panelBusca.ResumeLayout(false);
            this.panelBusca.PerformLayout();
            this.groupBoxOCR.ResumeLayout(false);
            this.groupBoxOCR.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem arquivoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem abrirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ferramentasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportarPNGToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importarPNGToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListBox listBoxArquivos;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelBusca;
        private System.Windows.Forms.TextBox txtFiltroNome;
        private System.Windows.Forms.Label lblFiltroNome;
        private System.Windows.Forms.GroupBox groupBoxOCR;
        private System.Windows.Forms.TextBox txtBuscaOCR;
        private System.Windows.Forms.Button btnBuscarOCR;
        private System.Windows.Forms.ProgressBar progressBarOCR;
        private System.Windows.Forms.ToolStripMenuItem idiomaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem portuguesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem englishToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem espanolToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.Button btnLimparOCR;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem extrairSelecionadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importarEmMassaToolStripMenuItem;
    }
}