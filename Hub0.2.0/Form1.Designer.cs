namespace Hub0._2._0
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl TabControlApps;
        private System.Windows.Forms.TabPage tabPage_MaisUsados;
        private System.Windows.Forms.TabPage tabPage_OutrosApps;
        private System.Windows.Forms.FlowLayoutPanel flowAppsMaisUsados;
        private System.Windows.Forms.FlowLayoutPanel flowAppsOutros;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnAbrir;
        private System.Windows.Forms.ListBox ListApps;
        private System.Windows.Forms.PictureBox pictureIcone;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            TabControlApps = new TabControl();
            tabPage_MaisUsados = new TabPage();
            flowAppsMaisUsados = new FlowLayoutPanel();
            tabPage_OutrosApps = new TabPage();
            flowAppsOutros = new FlowLayoutPanel();
            txtSearch = new TextBox();
            btnAdicionar = new Button();
            btnAbrir = new Button();
            ListApps = new ListBox();
            pictureIcone = new PictureBox();
            openFileDialog1 = new OpenFileDialog();
            TabControlApps.SuspendLayout();
            tabPage_MaisUsados.SuspendLayout();
            tabPage_OutrosApps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureIcone).BeginInit();
            SuspendLayout();
            // 
            // 
            // 
            this.BackColor = System.Drawing.Color.FromArgb(34, 20, 55); // Roxo escuro
            this.ForeColor = System.Drawing.Color.White;
            // 
            // TabControlApps
            // 
            TabControlApps.Controls.Add(tabPage_MaisUsados);
            TabControlApps.Controls.Add(tabPage_OutrosApps);
            TabControlApps.Location = new Point(12, 50);
            TabControlApps.Name = "TabControlApps";
            TabControlApps.SelectedIndex = 0;
            TabControlApps.Size = new Size(420, 400);
            TabControlApps.TabIndex = 0;
            TabControlApps.Appearance = TabAppearance.FlatButtons;
            TabControlApps.BackColor = System.Drawing.Color.FromArgb(50, 30, 80);
            TabControlApps.ForeColor = System.Drawing.Color.White;
            // 
            // tabPage_MaisUsados
            // 
            tabPage_MaisUsados.Controls.Add(flowAppsMaisUsados);
            tabPage_MaisUsados.Location = new Point(4, 24);
            tabPage_MaisUsados.Name = "tabPage_MaisUsados";
            tabPage_MaisUsados.Padding = new Padding(3);
            tabPage_MaisUsados.Size = new Size(412, 372);
            tabPage_MaisUsados.TabIndex = 0;
            tabPage_MaisUsados.Text = "Mais Usados";
            tabPage_MaisUsados.BackColor = System.Drawing.Color.FromArgb(44, 24, 76);
            tabPage_MaisUsados.ForeColor = System.Drawing.Color.White;
            // 
            // flowAppsMaisUsados
            // 
            flowAppsMaisUsados.AutoScroll = true;
            flowAppsMaisUsados.Dock = DockStyle.Fill;
            flowAppsMaisUsados.Location = new Point(3, 3);
            flowAppsMaisUsados.Name = "flowAppsMaisUsados";
            flowAppsMaisUsados.Size = new Size(406, 366);
            flowAppsMaisUsados.TabIndex = 0;
            flowAppsMaisUsados.BackColor = System.Drawing.Color.FromArgb(36, 22, 62);
            // 
            // tabPage_OutrosApps
            // 
            tabPage_OutrosApps.Controls.Add(flowAppsOutros);
            tabPage_OutrosApps.Location = new Point(4, 24);
            tabPage_OutrosApps.Name = "tabPage_OutrosApps";
            tabPage_OutrosApps.Padding = new Padding(3);
            tabPage_OutrosApps.Size = new Size(412, 372);
            tabPage_OutrosApps.TabIndex = 1;
            tabPage_OutrosApps.Text = "Todos Aplicativos";
            tabPage_OutrosApps.BackColor = System.Drawing.Color.FromArgb(44, 24, 76);
            tabPage_OutrosApps.ForeColor = System.Drawing.Color.White;
            // 
            // flowAppsOutros
            // 
            flowAppsOutros.AutoScroll = true;
            flowAppsOutros.Dock = DockStyle.Fill;
            flowAppsOutros.Location = new Point(3, 3);
            flowAppsOutros.Name = "flowAppsOutros";
            flowAppsOutros.Size = new Size(406, 366);
            flowAppsOutros.TabIndex = 0;
            flowAppsOutros.BackColor = System.Drawing.Color.FromArgb(36, 22, 62);
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(450, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(220, 23);
            txtSearch.TabIndex = 1;
            txtSearch.BackColor = System.Drawing.Color.FromArgb(58, 42, 96);
            txtSearch.ForeColor = System.Drawing.Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(680, 50);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(100, 30);
            btnAdicionar.TabIndex = 2;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.BackColor = System.Drawing.Color.FromArgb(130, 72, 196);
            btnAdicionar.ForeColor = System.Drawing.Color.White;
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(680, 100);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(100, 30);
            btnAbrir.TabIndex = 3;
            btnAbrir.Text = "Abrir";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.BackColor = System.Drawing.Color.FromArgb(130, 72, 196);
            btnAbrir.ForeColor = System.Drawing.Color.White;
            btnAbrir.FlatStyle = FlatStyle.Flat;
            btnAbrir.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            // 
            // ListApps
            // 
            ListApps.FormattingEnabled = true;
            ListApps.Location = new Point(450, 50);
            ListApps.Name = "ListApps";
            ListApps.Size = new Size(220, 394);
            ListApps.TabIndex = 4;
            ListApps.BackColor = System.Drawing.Color.FromArgb(36, 22, 62);
            ListApps.ForeColor = System.Drawing.Color.White;
            ListApps.BorderStyle = BorderStyle.FixedSingle;
            ListApps.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            // 
            // pictureIcone
            // 
            pictureIcone.Location = new Point(680, 150);
            pictureIcone.Name = "pictureIcone";
            pictureIcone.Size = new Size(64, 64);
            pictureIcone.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureIcone.TabIndex = 5;
            pictureIcone.TabStop = false;
            pictureIcone.BackColor = System.Drawing.Color.FromArgb(130, 72, 196);
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "Arquivos Executáveis (*.exe)|*.exe";
            openFileDialog1.Title = "Selecione um aplicativo para adicionar";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 465);
            Controls.Add(TabControlApps);
            Controls.Add(txtSearch);
            Controls.Add(btnAdicionar);
            Controls.Add(btnAbrir);
            Controls.Add(ListApps);
            Controls.Add(pictureIcone);
            Name = "Form1";
            Text = "Hub0.2.0";
            TabControlApps.ResumeLayout(false);
            tabPage_MaisUsados.ResumeLayout(false);
            tabPage_OutrosApps.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureIcone).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }
    }
}
