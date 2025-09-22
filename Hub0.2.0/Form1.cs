using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using IWshRuntimeLibrary;
using Microsoft.Win32;

namespace Hub0._2._0
{
    public partial class Form1 : Form
    {
        private Dictionary<string, string> appsMaisUsados = new Dictionary<string, string>();
        private Dictionary<string, string> appsOutros = new Dictionary<string, string>();
        private Panel? painelArrastado = null;

        public Form1()
        {
            InitializeComponent();
            InicializarEventos();
        }

        private void InicializarEventos()
        {
            this.Load += Form1_Load;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            flowAppsMaisUsados.AllowDrop = true;
            flowAppsMaisUsados.DragOver += FlowApps_DragOver;
            flowAppsMaisUsados.DragDrop += FlowApps_DragDrop;

            flowAppsOutros.AllowDrop = true;
            flowAppsOutros.DragOver += FlowApps_DragOver;
            flowAppsOutros.DragDrop += FlowApps_DragDrop;

            btnAdicionar.Click += BtnAdicionar_Click;
            btnAbrir.Click += BtnAbrir_Click;

            TabControlApps.SelectedIndexChanged += TabControlApps_SelectedIndexChanged;
        }

        private void TabControlApps_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarListaSelecionada();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            CarregarApps();
        }

        private void CarregarApps()
        {
            appsMaisUsados.Clear();
            appsOutros.Clear();

            var maisUsados = ObterAppsMaisUsados();
            var appsMenu = ObterAppsDoMenuIniciar();
            var appsReg = ObterAppsInstalados();

            foreach (var (nome, caminho) in maisUsados)
                appsMaisUsados[nome] = caminho;

            foreach (var (nome, caminho) in appsMenu.Concat(appsReg))
            {
                if (!EhAppRelevante(nome, caminho))
                    continue;

                if (!appsMaisUsados.ContainsKey(nome) && !appsOutros.ContainsKey(nome))
                    appsOutros[nome] = caminho;
            }

            AtualizarListaSelecionada();
        }

        private void AtualizarListaSelecionada()
        {
            switch (TabControlApps.SelectedIndex)
            {
                case 0: AtualizarFlowLayout(flowAppsMaisUsados, appsMaisUsados); break;
                case 1: AtualizarFlowLayout(flowAppsOutros, appsOutros); break;
            }
        }

        private void AtualizarFlowLayout(FlowLayoutPanel painel, Dictionary<string, string> apps)
        {
            painel.Controls.Clear();
            foreach (var app in apps)
            {
                AdicionarCardApp(painel, app.Key, app.Value);
            }
        }

        private void AdicionarCardApp(FlowLayoutPanel painel, string nome, string caminho)
        {
            Icon? icone = null;
            try { icone = Icon.ExtractAssociatedIcon(caminho); } catch { }

            var painelApp = new Panel
            {
                Size = new Size(100, 120),
                Margin = new Padding(10),
                BackColor = Color.FromArgb(44, 24, 76), // Roxo escuro Card
                Tag = nome,
                BorderStyle = BorderStyle.FixedSingle
            };

            painelApp.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(130, 72, 196), 3);
                e.Graphics.DrawRectangle(pen, 0, 0, painelApp.Width - 1, painelApp.Height - 1);
            };

            var picture = new PictureBox
            {
                Size = new Size(64, 64),
                Location = new Point((painelApp.Width - 64) / 2, 5),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = icone?.ToBitmap(),
                BackColor = Color.FromArgb(58, 42, 96),
                Cursor = Cursors.Hand,
                Tag = caminho
            };
            picture.Click += (s, e) => AbrirApp(caminho);

            var label = new Label
            {
                Text = nome,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(painelApp.Width, 30),
                Location = new Point(0, picture.Bottom + 5),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            var contextMenu = new ContextMenuStrip();
            var remover = new ToolStripMenuItem("Remover");
            remover.Click += (s, e) => RemoverApp(nome, painelApp, painel);
            contextMenu.Items.Add(remover);
            painelApp.ContextMenuStrip = contextMenu;

            painelApp.MouseDown += Painel_MouseDown;

            painelApp.MouseEnter += (s, e) => painelApp.BackColor = Color.FromArgb(130, 72, 196);
            painelApp.MouseLeave += (s, e) => painelApp.BackColor = Color.FromArgb(44, 24, 76);

            painelApp.Controls.Add(picture);
            painelApp.Controls.Add(label);

            painel.Controls.Add(painelApp);
        }

        private void RemoverApp(string nome, Panel painelApp, FlowLayoutPanel painel)
        {
            var res = MessageBox.Show($"Deseja remover '{nome}'?", "Remover Aplicativo", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                painel.Controls.Remove(painelApp);
                switch (TabControlApps.SelectedIndex)
                {
                    case 0: appsMaisUsados.Remove(nome); break;
                    case 1: appsOutros.Remove(nome); break;
                }
            }
        }

        private void AbrirApp(string caminho)
        {
            try { Process.Start(caminho); }
            catch (Exception ex) { MessageBox.Show("Erro ao abrir o aplicativo:\n" + ex.Message); }
        }

        private void BtnAdicionar_Click(object? sender, EventArgs e)
        {
            openFileDialog1.Filter = "Arquivos Executáveis (*.exe)|*.exe";
            openFileDialog1.Title = "Selecione um aplicativo para adicionar";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string caminho = openFileDialog1.FileName;
                string nome = Path.GetFileName(caminho);

                switch (TabControlApps.SelectedIndex)
                {
                    case 0:
                        if (!appsMaisUsados.ContainsKey(nome)) appsMaisUsados[nome] = caminho;
                        break;
                    case 1:
                        if (!appsOutros.ContainsKey(nome)) appsOutros[nome] = caminho;
                        break;
                }

                AtualizarListaSelecionada();
            }
        }

        private void BtnAbrir_Click(object? sender, EventArgs e)
        {
            var painelAtivo = GetPainelAtivo();
            if (painelAtivo == null)
            {
                MessageBox.Show("Selecione um aplicativo antes de abrir.");
                return;
            }

            if (ListApps.SelectedItem == null)
            {
                MessageBox.Show("Selecione um aplicativo na lista.");
                return;
            }

            string nome = ListApps.SelectedItem.ToString()!;
            var dict = GetDicionarioPorIndice(TabControlApps.SelectedIndex);
            if (dict != null && dict.TryGetValue(nome, out string caminho))
            {
                AbrirApp(caminho);
            }
        }

        private FlowLayoutPanel? GetPainelAtivo()
        {
            return TabControlApps.SelectedIndex switch
            {
                0 => flowAppsMaisUsados,
                1 => flowAppsOutros,
                _ => null,
            };
        }

        private Dictionary<string, string>? GetDicionarioPorIndice(int indice)
        {
            return indice switch
            {
                0 => appsMaisUsados,
                1 => appsOutros,
                _ => null,
            };
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var painelAtivo = GetPainelAtivo();
            if (painelAtivo == null) return;

            string filtro = txtSearch.Text.Trim().ToLower();
            foreach (Control painel in painelAtivo.Controls)
            {
                var label = painel.Controls.OfType<Label>().FirstOrDefault();
                if (label != null) painel.Visible = label.Text.ToLower().Contains(filtro);
            }
        }

        private void Painel_MouseDown(object? sender, MouseEventArgs e)
        {
            if (sender is Panel painel && e.Button == MouseButtons.Left)
            {
                painelArrastado = painel;
                painel.DoDragDrop(painel, DragDropEffects.Move);
            }
        }

        private void FlowApps_DragOver(object? sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(typeof(Panel)) ? DragDropEffects.Move : DragDropEffects.None;
        }

        private void FlowApps_DragDrop(object? sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(Panel)) || painelArrastado == null) return;

            Point pt = GetPainelAtivo()?.PointToClient(new Point(e.X, e.Y)) ?? Point.Empty;
            FlowLayoutPanel? painelAtivo = GetPainelAtivo();
            if (painelAtivo == null) return;

            Control? destino = painelAtivo.Controls.Cast<Control>().FirstOrDefault(c => c.Bounds.Contains(pt));
            int index = destino != null ? painelAtivo.Controls.GetChildIndex(destino) : painelAtivo.Controls.Count - 1;
            painelAtivo.Controls.SetChildIndex(painelArrastado, index);
            painelArrastado = null;
        }

        private List<(string Name, string Path)> ObterAppsDoMenuIniciar()
        {
            var apps = new List<(string, string)>();
            string startMenuAllUsers = Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu) + @"\Programs";
            string startMenuUser = Environment.GetFolderPath(Environment.SpecialFolder.StartMenu) + @"\Programs";

            foreach (var folder in new[] { startMenuAllUsers, startMenuUser })
            {
                if (Directory.Exists(folder))
                {
                    var arquivosLnk = Directory.GetFiles(folder, "*.lnk", SearchOption.AllDirectories);
                    var shell = new WshShell();
                    foreach (var arquivo in arquivosLnk)
                    {
                        try
                        {
                            var shortcut = (IWshShortcut)shell.CreateShortcut(arquivo);
                            if (System.IO.File.Exists(shortcut.TargetPath))
                            {
                                string nome = Path.GetFileNameWithoutExtension(arquivo);
                                apps.Add((nome, shortcut.TargetPath));
                            }
                        }
                        catch { }
                    }
                }
            }
            return apps;
        }

        private List<(string Name, string InstallLocation)> ObterAppsInstalados()
        {
            var apps = new List<(string, string)>();

            string[] registryKeys = new[]
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
            };

            foreach (var root in new[] { Registry.LocalMachine, Registry.CurrentUser })
            {
                foreach (var keyPath in registryKeys)
                {
                    using (RegistryKey? key = root.OpenSubKey(keyPath))
                    {
                        if (key == null) continue;

                        foreach (string subkeyName in key.GetSubKeyNames())
                        {
                            using (RegistryKey? subkey = key.OpenSubKey(subkeyName))
                            {
                                try
                                {
                                    string? displayName = subkey?.GetValue("DisplayName") as string;
                                    string? installLocation = subkey?.GetValue("InstallLocation") as string;
                                    string? displayIcon = subkey?.GetValue("DisplayIcon") as string;

                                    if (!string.IsNullOrWhiteSpace(displayName))
                                    {
                                        string path = installLocation;
                                        if (string.IsNullOrWhiteSpace(path) && !string.IsNullOrWhiteSpace(displayIcon))
                                        {
                                            path = System.IO.Path.GetDirectoryName(displayIcon);
                                        }

                                        if (!string.IsNullOrWhiteSpace(path))
                                        {
                                            apps.Add((displayName, path));
                                        }
                                    }
                                }
                                catch
                                {
                                    
                                }
                            }
                        }
                    }
                }
            }

            return apps;
        }

        private List<(string Name, string Path)> ObterAppsMaisUsados()
        {
            var apps = new List<(string, string)>();

            var userAssistRoot = @"Software\Microsoft\Windows\CurrentVersion\Explorer\UserAssist";
            RegistryKey? userAssistKey = Registry.CurrentUser.OpenSubKey(userAssistRoot);

            if (userAssistKey != null)
            {
                foreach (var subKeyName in userAssistKey.GetSubKeyNames())
                {
                    using RegistryKey? keyCount = userAssistKey.OpenSubKey(subKeyName + @"\Count");
                    if (keyCount == null) continue;

                    foreach (var valueName in keyCount.GetValueNames())
                    {
                        try
                        {
                            byte[]? rawNameBytes = HexStringToByteArray(valueName);
                            string decodedName = Encoding.Unicode.GetString(rawNameBytes);

                            if (decodedName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                            {
                                object? val = keyCount.GetValue(valueName);
                                if (val is int count && count > 10) // Usado mais de 10 vezes
                                {
                                    string nome = System.IO.Path.GetFileNameWithoutExtension(decodedName);
                                    apps.Add((nome, decodedName));
                                }
                            }
                        }
                        catch { }
                    }
                }
            }

            return apps;
        }

        private byte[] HexStringToByteArray(string hex)
        {
            var bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }

        private static readonly string[] nomesIgnorados = {
            "manual", "help", "documentation", "debug", "verifier", "command", "release notes",
            "mapa", "character", "task", "console", "update", "driver", "package", "license", "reset", "contact"
        };

        private bool EhAppRelevante(string nome, string caminho)
        {
            string lowerNome = nome.ToLower();
            string lowerCaminho = caminho.ToLower();

            foreach (string ign in nomesIgnorados)
            {
                if (lowerNome.Contains(ign) || lowerCaminho.Contains(ign))
                    return false;
            }

            string[] excludedPaths = {
                @"c:\windows\", @"c:\programdata\", @"c:\users\public\documents", @"\appdata\roaming\"
            };

            foreach (string path in excludedPaths)
            {
                if (lowerCaminho.StartsWith(path))
                    return false;
            }

            if (!lowerCaminho.EndsWith(".exe"))
                return false;

            if (nome.Length < 3)
                return false;

            try
            {
                var ico = Icon.ExtractAssociatedIcon(caminho);
                if (ico == null)
                    return false;
            }
            catch
            {
                return false;
            }

            return true;
        }
    }
}
