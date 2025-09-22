using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace Hub0._2
{
    public partial class Form1 : Form
    {
        private Dictionary<string, string> jogos = new Dictionary<string, string>();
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

            flowJogos.AllowDrop = true;
            flowJogos.DragOver += FlowJogos_DragOver;
            flowJogos.DragDrop += FlowJogos_DragDrop;

            btnAdicionar.Click += BtnAdicionar_Click;
            btnExecutar.Click += BtnExecutar_Click;
            ListJogos.SelectedIndexChanged += ListJogos_SelectedIndexChanged;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            CarregarJogos();
            AtualizarListaJogos();
        }

        private void CarregarJogos()
        {
            if (File.Exists("jogos.json"))
            {
                try
                {
                    var json = File.ReadAllText("jogos.json");
                    var lista = JsonSerializer.Deserialize<List<Jogo>>(json);
                    jogos.Clear();
                    if (lista != null)
                    {
                        foreach (var jogo in lista.Where(j => !string.IsNullOrWhiteSpace(j.Caminho)))
                        {
                            string nome = Path.GetFileName(jogo.Caminho);
                            jogos[nome] = jogo.Caminho;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao carregar lista de jogos: " + ex.Message);
                }
            }
        }

        private void SalvarJogos()
        {
            try
            {
                var lista = jogos.Select(j => new Jogo { Caminho = j.Value }).ToList();
                var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("jogos.json", json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar lista de jogos: " + ex.Message);
            }
        }

        private void AtualizarListaJogos()
        {
            ListJogos.Items.Clear();
            flowJogos.Controls.Clear();
            foreach (var jogo in jogos)
            {
                ListJogos.Items.Add(jogo.Key);
                AdicionarCardJogo(jogo.Key, jogo.Value);
            }
        }

        private void AdicionarCardJogo(string nome, string caminho)
        {
            Icon? icone = null;
            try
            {
                icone = Icon.ExtractAssociatedIcon(caminho);
            }
            catch { }

            var painel = new Panel
            {
                Size = new Size(100, 120),
                Margin = new Padding(10),
                BackColor = Color.FromArgb(30, 30, 30),
                Tag = nome
            };

            var picture = new PictureBox
            {
                Size = new Size(64, 64),
                Location = new Point((painel.Width - 64) / 2, 5),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Cursor = Cursors.Hand,
                Image = icone?.ToBitmap(),
                Tag = caminho
            };
            picture.Click += (s, e) => ExecutarJogo(caminho);

            var label = new Label
            {
                Text = nome,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Size = new Size(painel.Width, 30),
                Location = new Point(0, picture.Bottom + 5),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            var menu = new ContextMenuStrip();
            var remover = new ToolStripMenuItem("Remover");
            remover.Click += (s, e) => RemoverJogo(nome, painel);
            menu.Items.Add(remover);
            painel.ContextMenuStrip = menu;

            painel.MouseDown += Painel_MouseDown;

            painel.Controls.Add(picture);
            painel.Controls.Add(label);

            flowJogos.Controls.Add(painel);
        }

        private void RemoverJogo(string nome, Panel painel)
        {
            var res = MessageBox.Show($"Deseja remover '{nome}'?", "Remover Jogo", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                flowJogos.Controls.Remove(painel);
                if (jogos.Remove(nome))
                {
                    SalvarJogos();
                    ListJogos.Items.Remove(nome);
                }
            }
        }

        private void ExecutarJogo(string caminho)
        {
            try
            {
                Process.Start(caminho);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao iniciar o jogo:\n" + ex.Message);
            }
        }

        private void BtnAdicionar_Click(object? sender, EventArgs e)
        {
            openFileDialog1.Filter = "Executáveis (*.exe)|*.exe";
            openFileDialog1.Title = "Selecione um jogo";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string caminho = openFileDialog1.FileName;
                string nome = Path.GetFileName(caminho);

                if (jogos.ContainsKey(nome))
                {
                    MessageBox.Show($"O jogo '{nome}' já está na lista.");
                    return;
                }

                jogos[nome] = caminho;
                ListJogos.Items.Add(nome);
                AdicionarCardJogo(nome, caminho);
                SalvarJogos();
            }
        }

        private void BtnExecutar_Click(object? sender, EventArgs e)
        {
            if (ListJogos.SelectedItem == null)
            {
                MessageBox.Show("Selecione um jogo antes de executar.");
                return;
            }

            string nome = ListJogos.SelectedItem.ToString()!;
            if (jogos.TryGetValue(nome, out string caminho))
            {
                ExecutarJogo(caminho);
            }
        }

        private void ListJogos_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (ListJogos.SelectedItem == null)
            {
                pictureIcone.Image = null;
                return;
            }

            string nome = ListJogos.SelectedItem.ToString()!;
            if (jogos.TryGetValue(nome, out string caminho))
            {
                try
                {
                    var icone = Icon.ExtractAssociatedIcon(caminho);
                    pictureIcone.Image = icone?.ToBitmap();
                }
                catch
                {
                    pictureIcone.Image = null;
                }
            }
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            string filtro = txtSearch.Text.Trim().ToLower();

            foreach (Control painel in flowJogos.Controls)
            {
                var label = painel.Controls.OfType<Label>().FirstOrDefault();
                if (label != null)
                {
                    painel.Visible = label.Text.ToLower().Contains(filtro);
                }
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

        private void FlowJogos_DragOver(object? sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Panel)))
                e.Effect = DragDropEffects.Move;
            else
                e.Effect = DragDropEffects.None;
        }

        private void FlowJogos_DragDrop(object? sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(Panel)) || painelArrastado == null) return;

            Point pt = flowJogos.PointToClient(new Point(e.X, e.Y));

            Control? destino = flowJogos.Controls
                .Cast<Control>()
                .FirstOrDefault(control => control.Bounds.Contains(pt));

            int index = destino != null ? flowJogos.Controls.GetChildIndex(destino) : flowJogos.Controls.Count - 1;

            flowJogos.Controls.SetChildIndex(painelArrastado, index);
            painelArrastado = null;
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }

    public class Jogo
    {
        public string Caminho { get; set; } = string.Empty;
    }
}
