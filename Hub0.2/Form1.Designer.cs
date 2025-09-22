namespace Hub0._2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.FlowLayoutPanel flowJogos;
        private System.Windows.Forms.ListBox ListJogos;
        private System.Windows.Forms.PictureBox pictureIcone;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnExecutar;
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
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.flowJogos = new System.Windows.Forms.FlowLayoutPanel();
            this.ListJogos = new System.Windows.Forms.ListBox();
            this.pictureIcone = new System.Windows.Forms.PictureBox();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.btnExecutar = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();

            ((System.ComponentModel.ISupportInitialize)(this.pictureIcone)).BeginInit();

            this.SuspendLayout();

            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(12, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 23);
            this.txtSearch.TabIndex = 0;

            // 
            // flowJogos
            // 
            this.flowJogos.AutoScroll = true;
            this.flowJogos.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.flowJogos.Location = new System.Drawing.Point(12, 45);
            this.flowJogos.Name = "flowJogos";
            this.flowJogos.Size = new System.Drawing.Size(400, 380);
            this.flowJogos.TabIndex = 1;

            // 
            // ListJogos
            // 
            this.ListJogos.FormattingEnabled = true;
            this.ListJogos.ItemHeight = 15;
            this.ListJogos.Location = new System.Drawing.Point(430, 45);
            this.ListJogos.Name = "ListJogos";
            this.ListJogos.Size = new System.Drawing.Size(200, 379);
            this.ListJogos.TabIndex = 2;

            // 
            // pictureIcone
            // 
            this.pictureIcone.Location = new System.Drawing.Point(640, 45);
            this.pictureIcone.Name = "pictureIcone";
            this.pictureIcone.Size = new System.Drawing.Size(64, 64);
            this.pictureIcone.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureIcone.TabIndex = 3;
            this.pictureIcone.TabStop = false;

            // 
            // btnAdicionar
            // 
            this.btnAdicionar.Location = new System.Drawing.Point(640, 130);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(100, 30);
            this.btnAdicionar.TabIndex = 4;
            this.btnAdicionar.Text = "Adicionar";
            this.btnAdicionar.UseVisualStyleBackColor = true;

            // 
            // btnExecutar
            // 
            this.btnExecutar.Location = new System.Drawing.Point(640, 180);
            this.btnExecutar.Name = "btnExecutar";
            this.btnExecutar.Size = new System.Drawing.Size(100, 30);
            this.btnExecutar.TabIndex = 5;
            this.btnExecutar.Text = "Executar";
            this.btnExecutar.UseVisualStyleBackColor = true;

            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Executáveis (*.exe)|*.exe";
            this.openFileDialog1.Title = "Selecione um jogo";

            // 
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 440);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.flowJogos);
            this.Controls.Add(this.ListJogos);
            this.Controls.Add(this.pictureIcone);
            this.Controls.Add(this.btnAdicionar);
            this.Controls.Add(this.btnExecutar);
            this.Name = "Form1";
            this.Text = "Hub0.2";

            ((System.ComponentModel.ISupportInitialize)(this.pictureIcone)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
