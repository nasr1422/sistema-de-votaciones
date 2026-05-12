namespace SistemaVotaciones.froms
{
    partial class frmPlanchas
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
            this.btnNuevaPlancha = new System.Windows.Forms.Button();
            this.pnlCuerpo = new System.Windows.Forms.Panel();
            this.pnlLista = new System.Windows.Forms.Panel();
            this.flpPlanchas = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlDetalle = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlCuerpo.SuspendLayout();
            this.flpPlanchas.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(932, 55);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(356, 19);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(179, 16);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "PLANCHAS ELECTORALES";
            // 
            // btnNuevaPlancha
            // 
            this.btnNuevaPlancha.Location = new System.Drawing.Point(401, 222);
            this.btnNuevaPlancha.Name = "btnNuevaPlancha";
            this.btnNuevaPlancha.Size = new System.Drawing.Size(75, 23);
            this.btnNuevaPlancha.TabIndex = 1;
            this.btnNuevaPlancha.Text = "➕ Nueva Plancha";
            this.btnNuevaPlancha.UseVisualStyleBackColor = true;
            // 
            // pnlCuerpo
            // 
            this.pnlCuerpo.Controls.Add(this.btnNuevaPlancha);
            this.pnlCuerpo.Controls.Add(this.pnlLista);
            this.pnlCuerpo.Controls.Add(this.flpPlanchas);
            this.pnlCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCuerpo.Location = new System.Drawing.Point(0, 0);
            this.pnlCuerpo.Name = "pnlCuerpo";
            this.pnlCuerpo.Size = new System.Drawing.Size(932, 573);
            this.pnlCuerpo.TabIndex = 2;
            // 
            // pnlLista
            // 
            this.pnlLista.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlLista.Location = new System.Drawing.Point(592, 0);
            this.pnlLista.Name = "pnlLista";
            this.pnlLista.Size = new System.Drawing.Size(340, 573);
            this.pnlLista.TabIndex = 0;
            // 
            // flpPlanchas
            // 
            this.flpPlanchas.Controls.Add(this.pnlDetalle);
            this.flpPlanchas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpPlanchas.Location = new System.Drawing.Point(0, 0);
            this.flpPlanchas.Name = "flpPlanchas";
            this.flpPlanchas.Size = new System.Drawing.Size(932, 573);
            this.flpPlanchas.TabIndex = 2;
            // 
            // pnlDetalle
            // 
            this.pnlDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDetalle.Location = new System.Drawing.Point(3, 3);
            this.pnlDetalle.Name = "pnlDetalle";
            this.pnlDetalle.Size = new System.Drawing.Size(200, 0);
            this.pnlDetalle.TabIndex = 0;
            // 
            // frmPlanchas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 573);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlCuerpo);
            this.Name = "frmPlanchas";
            this.Text = "frmPlanchas";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCuerpo.ResumeLayout(false);
            this.flpPlanchas.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnNuevaPlancha;
        private System.Windows.Forms.Panel pnlCuerpo;
        private System.Windows.Forms.Panel pnlLista;
        private System.Windows.Forms.FlowLayoutPanel flpPlanchas;
        private System.Windows.Forms.Panel pnlDetalle;
    }
}