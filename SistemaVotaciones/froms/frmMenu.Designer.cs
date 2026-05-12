namespace SistemaVotaciones
{
    partial class frmMenu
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
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlPerfil = new System.Windows.Forms.Panel();
            this.lblAvatar = new System.Windows.Forms.Label();
            this.lblNombreUsuario = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnVotacion = new System.Windows.Forms.Button();
            this.btnEstadisticas = new System.Windows.Forms.Button();
            this.btnPlanchas = new System.Windows.Forms.Button();
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnPanel = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.lblBienvenido = new System.Windows.Forms.Label();
            this.lblFechaHora = new System.Windows.Forms.Label();
            this.pnlTarjetas = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblTotalPadron = new System.Windows.Forms.Label();
            this.lblTotalVotaron = new System.Windows.Forms.Label();
            this.lblTotalPendientes = new System.Windows.Forms.Label();
            this.lblPorcentaje = new System.Windows.Forms.Label();
            this.pnlResultados = new System.Windows.Forms.Panel();
            this.progressPlancha1 = new System.Windows.Forms.ProgressBar();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.progressBar2 = new System.Windows.Forms.ProgressBar();
            this.lblTiempoRestante = new System.Windows.Forms.Label();
            this.timerActualizacion = new System.Windows.Forms.Timer(this.components);
            this.pnlSidebar.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlTarjetas.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnlResultados.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.pnlSidebar.Controls.Add(this.label2);
            this.pnlSidebar.Controls.Add(this.pnlPerfil);
            this.pnlSidebar.Controls.Add(this.lblNombreUsuario);
            this.pnlSidebar.Controls.Add(this.lblAvatar);
            this.pnlSidebar.Controls.Add(this.btnCerrarSesion);
            this.pnlSidebar.Controls.Add(this.btnReportes);
            this.pnlSidebar.Controls.Add(this.btnUsuarios);
            this.pnlSidebar.Controls.Add(this.btnPanel);
            this.pnlSidebar.Controls.Add(this.btnVotacion);
            this.pnlSidebar.Controls.Add(this.btnPlanchas);
            this.pnlSidebar.Controls.Add(this.btnEstadisticas);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(210, 535);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
            // 
            // pnlPerfil
            // 
            this.pnlPerfil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(53)))), ((int)(((byte)(147)))));
            this.pnlPerfil.Location = new System.Drawing.Point(0, 0);
            this.pnlPerfil.Name = "pnlPerfil";
            this.pnlPerfil.Size = new System.Drawing.Size(210, 115);
            this.pnlPerfil.TabIndex = 1;
            // 
            // lblAvatar
            // 
            this.lblAvatar.AutoSize = true;
            this.lblAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(73)))), ((int)(((byte)(171)))));
            this.lblAvatar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvatar.ForeColor = System.Drawing.Color.White;
            this.lblAvatar.Location = new System.Drawing.Point(60, 18);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(0, 29);
            this.lblAvatar.TabIndex = 0;
            // 
            // lblNombreUsuario
            // 
            this.lblNombreUsuario.AutoSize = true;
            this.lblNombreUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreUsuario.ForeColor = System.Drawing.Color.White;
            this.lblNombreUsuario.Location = new System.Drawing.Point(79, 62);
            this.lblNombreUsuario.Name = "lblNombreUsuario";
            this.lblNombreUsuario.Size = new System.Drawing.Size(0, 18);
            this.lblNombreUsuario.TabIndex = 1;
            this.lblNombreUsuario.Click += new System.EventHandler(this.lblNombreUsuario_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(202)))), ((int)(((byte)(249)))));
            this.label2.Location = new System.Drawing.Point(79, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 2;
            // 
            // btnVotacion
            // 
            this.btnVotacion.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnVotacion.Location = new System.Drawing.Point(0, 129);
            this.btnVotacion.Name = "btnVotacion";
            this.btnVotacion.Size = new System.Drawing.Size(210, 46);
            this.btnVotacion.TabIndex = 2;
            this.btnVotacion.Text = "🗳 Votación";
            this.btnVotacion.UseVisualStyleBackColor = true;
            // 
            // btnEstadisticas
            // 
            this.btnEstadisticas.Location = new System.Drawing.Point(0, 181);
            this.btnEstadisticas.Name = "btnEstadisticas";
            this.btnEstadisticas.Size = new System.Drawing.Size(210, 46);
            this.btnEstadisticas.TabIndex = 2;
            this.btnEstadisticas.Text = "📊 Estadisticas";
            this.btnEstadisticas.UseVisualStyleBackColor = true;
            // 
            // btnPlanchas
            // 
            this.btnPlanchas.Location = new System.Drawing.Point(0, 233);
            this.btnPlanchas.Name = "btnPlanchas";
            this.btnPlanchas.Size = new System.Drawing.Size(210, 46);
            this.btnPlanchas.TabIndex = 3;
            this.btnPlanchas.Text = "🏛 Planchas";
            this.btnPlanchas.UseVisualStyleBackColor = true;
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.Location = new System.Drawing.Point(0, 285);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(210, 46);
            this.btnUsuarios.TabIndex = 4;
            this.btnUsuarios.Text = "👥 Usuarios";
            this.btnUsuarios.UseVisualStyleBackColor = true;
            // 
            // btnPanel
            // 
            this.btnPanel.Location = new System.Drawing.Point(-3, 337);
            this.btnPanel.Name = "btnPanel";
            this.btnPanel.Size = new System.Drawing.Size(213, 46);
            this.btnPanel.TabIndex = 3;
            this.btnPanel.Text = "📺 Panel";
            this.btnPanel.UseVisualStyleBackColor = true;
            // 
            // btnReportes
            // 
            this.btnReportes.Location = new System.Drawing.Point(-3, 389);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(213, 46);
            this.btnReportes.TabIndex = 4;
            this.btnReportes.Text = "📋 Reportes";
            this.btnReportes.UseVisualStyleBackColor = true;
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            this.btnCerrarSesion.Location = new System.Drawing.Point(-3, 481);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(213, 42);
            this.btnCerrarSesion.TabIndex = 5;
            this.btnCerrarSesion.Text = "Cerrar Sesion";
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            // 
            // pnlContenido
            // 
            this.pnlContenido.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlContenido.Controls.Add(this.lblTiempoRestante);
            this.pnlContenido.Controls.Add(this.pnlResultados);
            this.pnlContenido.Controls.Add(this.panel3);
            this.pnlContenido.Controls.Add(this.panel2);
            this.pnlContenido.Controls.Add(this.panel1);
            this.pnlContenido.Controls.Add(this.pnlTarjetas);
            this.pnlContenido.Controls.Add(this.lblFechaHora);
            this.pnlContenido.Controls.Add(this.lblBienvenido);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlContenido.Location = new System.Drawing.Point(210, 0);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(20);
            this.pnlContenido.Size = new System.Drawing.Size(590, 535);
            this.pnlContenido.TabIndex = 2;
            // 
            // lblBienvenido
            // 
            this.lblBienvenido.AutoSize = true;
            this.lblBienvenido.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.lblBienvenido.Location = new System.Drawing.Point(23, 32);
            this.lblBienvenido.Name = "lblBienvenido";
            this.lblBienvenido.Size = new System.Drawing.Size(0, 36);
            this.lblBienvenido.TabIndex = 0;
            // 
            // lblFechaHora
            // 
            this.lblFechaHora.AutoSize = true;
            this.lblFechaHora.BackColor = System.Drawing.Color.White;
            this.lblFechaHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaHora.ForeColor = System.Drawing.Color.Gray;
            this.lblFechaHora.Location = new System.Drawing.Point(26, 85);
            this.lblFechaHora.Name = "lblFechaHora";
            this.lblFechaHora.Size = new System.Drawing.Size(0, 18);
            this.lblFechaHora.TabIndex = 1;
            // 
            // pnlTarjetas
            // 
            this.pnlTarjetas.Controls.Add(this.lblTotalPadron);
            this.pnlTarjetas.Location = new System.Drawing.Point(23, 129);
            this.pnlTarjetas.Name = "pnlTarjetas";
            this.pnlTarjetas.Size = new System.Drawing.Size(114, 70);
            this.pnlTarjetas.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblTotalVotaron);
            this.panel1.Location = new System.Drawing.Point(169, 129);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(112, 70);
            this.panel1.TabIndex = 3;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblTotalPendientes);
            this.panel2.Location = new System.Drawing.Point(321, 129);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(114, 70);
            this.panel2.TabIndex = 3;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lblPorcentaje);
            this.panel3.Location = new System.Drawing.Point(464, 129);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(114, 70);
            this.panel3.TabIndex = 3;
            // 
            // lblTotalPadron
            // 
            this.lblTotalPadron.AutoSize = true;
            this.lblTotalPadron.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPadron.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblTotalPadron.Location = new System.Drawing.Point(3, 19);
            this.lblTotalPadron.Name = "lblTotalPadron";
            this.lblTotalPadron.Size = new System.Drawing.Size(32, 36);
            this.lblTotalPadron.TabIndex = 0;
            this.lblTotalPadron.Text = "0";
            // 
            // lblTotalVotaron
            // 
            this.lblTotalVotaron.AutoSize = true;
            this.lblTotalVotaron.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalVotaron.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblTotalVotaron.Location = new System.Drawing.Point(3, 19);
            this.lblTotalVotaron.Name = "lblTotalVotaron";
            this.lblTotalVotaron.Size = new System.Drawing.Size(32, 36);
            this.lblTotalVotaron.TabIndex = 1;
            this.lblTotalVotaron.Text = "0";
            // 
            // lblTotalPendientes
            // 
            this.lblTotalPendientes.AutoSize = true;
            this.lblTotalPendientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPendientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.lblTotalPendientes.Location = new System.Drawing.Point(3, 19);
            this.lblTotalPendientes.Name = "lblTotalPendientes";
            this.lblTotalPendientes.Size = new System.Drawing.Size(32, 36);
            this.lblTotalPendientes.TabIndex = 2;
            this.lblTotalPendientes.Text = "0";
            // 
            // lblPorcentaje
            // 
            this.lblPorcentaje.AutoSize = true;
            this.lblPorcentaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPorcentaje.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(27)))), ((int)(((byte)(154)))));
            this.lblPorcentaje.Location = new System.Drawing.Point(8, 19);
            this.lblPorcentaje.Name = "lblPorcentaje";
            this.lblPorcentaje.Size = new System.Drawing.Size(59, 36);
            this.lblPorcentaje.TabIndex = 3;
            this.lblPorcentaje.Text = "0%";
            // 
            // pnlResultados
            // 
            this.pnlResultados.BackColor = System.Drawing.Color.White;
            this.pnlResultados.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pnlResultados.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResultados.Controls.Add(this.progressBar2);
            this.pnlResultados.Controls.Add(this.progressBar1);
            this.pnlResultados.Controls.Add(this.progressPlancha1);
            this.pnlResultados.Location = new System.Drawing.Point(23, 233);
            this.pnlResultados.Name = "pnlResultados";
            this.pnlResultados.Size = new System.Drawing.Size(555, 161);
            this.pnlResultados.TabIndex = 4;
            // 
            // progressPlancha1
            // 
            this.progressPlancha1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.progressPlancha1.Location = new System.Drawing.Point(16, 31);
            this.progressPlancha1.Name = "progressPlancha1";
            this.progressPlancha1.Size = new System.Drawing.Size(527, 23);
            this.progressPlancha1.TabIndex = 0;
            // 
            // progressBar1
            // 
            this.progressBar1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.progressBar1.Location = new System.Drawing.Point(16, 74);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(527, 23);
            this.progressBar1.TabIndex = 1;
            // 
            // progressBar2
            // 
            this.progressBar2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.progressBar2.Location = new System.Drawing.Point(16, 112);
            this.progressBar2.Name = "progressBar2";
            this.progressBar2.Size = new System.Drawing.Size(527, 23);
            this.progressBar2.TabIndex = 2;
            // 
            // lblTiempoRestante
            // 
            this.lblTiempoRestante.AutoSize = true;
            this.lblTiempoRestante.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTiempoRestante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblTiempoRestante.Location = new System.Drawing.Point(28, 439);
            this.lblTiempoRestante.Name = "lblTiempoRestante";
            this.lblTiempoRestante.Size = new System.Drawing.Size(53, 20);
            this.lblTiempoRestante.TabIndex = 5;
            this.lblTiempoRestante.Text = "label1";
            this.lblTiempoRestante.Click += new System.EventHandler(this.lblTiempoRestante_Click);
            // 
            // timerActualizacion
            // 
            this.timerActualizacion.Enabled = true;
            this.timerActualizacion.Interval = 30000;
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 535);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "frmMenu";
            this.Text = "frmMenu";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();
            this.pnlTarjetas.ResumeLayout(false);
            this.pnlTarjetas.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pnlResultados.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblAvatar;
        private System.Windows.Forms.Panel pnlPerfil;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblNombreUsuario;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnPanel;
        private System.Windows.Forms.Button btnVotacion;
        private System.Windows.Forms.Button btnPlanchas;
        private System.Windows.Forms.Button btnEstadisticas;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Label lblBienvenido;
        private System.Windows.Forms.Panel pnlTarjetas;
        private System.Windows.Forms.Label lblFechaHora;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblPorcentaje;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTotalPendientes;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTotalVotaron;
        private System.Windows.Forms.Label lblTotalPadron;
        private System.Windows.Forms.Label lblTiempoRestante;
        private System.Windows.Forms.Panel pnlResultados;
        private System.Windows.Forms.ProgressBar progressBar2;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ProgressBar progressPlancha1;
        private System.Windows.Forms.Timer timerActualizacion;
    }
}