namespace SistemaVotaciones.froms
{
    partial class frmEstadisticas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnExportar = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnlGrafica = new System.Windows.Forms.Label();
            this.cmbPadron = new System.Windows.Forms.ComboBox();
            this.button2 = new System.Windows.Forms.Button();
            this.pnlCuerpo = new System.Windows.Forms.Panel();
            this.lblPadronFiltro = new System.Windows.Forms.Label();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.lblTopTitulo = new System.Windows.Forms.Label();
            this.dgvPlanchas = new System.Windows.Forms.DataGridView();
            this.lblGraficaTitulo = new System.Windows.Forms.Label();
            this.lblResumenTitulo = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlCuerpo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlanchas)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(942, 55);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(419, 19);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(198, 16);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "ESTADÍSTICAS DE VOTACIÓN";
            // 
            // btnExportar
            // 
            this.btnExportar.Location = new System.Drawing.Point(597, 377);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(198, 23);
            this.btnExportar.TabIndex = 2;
            this.btnExportar.Text = "📋 Exportar";
            this.btnExportar.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(208, 386);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 100);
            this.panel2.TabIndex = 3;
            // 
            // pnlGrafica
            // 
            this.pnlGrafica.AutoSize = true;
            this.pnlGrafica.Location = new System.Drawing.Point(875, 104);
            this.pnlGrafica.Name = "pnlGrafica";
            this.pnlGrafica.Size = new System.Drawing.Size(44, 16);
            this.pnlGrafica.TabIndex = 4;
            this.pnlGrafica.Text = "label2";
            // 
            // cmbPadron
            // 
            this.cmbPadron.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPadron.FormattingEnabled = true;
            this.cmbPadron.Location = new System.Drawing.Point(502, 460);
            this.cmbPadron.Name = "cmbPadron";
            this.cmbPadron.Size = new System.Drawing.Size(95, 24);
            this.cmbPadron.TabIndex = 5;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(647, 454);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(136, 23);
            this.button2.TabIndex = 6;
            this.button2.Text = "🔍 Cargar";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // pnlCuerpo
            // 
            this.pnlCuerpo.Controls.Add(this.lblResumenTitulo);
            this.pnlCuerpo.Controls.Add(this.lblGraficaTitulo);
            this.pnlCuerpo.Controls.Add(this.lblTopTitulo);
            this.pnlCuerpo.Controls.Add(this.pnlGrafica);
            this.pnlCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCuerpo.Location = new System.Drawing.Point(0, 0);
            this.pnlCuerpo.Name = "pnlCuerpo";
            this.pnlCuerpo.Size = new System.Drawing.Size(942, 593);
            this.pnlCuerpo.TabIndex = 7;
            // 
            // lblPadronFiltro
            // 
            this.lblPadronFiltro.AutoSize = true;
            this.lblPadronFiltro.Location = new System.Drawing.Point(729, 231);
            this.lblPadronFiltro.Name = "lblPadronFiltro";
            this.lblPadronFiltro.Size = new System.Drawing.Size(54, 16);
            this.lblPadronFiltro.TabIndex = 8;
            this.lblPadronFiltro.Text = "Padrón:";
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(0, 55);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(942, 46);
            this.pnlFiltros.TabIndex = 9;
            // 
            // lblTopTitulo
            // 
            this.lblTopTitulo.AutoSize = true;
            this.lblTopTitulo.Location = new System.Drawing.Point(553, 139);
            this.lblTopTitulo.Name = "lblTopTitulo";
            this.lblTopTitulo.Size = new System.Drawing.Size(152, 16);
            this.lblTopTitulo.TabIndex = 10;
            this.lblTopTitulo.Text = "POSICIÓN ELECTORAL";
            // 
            // dgvPlanchas
            // 
            this.dgvPlanchas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlanchas.Location = new System.Drawing.Point(12, 431);
            this.dgvPlanchas.Name = "dgvPlanchas";
            this.dgvPlanchas.RowHeadersWidth = 51;
            this.dgvPlanchas.RowTemplate.Height = 24;
            this.dgvPlanchas.Size = new System.Drawing.Size(240, 150);
            this.dgvPlanchas.TabIndex = 11;
            // 
            // lblGraficaTitulo
            // 
            this.lblGraficaTitulo.AutoSize = true;
            this.lblGraficaTitulo.Location = new System.Drawing.Point(462, 231);
            this.lblGraficaTitulo.Name = "lblGraficaTitulo";
            this.lblGraficaTitulo.Size = new System.Drawing.Size(174, 16);
            this.lblGraficaTitulo.TabIndex = 5;
            this.lblGraficaTitulo.Text = "DISTRIBUCIÓN DE VOTOS";
            // 
            // lblResumenTitulo
            // 
            this.lblResumenTitulo.AutoSize = true;
            this.lblResumenTitulo.Location = new System.Drawing.Point(680, 312);
            this.lblResumenTitulo.Name = "lblResumenTitulo";
            this.lblResumenTitulo.Size = new System.Drawing.Size(142, 16);
            this.lblResumenTitulo.TabIndex = 11;
            this.lblResumenTitulo.Text = "RESUMEN GENERAL";
            // 
            // frmEstadisticas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(942, 593);
            this.Controls.Add(this.dgvPlanchas);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.lblPadronFiltro);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.cmbPadron);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlCuerpo);
            this.Name = "frmEstadisticas";
            this.Text = "frmEstadisticas";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCuerpo.ResumeLayout(false);
            this.pnlCuerpo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlanchas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label pnlGrafica;
        private System.Windows.Forms.ComboBox cmbPadron;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel pnlCuerpo;
        private System.Windows.Forms.Label lblPadronFiltro;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Label lblTopTitulo;
        private System.Windows.Forms.DataGridView dgvPlanchas;
        private System.Windows.Forms.Label lblGraficaTitulo;
        private System.Windows.Forms.Label lblResumenTitulo;
    }
}