using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq; // Necessário para .Cast<>()
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tesseract;

namespace DKCR_TextureTool
{
    public partial class Form1 : Form
    {
        private List<TextureFile> _todosArquivos = new List<TextureFile>();
        private Localizacao _localizacao = new Localizacao();
        private string _idiomaAtual = "PT";

        public Form1()
        {
            InitializeComponent();
            menuStrip1.Renderer = new DarkRenderer();
            statusStrip1.Renderer = new DarkRenderer();
            AplicarIdioma("PT");
        }

        private class TextureFile
        {
            public string FullPath { get; set; }
            public string FileName { get; set; }
            public TextureFile(string path) { FullPath = path; FileName = Path.GetFileName(path); }
            public override string ToString() => FileName;
        }

        // =========================================================
        //                     LOCALIZAÇÃO (IDIOMAS)
        // =========================================================

        private void MudarIdioma_Click(object sender, EventArgs e)
        {
            var item = sender as ToolStripMenuItem;
            if (item == portuguesToolStripMenuItem) AplicarIdioma("PT");
            else if (item == englishToolStripMenuItem) AplicarIdioma("EN");
            else if (item == espanolToolStripMenuItem) AplicarIdioma("ES");
        }

        private void AplicarIdioma(string lang)
        {
            _idiomaAtual = lang;
            arquivoToolStripMenuItem.Text = _localizacao.Get("Menu_File", lang);
            abrirToolStripMenuItem.Text = _localizacao.Get("Menu_Open", lang);
            ferramentasToolStripMenuItem.Text = _localizacao.Get("Menu_Tools", lang);
            exportarPNGToolStripMenuItem.Text = _localizacao.Get("Menu_Export", lang);
            importarPNGToolStripMenuItem.Text = _localizacao.Get("Menu_Import", lang);
            extrairSelecionadosToolStripMenuItem.Text = _localizacao.Get("Menu_BulkExport", lang);
            importarEmMassaToolStripMenuItem.Text = _localizacao.Get("Menu_BulkImport", lang);
            idiomaToolStripMenuItem.Text = _localizacao.Get("Menu_Lang", lang);
            lblFiltroNome.Text = _localizacao.Get("Lbl_FilterName", lang);
            groupBoxOCR.Text = _localizacao.Get("Grp_OCR", lang);
            btnBuscarOCR.Text = _localizacao.Get("Btn_Search", lang);
            if (lblStatus.Text.Contains("...")) lblStatus.Text = _localizacao.Get("Status_Ready", lang);
        }

        public class Localizacao
        {
            private Dictionary<string, Dictionary<string, string>> _dict;
            public Localizacao()
            {
                _dict = new Dictionary<string, Dictionary<string, string>>
                {
                    {"Menu_File", new Dictionary<string, string>{{"PT", "Arquivo"}, {"EN", "File"}, {"ES", "Archivo"}}},
                    {"Menu_Open", new Dictionary<string, string>{{"PT", "Abrir arquivos..."}, {"EN", "Open files..."}, {"ES", "Abrir archivos..."}}},
                    {"Menu_Tools", new Dictionary<string, string>{{"PT", "Ferramentas"}, {"EN", "Tools"}, {"ES", "Herramientas"}}},
                    {"Menu_Export", new Dictionary<string, string>{{"PT", "Exportar (Único)..."}, {"EN", "Export (Single)..."}, {"ES", "Exportar (Único)..."}}},
                    {"Menu_Import", new Dictionary<string, string>{{"PT", "Importar (Único)..."}, {"EN", "Import (Single)..."}, {"ES", "Importar (Único)..."}}},
                    {"Menu_BulkExport", new Dictionary<string, string>{{"PT", "Extrair Selecionados..."}, {"EN", "Extract Selected..."}, {"ES", "Extraer Seleccionados..."}}},
                    {"Menu_BulkImport", new Dictionary<string, string>{{"PT", "Importar em Massa..."}, {"EN", "Bulk Import..."}, {"ES", "Importación Masiva..."}}},
                    {"Menu_Lang", new Dictionary<string, string>{{"PT", "Idioma"}, {"EN", "Language"}, {"ES", "Idioma"}}},
                    {"Lbl_FilterName", new Dictionary<string, string>{{"PT", "Filtrar Nome (Arquivo):"}, {"EN", "Filter Name (File):"}, {"ES", "Filtrar Nombre (Archivo):"}}},
                    {"Grp_OCR", new Dictionary<string, string>{{"PT", "Busca por Conteúdo (OCR)"}, {"EN", "Content Search (OCR)"}, {"ES", "Búsqueda por Contenido (OCR)"}}},
                    {"Btn_Search", new Dictionary<string, string>{{"PT", "Buscar"}, {"EN", "Search"}, {"ES", "Buscar"}}},
                    {"Status_Ready", new Dictionary<string, string>{{"PT", "Pronto..."}, {"EN", "Ready..."}, {"ES", "Listo..."}}},
                };
            }
            public string Get(string key, string lang) => _dict.ContainsKey(key) && _dict[key].ContainsKey(lang) ? _dict[key][lang] : key;
        }

        // =========================================================
        //          DARK THEME RENDERER
        // =========================================================
        private class DarkRenderer : ToolStripProfessionalRenderer
        {
            public DarkRenderer() : base(new DarkColors()) { }
            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) { e.TextColor = Color.White; base.OnRenderItemText(e); }
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = Color.White; base.OnRenderArrow(e); }
        }
        private class DarkColors : ProfessionalColorTable
        {
            public override Color MenuItemSelected => Color.FromArgb(60, 60, 60);
            public override Color MenuItemBorder => Color.FromArgb(80, 80, 80);
            public override Color MenuBorder => Color.FromArgb(45, 45, 48);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(60, 60, 60);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(60, 60, 60);
            public override Color MenuItemPressedGradientBegin => Color.FromArgb(45, 45, 48);
            public override Color MenuItemPressedGradientEnd => Color.FromArgb(45, 45, 48);
            public override Color ToolStripDropDownBackground => Color.FromArgb(30, 30, 30);
            public override Color ImageMarginGradientBegin => Color.FromArgb(30, 30, 30);
            public override Color ImageMarginGradientMiddle => Color.FromArgb(30, 30, 30);
            public override Color ImageMarginGradientEnd => Color.FromArgb(30, 30, 30);
            public override Color StatusStripGradientBegin => Color.FromArgb(0, 122, 204);
            public override Color StatusStripGradientEnd => Color.FromArgb(0, 122, 204);
        }

        // =========================================================
        //                  LÓGICA DE INTERFACE
        // =========================================================

        private void menuAbrir_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Texturas DKCR (*.txtr)|*.txtr|Todos os arquivos (*.*)|*.*";
                ofd.Multiselect = true;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _todosArquivos.Clear();
                    foreach (string file in ofd.FileNames) _todosArquivos.Add(new TextureFile(file));
                    txtFiltroNome.Text = ""; txtBuscaOCR.Text = "";
                    AtualizarListaCompleta();
                    if (listBoxArquivos.Items.Count > 0) listBoxArquivos.SelectedIndex = 0;
                    lblStatus.Text = $"{_todosArquivos.Count} arquivos.";
                }
            }
        }

        private void txtFiltroNome_TextChanged(object sender, EventArgs e)
        {
            string termo = txtFiltroNome.Text.Trim().ToLower();
            listBoxArquivos.BeginUpdate();
            listBoxArquivos.Items.Clear();
            if (string.IsNullOrEmpty(termo)) listBoxArquivos.Items.AddRange(_todosArquivos.ToArray());
            else foreach (var file in _todosArquivos) if (file.FileName.ToLower().Contains(termo)) listBoxArquivos.Items.Add(file);
            listBoxArquivos.EndUpdate();
        }

        private void AtualizarListaCompleta()
        {
            listBoxArquivos.Items.Clear();
            listBoxArquivos.Items.AddRange(_todosArquivos.ToArray());
        }

        private void btnLimparOCR_Click(object sender, EventArgs e)
        {
            txtBuscaOCR.Text = "";
            AtualizarListaCompleta();
            lblStatus.Text = "Lista restaurada.";
        }

        // --- ENTER PARA BUSCAR ---
        private void txtBuscaOCR_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Remove o som de "ding" do Windows
                btnBuscarOCR_Click(this, new EventArgs()); // Clica no botão via código
            }
        }

        private async void btnBuscarOCR_Click(object sender, EventArgs e)
        {
            string termo = txtBuscaOCR.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(termo)) { AtualizarListaCompleta(); return; }
            btnBuscarOCR.Enabled = false; txtBuscaOCR.Enabled = false; txtFiltroNome.Enabled = false; btnLimparOCR.Enabled = false;
            progressBarOCR.Value = 0; progressBarOCR.Maximum = _todosArquivos.Count;
            lblStatus.Text = "Lendo texto nas imagens...";
            listBoxArquivos.BeginUpdate(); listBoxArquivos.Items.Clear();
            try
            {
                if (!Directory.Exists("./tessdata")) { MessageBox.Show("Pasta 'tessdata' faltando!"); AtualizarListaCompleta(); return; }
                var arquivosEncontrados = await Task.Run(() => BuscarTextoEmArquivos(termo));
                listBoxArquivos.Items.AddRange(arquivosEncontrados.ToArray());
                string msg = arquivosEncontrados.Count == 0 ? "Nenhum resultado." : $"{arquivosEncontrados.Count} encontrados.";
                MessageBox.Show(msg); lblStatus.Text = msg;
            }
            catch (Exception ex) { MessageBox.Show($"Erro OCR: {ex.Message}"); AtualizarListaCompleta(); }
            finally
            {
                btnBuscarOCR.Enabled = true; txtBuscaOCR.Enabled = true; txtFiltroNome.Enabled = true; btnLimparOCR.Enabled = true;
                progressBarOCR.Value = 0; listBoxArquivos.EndUpdate();
            }
        }

        private List<TextureFile> BuscarTextoEmArquivos(string termo)
        {
            List<TextureFile> encontrados = new List<TextureFile>();
            try
            {
                using (var engine = new TesseractEngine(@"./tessdata", "eng", EngineMode.Default))
                {
                    int contador = 0;
                    foreach (var file in _todosArquivos)
                    {
                        contador++; this.Invoke(new Action(() => progressBarOCR.Value = contador));
                        try
                        {
                            using (Bitmap bmp = CarregarTexturaWii(file.FullPath))
                            using (var page = engine.Process(bmp))
                            {
                                if (!string.IsNullOrEmpty(page.GetText()) && page.GetText().ToLower().Contains(termo)) encontrados.Add(file);
                            }
                        }
                        catch { }
                    }
                }
            }
            catch (Exception ex) { this.Invoke(new Action(() => MessageBox.Show("Erro Tesseract: " + ex.Message))); }
            return encontrados;
        }

        private void listBoxArquivos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxArquivos.SelectedItem is TextureFile selectedFile)
            {
                try
                {
                    Bitmap bmp = CarregarTexturaWii(selectedFile.FullPath);
                    if (pictureBox1.Image != null) pictureBox1.Image.Dispose();
                    pictureBox1.Image = bmp;
                    labelInfo.Text = $"{selectedFile.FileName} | {bmp.Width}x{bmp.Height} | {bmp.Tag}";
                }
                catch (Exception ex) { MessageBox.Show($"Erro: {ex.Message}"); }
            }
        }

        // --- ÚNICO: EXPORTAR ---
        private void menuExportar_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null || !(listBoxArquivos.SelectedItem is TextureFile selectedFile)) return;
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Imagem PNG|*.png";
                sfd.FileName = Path.GetFileNameWithoutExtension(selectedFile.FileName) + ".png";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                    MessageBox.Show("Exportado!");
                }
            }
        }

        // --- ÚNICO: IMPORTAR ---
        private void menuImportar_Click(object sender, EventArgs e)
        {
            if (!(listBoxArquivos.SelectedItem is TextureFile selectedFile)) return;
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagem PNG|*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Bitmap png = new Bitmap(ofd.FileName)) SalvarTexturaWii(selectedFile.FullPath, png);
                        listBoxArquivos_SelectedIndexChanged(null, null);
                        MessageBox.Show("Importado!");
                    }
                    catch (Exception ex) { MessageBox.Show($"Erro: {ex.Message}"); }
                }
            }
        }

        // --- EM MASSA: EXTRAIR SELECIONADOS (AUTOMÁTICO NA PASTA PNG) ---
        private async void extrairSelecionadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var selecionados = listBoxArquivos.SelectedItems.Cast<TextureFile>().ToList();
            if (selecionados.Count == 0) { MessageBox.Show("Selecione pelo menos um arquivo na lista."); return; }

            // Pega o diretório do primeiro arquivo selecionado
            string rootDir = Path.GetDirectoryName(selecionados[0].FullPath);
            string pngDir = Path.Combine(rootDir, "PNG");

            // Cria a pasta PNG se não existir
            if (!Directory.Exists(pngDir)) Directory.CreateDirectory(pngDir);

            lblStatus.Text = $"Extraindo {selecionados.Count} imagens para: {pngDir}";
            progressBarOCR.Maximum = selecionados.Count;
            progressBarOCR.Value = 0;

            await Task.Run(() =>
            {
                int count = 0;
                foreach (var file in selecionados)
                {
                    try
                    {
                        using (Bitmap bmp = CarregarTexturaWii(file.FullPath))
                        {
                            string outputName = Path.GetFileNameWithoutExtension(file.FileName) + ".png";
                            string savePath = Path.Combine(pngDir, outputName);
                            bmp.Save(savePath, System.Drawing.Imaging.ImageFormat.Png);
                        }
                    }
                    catch { }
                    count++;
                    this.Invoke(new Action(() => progressBarOCR.Value = count));
                }
            });

            lblStatus.Text = "Extração concluída!";
            MessageBox.Show($"Arquivos extraídos com sucesso para:\n{pngDir}");
            progressBarOCR.Value = 0;
        }

        // --- EM MASSA: IMPORTAR DE PASTA (AUTOMÁTICO DA PASTA PNG) ---
        private async void importarEmMassaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_todosArquivos.Count == 0) { MessageBox.Show("Abra arquivos TXTR primeiro."); return; }

            // Define o diretório baseado no primeiro arquivo aberto
            string rootDir = Path.GetDirectoryName(_todosArquivos[0].FullPath);
            string pngDir = Path.Combine(rootDir, "PNG");

            if (!Directory.Exists(pngDir))
            {
                MessageBox.Show($"A pasta 'PNG' não foi encontrada em:\n{rootDir}\n\nCrie a pasta 'PNG' e coloque suas imagens lá.");
                return;
            }

            var pngFiles = Directory.GetFiles(pngDir, "*.png");
            if (pngFiles.Length == 0) { MessageBox.Show("Nenhum arquivo .png encontrado na pasta PNG."); return; }

            lblStatus.Text = $"Procurando correspondências em {pngFiles.Length} PNGs...";
            progressBarOCR.Maximum = pngFiles.Length;
            progressBarOCR.Value = 0;

            int importados = 0;

            await Task.Run(() =>
            {
                int count = 0;
                foreach (var pngPath in pngFiles)
                {
                    string pngNameNoExt = Path.GetFileNameWithoutExtension(pngPath);

                    // Busca correspondência exata de nome (Case Insensitive)
                    var targetTxtr = _todosArquivos.FirstOrDefault(t => Path.GetFileNameWithoutExtension(t.FileName).Equals(pngNameNoExt, StringComparison.OrdinalIgnoreCase));

                    if (targetTxtr != null)
                    {
                        try
                        {
                            using (Bitmap png = new Bitmap(pngPath))
                            {
                                SalvarTexturaWii(targetTxtr.FullPath, png);
                            }
                            importados++;
                        }
                        catch { }
                    }
                    count++;
                    this.Invoke(new Action(() => progressBarOCR.Value = count));
                }
            });

            lblStatus.Text = $"Importação finalizada. {importados} arquivos atualizados.";
            MessageBox.Show($"Processo finalizado!\nLocal: {pngDir}\nArquivos importados: {importados}");

            listBoxArquivos_SelectedIndexChanged(null, null);
            progressBarOCR.Value = 0;
        }


        // =========================================================
        //                 LÓGICA DE LEITURA (DECODE)
        // =========================================================

        private Bitmap CarregarTexturaWii(string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (BinaryReader br = new BinaryReader(fs))
            {
                uint format = ReadUInt32BE(br);
                ushort width = ReadUInt16BE(br);
                ushort height = ReadUInt16BE(br);
                fs.Seek(4, SeekOrigin.Current);
                if (width == 0 || height == 0) throw new Exception("Dimensões inválidas.");
                byte[] rawImage = new byte[width * height * 4];
                string formatName = "Unknown";
                switch (format)
                {
                    case 3: formatName = "ID 3 (IA8)"; DecodificarIA8_Read(br, width, height, rawImage); break;
                    case 5: formatName = "ID 5 (RGB565)"; DecodificarRGB565_Read(br, width, height, rawImage); break;
                    case 7: formatName = "ID 7 (RGB565)"; DecodificarRGB565_Read(br, width, height, rawImage); break;
                    case 8: formatName = "ID 8 (RGB5A3)"; DecodificarRGB5A3_Read(br, width, height, rawImage); break;
                    case 9: formatName = "ID 9 (RGBA8)"; DecodificarRGBA8_Read(br, width, height, rawImage); break;
                    case 10: formatName = "ID 10 (CMPR/DXT1)"; DecodificarCMPR_Read(br, width, height, rawImage); break;
                    default: throw new Exception($"Formato ID {format} não suportado.");
                }
                Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
                bmp.Tag = formatName;
                BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bmp.PixelFormat);
                Marshal.Copy(rawImage, 0, bmpData.Scan0, rawImage.Length);
                bmp.UnlockBits(bmpData);
                bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);
                return bmp;
            }
        }

        private void DecodificarIA8_Read(BinaryReader br, int width, int height, byte[] output)
        {
            int tilesX = (width + 3) / 4; int tilesY = (height + 3) / 4;
            for (int ty = 0; ty < tilesY; ty++) for (int tx = 0; tx < tilesX; tx++)
                {
                    byte[] t = br.ReadBytes(32); if (t.Length < 32) break;
                    for (int i = 0; i < 16; i++)
                    {
                        byte a = t[i * 2], v = t[i * 2 + 1];
                        int gx = tx * 4 + (i % 4), gy = ty * 4 + (i / 4);
                        if (gx < width && gy < height) { int idx = (gy * width + gx) * 4; output[idx] = v; output[idx + 1] = v; output[idx + 2] = v; output[idx + 3] = a; }
                    }
                }
        }
        private void DecodificarRGB565_Read(BinaryReader br, int width, int height, byte[] output)
        {
            int tilesX = (width + 3) / 4; int tilesY = (height + 3) / 4;
            for (int ty = 0; ty < tilesY; ty++) for (int tx = 0; tx < tilesX; tx++)
                {
                    byte[] t = br.ReadBytes(32); if (t.Length < 32) break;
                    for (int i = 0; i < 16; i++)
                    {
                        ushort p = (ushort)((t[i * 2] << 8) | t[i * 2 + 1]);
                        byte r = Expand5to8((p >> 11) & 0x1F), g = Expand6to8((p >> 5) & 0x3F), b = Expand5to8(p & 0x1F);
                        int gx = tx * 4 + (i % 4), gy = ty * 4 + (i / 4);
                        if (gx < width && gy < height) { int idx = (gy * width + gx) * 4; output[idx] = b; output[idx + 1] = g; output[idx + 2] = r; output[idx + 3] = 255; }
                    }
                }
        }
        private void DecodificarRGB5A3_Read(BinaryReader br, int width, int height, byte[] output)
        {
            int tilesX = (width + 3) / 4; int tilesY = (height + 3) / 4;
            for (int ty = 0; ty < tilesY; ty++) for (int tx = 0; tx < tilesX; tx++)
                {
                    byte[] t = br.ReadBytes(32); if (t.Length < 32) break;
                    for (int i = 0; i < 16; i++)
                    {
                        ushort p = (ushort)((t[i * 2] << 8) | t[i * 2 + 1]);
                        byte r, g, b, a;
                        if ((p & 0x8000) != 0) { a = 255; r = Expand5to8((p >> 10) & 0x1F); g = Expand5to8((p >> 5) & 0x1F); b = Expand5to8(p & 0x1F); }
                        else { a = Expand3to8((p >> 12) & 0x7); r = Expand4to8((p >> 8) & 0xF); g = Expand4to8((p >> 4) & 0xF); b = Expand4to8(p & 0xF); }
                        int gx = tx * 4 + (i % 4), gy = ty * 4 + (i / 4);
                        if (gx < width && gy < height) { int idx = (gy * width + gx) * 4; output[idx] = b; output[idx + 1] = g; output[idx + 2] = r; output[idx + 3] = a; }
                    }
                }
        }
        private void DecodificarRGBA8_Read(BinaryReader br, int width, int height, byte[] output)
        {
            int tilesX = (width + 3) / 4; int tilesY = (height + 3) / 4;
            for (int ty = 0; ty < tilesY; ty++) for (int tx = 0; tx < tilesX; tx++)
                {
                    byte[] t = br.ReadBytes(64); if (t.Length < 64) break;
                    for (int i = 0; i < 16; i++)
                    {
                        byte a = t[i * 2], r = t[i * 2 + 1], g = t[32 + i * 2], b = t[32 + i * 2 + 1];
                        int gx = tx * 4 + (i % 4), gy = ty * 4 + (i / 4);
                        if (gx < width && gy < height) { int idx = (gy * width + gx) * 4; output[idx] = b; output[idx + 1] = g; output[idx + 2] = r; output[idx + 3] = a; }
                    }
                }
        }
        private void DecodificarCMPR_Read(BinaryReader br, int width, int height, byte[] output)
        {
            int tilesX = (width + 7) / 8; int tilesY = (height + 7) / 8;
            for (int ty = 0; ty < tilesY; ty++) for (int tx = 0; tx < tilesX; tx++)
                {
                    byte[] t = br.ReadBytes(32); if (t.Length < 32) break;
                    for (int blk = 0; blk < 4; blk++)
                    {
                        int sx = (blk % 2) * 4, sy = (blk / 2) * 4;
                        byte[] dxt = new byte[8]; Array.Copy(t, blk * 8, dxt, 0, 8);
                        Color[] c = DecodificarCoresDXT1(dxt); byte[] idx = DecodificarIndicesDXT1(dxt);
                        for (int py = 0; py < 4; py++) for (int px = 0; px < 4; px++)
                            {
                                int gx = tx * 8 + sx + px, gy = ty * 8 + sy + py;
                                if (gx < width && gy < height)
                                {
                                    Color cl = c[idx[py * 4 + px]];
                                    int pos = (gy * width + gx) * 4;
                                    output[pos] = cl.B; output[pos + 1] = cl.G; output[pos + 2] = cl.R; output[pos + 3] = cl.A;
                                }
                            }
                    }
                }
        }

        // =========================================================
        //                 LÓGICA DE ESCRITA (ENCODE)
        // =========================================================

        private void SalvarTexturaWii(string txtrPath, Bitmap inputBmp)
        {
            uint format;
            byte[] header;

            // 1. LER O CABEÇALHO ORIGINAL PARA SABER O FORMATO
            using (FileStream fs = new FileStream(txtrPath, FileMode.Open, FileAccess.Read))
            using (BinaryReader br = new BinaryReader(fs))
            {
                // Lê os 12 primeiros bytes (cabeçalho padrão do Wii)
                header = br.ReadBytes(12);

                // Volta para ler o formato (Inteiro de 4 bytes na posição 0)
                fs.Seek(0, SeekOrigin.Begin);
                format = ReadUInt32BE(br);

                // Nota: Não lemos mais width/height do arquivo original para travar a importação.
                // Vamos usar as dimensões do PNG novo!
            }

            // 2. ATUALIZAR O CABEÇALHO COM AS NOVAS DIMENSÕES
            // O Wii usa Big Endian, então precisamos inverter os bytes se estivermos em PC (Little Endian)

            ushort newWidth = (ushort)inputBmp.Width;
            ushort newHeight = (ushort)inputBmp.Height;

            byte[] wBytes = BitConverter.GetBytes(newWidth);
            byte[] hBytes = BitConverter.GetBytes(newHeight);

            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(wBytes);
                Array.Reverse(hBytes);
            }

            // A largura fica nos bytes 4 e 5
            header[4] = wBytes[0];
            header[5] = wBytes[1];

            // A altura fica nos bytes 6 e 7
            header[6] = hBytes[0];
            header[7] = hBytes[1];

            // 3. PREPARAR A IMAGEM
            Bitmap bmp = (Bitmap)inputBmp.Clone();
            bmp.RotateFlip(RotateFlipType.RotateNoneFlipY); // Wii lê de baixo pra cima

            byte[] data = null;

            // 4. CODIFICAR OS DADOS
            switch (format)
            {
                case 3: data = EncodeIA8(bmp); break;
                case 5: // RGB565
                case 7: data = EncodeRGB565(bmp); break;
                case 8: data = EncodeRGB5A3(bmp); break;
                case 9: data = EncodeRGBA8(bmp); break;
                case 10: data = EncodeCMPR(bmp); break;
                default: throw new Exception($"Formato ID {format} não suportado para escrita.");
            }

            // 5. ESCREVER O ARQUIVO FINAL (Cabeçalho Editado + Novos Dados)
            using (FileStream fs = new FileStream(txtrPath, FileMode.Create, FileAccess.Write))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(header); // Escreve o cabeçalho com o tamanho atualizado
                bw.Write(data);   // Escreve os dados da imagem nova
            }

            bmp.Dispose();
        }

        private byte[] EncodeIA8(Bitmap bmp)
        {
            byte[] o = new byte[bmp.Width * bmp.Height * 2]; int off = 0;
            int txs = (bmp.Width + 3) / 4, tys = (bmp.Height + 3) / 4;
            for (int ty = 0; ty < tys; ty++) for (int tx = 0; tx < txs; tx++) for (int i = 0; i < 16; i++)
                    {
                        int px = tx * 4 + (i % 4), py = ty * 4 + (i / 4);
                        byte a = 0, v = 0;
                        if (px < bmp.Width && py < bmp.Height) { Color c = bmp.GetPixel(px, py); a = c.A; v = (byte)((c.R + c.G + c.B) / 3); }
                        o[off++] = a; o[off++] = v;
                    }
            return o;
        }
        private byte[] EncodeRGB565(Bitmap bmp)
        {
            byte[] o = new byte[bmp.Width * bmp.Height * 2]; int off = 0;
            int txs = (bmp.Width + 3) / 4, tys = (bmp.Height + 3) / 4;
            for (int ty = 0; ty < tys; ty++) for (int tx = 0; tx < txs; tx++) for (int i = 0; i < 16; i++)
                    {
                        ushort v = 0; int px = tx * 4 + (i % 4), py = ty * 4 + (i / 4);
                        if (px < bmp.Width && py < bmp.Height) { Color c = bmp.GetPixel(px, py); v = (ushort)(((c.R >> 3) << 11) | ((c.G >> 2) << 5) | (c.B >> 3)); }
                        o[off++] = (byte)(v >> 8); o[off++] = (byte)(v & 0xFF);
                    }
            return o;
        }
        private byte[] EncodeRGB5A3(Bitmap bmp)
        {
            byte[] o = new byte[bmp.Width * bmp.Height * 2]; int off = 0;
            int txs = (bmp.Width + 3) / 4, tys = (bmp.Height + 3) / 4;
            for (int ty = 0; ty < tys; ty++) for (int tx = 0; tx < txs; tx++) for (int i = 0; i < 16; i++)
                    {
                        ushort v = 0; int px = tx * 4 + (i % 4), py = ty * 4 + (i / 4);
                        if (px < bmp.Width && py < bmp.Height)
                        {
                            Color c = bmp.GetPixel(px, py);
                            if (c.A < 224) v = (ushort)(((c.A >> 5) << 12) | ((c.R >> 4) << 8) | ((c.G >> 4) << 4) | (c.B >> 4));
                            else v = (ushort)(0x8000 | ((c.R >> 3) << 10) | ((c.G >> 3) << 5) | (c.B >> 3));
                        }
                        o[off++] = (byte)(v >> 8); o[off++] = (byte)(v & 0xFF);
                    }
            return o;
        }
        private byte[] EncodeRGBA8(Bitmap bmp)
        {
            byte[] o = new byte[bmp.Width * bmp.Height * 4]; int off = 0;
            int txs = (bmp.Width + 3) / 4, tys = (bmp.Height + 3) / 4;
            for (int ty = 0; ty < tys; ty++) for (int tx = 0; tx < txs; tx++)
                {
                    byte[] ar = new byte[32], gb = new byte[32];
                    for (int i = 0; i < 16; i++)
                    {
                        int px = tx * 4 + (i % 4), py = ty * 4 + (i / 4);
                        if (px < bmp.Width && py < bmp.Height) { Color c = bmp.GetPixel(px, py); ar[i * 2] = c.A; ar[i * 2 + 1] = c.R; gb[i * 2] = c.G; gb[i * 2 + 1] = c.B; }
                    }
                    Array.Copy(ar, 0, o, off, 32); Array.Copy(gb, 0, o, off + 32, 32); off += 64;
                }
            return o;
        }
        private byte[] EncodeCMPR(Bitmap bmp)
        {
            byte[] o = new byte[(bmp.Width * bmp.Height) / 2]; int off = 0;
            int txs = (bmp.Width + 7) / 8, tys = (bmp.Height + 7) / 8;
            for (int ty = 0; ty < tys; ty++) for (int tx = 0; tx < txs; tx++) for (int s = 0; s < 4; s++)
                    {
                        int sx = (s % 2) * 4, sy = (s / 2) * 4; Color[] p = new Color[16];
                        for (int py = 0; py < 4; py++) for (int px = 0; px < 4; px++)
                            {
                                int gx = tx * 8 + sx + px, gy = ty * 8 + sy + py;
                                p[py * 4 + px] = (gx < bmp.Width && gy < bmp.Height) ? bmp.GetPixel(gx, gy) : Color.Black;
                            }
                        Array.Copy(CompressDXT1Block(p), 0, o, off, 8); off += 8;
                    }
            return o;
        }

        private byte[] CompressDXT1Block(Color[] p)
        {
            int maxR = 0, maxG = 0, maxB = 0, minR = 255, minG = 255, minB = 255;
            foreach (var c in p)
            {
                if (c.A < 128) continue;
                maxR = Math.Max(maxR, c.R); maxG = Math.Max(maxG, c.G); maxB = Math.Max(maxB, c.B);
                minR = Math.Min(minR, c.R); minG = Math.Min(minG, c.G); minB = Math.Min(minB, c.B);
            }
            ushort c0 = (ushort)(((maxR >> 3) << 11) | ((maxG >> 2) << 5) | (maxB >> 3));
            ushort c1 = (ushort)(((minR >> 3) << 11) | ((minG >> 2) << 5) | (minB >> 3));
            if (c0 < c1) { ushort t = c0; c0 = c1; c1 = t; }
            Color[] pal = { RGB565toColor(c0), RGB565toColor(c1), LerpColor(RGB565toColor(c0), RGB565toColor(c1), 2, 1, 3), LerpColor(RGB565toColor(c0), RGB565toColor(c1), 1, 2, 3) };
            uint idx = 0;
            for (int i = 0; i < 16; i++)
            {
                int best = 0, dist = int.MaxValue;
                if (p[i].A < 128) best = 3;
                else for (int j = 0; j < 4; j++)
                    {
                        int d = (p[i].R - pal[j].R) * (p[i].R - pal[j].R) + (p[i].G - pal[j].G) * (p[i].G - pal[j].G) + (p[i].B - pal[j].B) * (p[i].B - pal[j].B);
                        if (d < dist) { dist = d; best = j; }
                    }
                idx |= (uint)(best << (30 - i * 2));
            }
            return new byte[] { (byte)(c0 >> 8), (byte)(c0 & 0xFF), (byte)(c1 >> 8), (byte)(c1 & 0xFF), (byte)((idx >> 24) & 0xFF), (byte)((idx >> 16) & 0xFF), (byte)((idx >> 8) & 0xFF), (byte)(idx & 0xFF) };
        }

        private Color RGB565toColor(ushort v) { int r = (v >> 11) & 0x1F, g = (v >> 5) & 0x3F, b = v & 0x1F; return Color.FromArgb(255, (r << 3) | (r >> 2), (g << 2) | (g >> 4), (b << 3) | (b >> 2)); }
        private Color LerpColor(Color c1, Color c2, int w1, int w2, int d) { return Color.FromArgb(255, (c1.R * w1 + c2.R * w2) / d, (c1.G * w1 + c2.G * w2) / d, (c1.B * w1 + c2.B * w2) / d); }
        private Color[] DecodificarCoresDXT1(byte[] b) { ushort c0 = (ushort)((b[0] << 8) | b[1]), c1 = (ushort)((b[2] << 8) | b[3]); Color C0 = RGB565toColor(c0), C1 = RGB565toColor(c1); if (c0 > c1) return new[] { C0, C1, LerpColor(C0, C1, 2, 1, 3), LerpColor(C0, C1, 1, 2, 3) }; else return new[] { C0, C1, LerpColor(C0, C1, 1, 1, 2), Color.Transparent }; }
        private byte[] DecodificarIndicesDXT1(byte[] b) { byte[] i = new byte[16]; for (int y = 0; y < 4; y++) { byte r = b[4 + y]; for (int x = 0; x < 4; x++) i[y * 4 + x] = (byte)((r >> (6 - x * 2)) & 3); } return i; }
        private byte Expand5to8(int v) => (byte)((v << 3) | (v >> 2));
        private byte Expand6to8(int v) => (byte)((v << 2) | (v >> 4));
        private byte Expand4to8(int v) => (byte)((v << 4) | v);
        private byte Expand3to8(int v) => (byte)((v << 5) | (v << 2) | (v >> 1));
        private uint ReadUInt32BE(BinaryReader b) { byte[] d = b.ReadBytes(4); Array.Reverse(d); return BitConverter.ToUInt32(d, 0); }
        private ushort ReadUInt16BE(BinaryReader b) { byte[] d = b.ReadBytes(2); Array.Reverse(d); return BitConverter.ToUInt16(d, 0); }
    }
}