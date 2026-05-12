using SistemaVotaciones.Data;
using SistemaVotaciones.froms;
using SistemaVotaciones.Models;
using SistemaVotaciones.Services;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaVotaciones
{
    public partial class frmMenu : Form
    {
        private Panel pnlSidebar;
        private Panel pnlContenido;
        private Label lblNombreUsuario;
        private Label lblRolUsuario;
        private Label lblAvatar;
        private System.Windows.Forms.Timer timerReloj;

        // Labels del dashboard
        private Label lblTotalPadron;
        private Label lblTotalVotaron;
        private Label lblTotalPendientes;
        private Label lblPorcentaje;
        private Label lblTiempoRestante;
        private Panel pnlBarras;

        public frmMenu()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        // ── Configuración principal ───────────────────
        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Votaciones - Menú Principal";
            this.Size = new Size(980, 640);
            this.MinimumSize = new Size(900, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            ConstruirSidebar();
            ConstruirAreaContenido();
            ConstruirDashboard();
            IniciarReloj();
            ActualizarEstadisticas();
        }

        // ──────────────────────────────────────────────
        // SIDEBAR
        // ──────────────────────────────────────────────
        private void ConstruirSidebar()
        {
            pnlSidebar = new Panel
            {
                Width = 210,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(26, 35, 126)
            };
            this.Controls.Add(pnlSidebar);

            ConstruirPerfil();
            ConstruirBotonesSidebar();
            ConstruirBotonLogout();
        }

        private void ConstruirPerfil()
        {
            var pnlPerfil = new Panel
            {
                Height = 116,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(40, 53, 147),
                Padding = new Padding(0, 12, 0, 10)
            };

            // Círculo avatar
            lblAvatar = new Label
            {
                Size = new Size(50, 50),
                Location = new Point(80, 12),
                BackColor = Color.FromArgb(57, 73, 171),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = ObtenerIniciales()
            };
            HacerCirculo(lblAvatar);

            lblNombreUsuario = new Label
            {
                Text = AuthService.UsuarioActual?.NombreCompleto() ?? "Usuario",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(210, 22),
                Location = new Point(0, 68),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblRolUsuario = new Label
            {
                Text = ObtenerTextoRol(),
                ForeColor = Color.FromArgb(144, 202, 249),
                Font = new Font("Segoe UI", 8),
                AutoSize = false,
                Size = new Size(210, 20),
                Location = new Point(0, 90),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlPerfil.Controls.Add(lblAvatar);
            pnlPerfil.Controls.Add(lblNombreUsuario);
            pnlPerfil.Controls.Add(lblRolUsuario);
            pnlSidebar.Controls.Add(pnlPerfil);

            // Línea separadora
            var sep = new Panel
            {
                Height = 1,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(57, 73, 171)
            };
            pnlSidebar.Controls.Add(sep);
        }

        private void ConstruirBotonesSidebar()
        {
            // Orden INVERSO porque Dock:Top apila de abajo hacia arriba
            AgregarBoton("📋  Reportes", "reportes");
            AgregarBoton("📺  Panel", "panel");
            AgregarBoton("👥  Usuarios", "usuarios");
            AgregarBoton("🏛  Planchas", "planchas");
            AgregarBoton("📊  Estadísticas", "estadisticas");
            AgregarBoton("🗳  Votación", "votacion");
        }

        private void AgregarBoton(string texto, string tag)
        {
            var btn = new Button
            {
                Text = texto,
                Dock = DockStyle.Top,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(179, 197, 245),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(18, 0, 0, 0),
                Tag = tag
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 63, 159);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(57, 73, 171);
            btn.Click += BtnMenu_Click;
            pnlSidebar.Controls.Add(btn);
        }

        private void ConstruirBotonLogout()
        {
            var btnLogout = new Button
            {
                Text = "🚪  Cerrar Sesión",
                Dock = DockStyle.Bottom,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(183, 28, 28),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(18, 0, 0, 0)
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(198, 40, 40);
            btnLogout.Click += BtnLogout_Click;
            pnlSidebar.Controls.Add(btnLogout);
        }

        // ──────────────────────────────────────────────
        // ÁREA DE CONTENIDO
        // ──────────────────────────────────────────────
        private void ConstruirAreaContenido()
        {
            pnlContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 245, 248),
                Padding = new Padding(24, 20, 24, 20)
            };
            this.Controls.Add(pnlContenido);
        }

        // ──────────────────────────────────────────────
        // DASHBOARD PRINCIPAL
        // ──────────────────────────────────────────────
        private void ConstruirDashboard()
        {
            pnlContenido.Controls.Clear();

            // ── Saludo y fecha ────────────────────────
            var lblBienvenido = new Label
            {
                Text = $"Bienvenido, {AuthService.UsuarioActual?.Nombre ?? "Usuario"}",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 35, 126),
                AutoSize = true,
                Location = new Point(0, 0)
            };

            var lblFecha = new Label
            {
                Text = DateTime.Now.ToString("dddd dd 'de' MMMM, yyyy"),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(2, 36)
            };

            // ── Tarjetas de estadísticas ───────────────
            var pnlTarjetas = new Panel
            {
                Location = new Point(0, 66),
                Size = new Size(700, 80),
                BackColor = Color.Transparent
            };

            lblTotalPadron = CrearTarjeta(pnlTarjetas, "Padrón", "0", Color.FromArgb(21, 101, 192), 0);
            lblTotalVotaron = CrearTarjeta(pnlTarjetas, "Votaron", "0", Color.FromArgb(46, 125, 50), 168);
            lblTotalPendientes = CrearTarjeta(pnlTarjetas, "Pendientes", "0", Color.FromArgb(230, 81, 0), 336);
            lblPorcentaje = CrearTarjeta(pnlTarjetas, "Participación", "0%", Color.FromArgb(106, 27, 154), 504);

            // ── Sección resultados ─────────────────────
            var lblResultTitulo = new Label
            {
                Text = "RESULTADOS EN VIVO",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(0, 160)
            };

            var pnlResultados = new Panel
            {
                Location = new Point(0, 182),
                Size = new Size(700, 160),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlBarras = pnlResultados;

            // ── Tiempo restante ────────────────────────
            var pnlTiempo = new Panel
            {
                Location = new Point(0, 356),
                Size = new Size(700, 38),
                BackColor = Color.FromArgb(232, 245, 233),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTiempoRestante = new Label
            {
                Text = "⏱  Calculando tiempo restante...",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };
            pnlTiempo.Controls.Add(lblTiempoRestante);

            // ── Accesos rápidos ────────────────────────
            var lblAccesos = new Label
            {
                Text = "ACCESOS RÁPIDOS",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(0, 410)
            };

            var pnlAccesos = new Panel
            {
                Location = new Point(0, 432),
                Size = new Size(700, 52),
                BackColor = Color.Transparent
            };
            CrearAccesoRapido(pnlAccesos, "🗳 Votar", "votacion", Color.FromArgb(21, 101, 192), 0);
            CrearAccesoRapido(pnlAccesos, "👥 Usuarios", "usuarios", Color.FromArgb(106, 27, 154), 142);
            CrearAccesoRapido(pnlAccesos, "🏛 Planchas", "planchas", Color.FromArgb(46, 125, 50), 284);
            CrearAccesoRapido(pnlAccesos, "📋 Reportes", "reportes", Color.FromArgb(230, 81, 0), 426);

            pnlContenido.Controls.Add(lblBienvenido);
            pnlContenido.Controls.Add(lblFecha);
            pnlContenido.Controls.Add(pnlTarjetas);
            pnlContenido.Controls.Add(lblResultTitulo);
            pnlContenido.Controls.Add(pnlResultados);
            pnlContenido.Controls.Add(pnlTiempo);
            pnlContenido.Controls.Add(lblAccesos);
            pnlContenido.Controls.Add(pnlAccesos);
        }

        // ── Crear tarjeta de estadística ──────────────
        private Label CrearTarjeta(Panel padre, string titulo,
            string valor, Color color, int x)
        {
            var card = new Panel
            {
                Size = new Size(156, 76),
                Location = new Point(x, 0),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var stripe = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = color
            };

            var lblValor = new Label
            {
                Text = valor,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = color,
                AutoSize = false,
                Size = new Size(156, 40),
                Location = new Point(0, 14),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblTit = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                AutoSize = false,
                Size = new Size(156, 20),
                Location = new Point(0, 54),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(stripe);
            card.Controls.Add(lblValor);
            card.Controls.Add(lblTit);
            padre.Controls.Add(card);

            return lblValor;
        }

        // ── Crear botón de acceso rápido ──────────────
        private void CrearAccesoRapido(Panel padre, string texto,
            string tag, Color color, int x)
        {
            var btn = new Button
            {
                Text = texto,
                Size = new Size(130, 46),
                Location = new Point(x, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Tag = tag
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += BtnMenu_Click;
            padre.Controls.Add(btn);
        }

        // ──────────────────────────────────────────────
        // ACTUALIZAR ESTADÍSTICAS DESDE BD
        // ──────────────────────────────────────────────
        private void ActualizarEstadisticas()
        {
            try
            {
                int idPadron = AuthService.UsuarioActual?.IdPadron ?? 1;

                var ds = DatabaseHelper.EjecutarSPDataSet(
                    "sp_ObtenerEstadisticas",
                    new SqlParameter[]
                    {
                        new SqlParameter("@IdPadron", idPadron)
                    });

                if (ds == null || ds.Tables.Count < 2) return;

                // Tabla 0 → planchas
                // Tabla 1 → totales
                var totales = ds.Tables[1];

                if (totales.Rows.Count > 0)
                {
                    var row = totales.Rows[0];

                    lblTotalPadron.Text = row["TotalPadron"].ToString();
                    lblTotalVotaron.Text = row["TotalVotaron"].ToString();
                    lblTotalPendientes.Text = row["TotalPendientes"].ToString();
                    lblPorcentaje.Text = $"{row["PorcentajeParticipacion"]}%";
                }

                // Dibujar barras de resultados
                DibujarBarras(ds.Tables[0]);

                // Tiempo restante
                ActualizarTiempoRestante(idPadron);
            }
            catch { /* Sin datos aún */ }
        }

        // ── Dibujar barras de resultados ──────────────
        private void DibujarBarras(DataTable dtPlanchas)
        {
            pnlBarras.Controls.Clear();
            if (dtPlanchas == null || dtPlanchas.Rows.Count == 0)
            {
                var lblSin = new Label
                {
                    Text = "Sin resultados aún",
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.Gray,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                pnlBarras.Controls.Add(lblSin);
                return;
            }

            int y = 12;
            foreach (DataRow row in dtPlanchas.Rows)
            {
                string nombre = row["NombrePlancha"].ToString();
                int votos = Convert.ToInt32(row["TotalVotos"]);
                double porcentaje = Convert.ToDouble(row["Porcentaje"]);
                string hexColor = row["Color"]?.ToString();

                Color barColor = Color.FromArgb(21, 101, 192);
                try
                {
                    if (!string.IsNullOrEmpty(hexColor))
                        barColor = ColorTranslator.FromHtml(hexColor);
                }
                catch { }

                // Etiqueta nombre
                var lblNombre = new Label
                {
                    Text = nombre,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.FromArgb(50, 50, 50),
                    Size = new Size(160, 18),
                    Location = new Point(12, y),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                // Etiqueta votos
                var lblVotos = new Label
                {
                    Text = $"{votos} votos — {porcentaje}%",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = barColor,
                    Size = new Size(180, 18),
                    Location = new Point(500, y),
                    TextAlign = ContentAlignment.MiddleRight
                };

                // Fondo barra
                var pnlFondo = new Panel
                {
                    Size = new Size(480, 12),
                    Location = new Point(12, y + 20),
                    BackColor = Color.FromArgb(224, 224, 224)
                };

                // Barra rellena
                int anchoRelleno = (int)(480 * porcentaje / 100.0);
                if (anchoRelleno > 0)
                {
                    var pnlRelleno = new Panel
                    {
                        Size = new Size(anchoRelleno, 12),
                        Location = new Point(0, 0),
                        BackColor = barColor
                    };
                    pnlFondo.Controls.Add(pnlRelleno);
                }

                pnlBarras.Controls.Add(lblNombre);
                pnlBarras.Controls.Add(lblVotos);
                pnlBarras.Controls.Add(pnlFondo);

                y += 42;
            }
        }

        // ── Tiempo restante de votación ───────────────
        private void ActualizarTiempoRestante(int idPadron)
        {
            string sql = @"SELECT FechaFin FROM Padrones
                           WHERE IdPadron = @IdPadron AND Activo = 1";
            var p = new SqlParameter[]
            {
                new SqlParameter("@IdPadron", idPadron)
            };

            object resultado = DatabaseHelper.EjecutarEscalar(sql, p);

            if (resultado == null || resultado == DBNull.Value)
            {
                lblTiempoRestante.Text = "⏱  Sin período de votación activo";
                return;
            }

            DateTime fechaFin = Convert.ToDateTime(resultado);
            TimeSpan restante = fechaFin - DateTime.Now;

            if (restante.TotalSeconds <= 0)
            {
                lblTiempoRestante.Text = "🔴  La votación ha cerrado";
                lblTiempoRestante.ForeColor = Color.FromArgb(198, 40, 40);
            }
            else
            {
                lblTiempoRestante.Text = restante.TotalHours >= 1
                    ? $"⏱  Tiempo restante: {(int)restante.TotalHours}h {restante.Minutes}min"
                    : $"⏱  Tiempo restante: {restante.Minutes}min {restante.Seconds}s";
            }
        }

        // ──────────────────────────────────────────────
        // RELOJ Y TIMER
        // ──────────────────────────────────────────────
        private void IniciarReloj()
        {
            timerReloj = new System.Windows.Forms.Timer();
            timerReloj.Interval = 30000; // cada 30 segundos
            timerReloj.Tick += (s, e) => ActualizarEstadisticas();
            timerReloj.Start();
        }

        // ──────────────────────────────────────────────
        // EVENTOS DE NAVEGACIÓN
        // ──────────────────────────────────────────────
        private void BtnMenu_Click(object sender, EventArgs e)
        {
            string modulo = ((Control)sender).Tag?.ToString();

            // Resaltar botón activo
            foreach (Control c in pnlSidebar.Controls)
            {
                if (c is Button b && b.Tag != null)
                {
                    b.BackColor = Color.Transparent;
                    b.ForeColor = Color.FromArgb(179, 197, 245);
                }
            }
            if (sender is Button btnActivo)
            {
                btnActivo.BackColor = Color.FromArgb(57, 73, 171);
                btnActivo.ForeColor = Color.White;
            }

            switch (modulo)
            {
                case "votacion":
                    // Verificar si ya votó antes de abrir
                    if (AuthService.UsuarioActual?.YaVoto == true)
                    {
                        MessageBox.Show("Ya emitiste tu voto.",
                            "Voto registrado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return;
                    }
                    var frmV = new frmVotacion();
                    frmV.FormClosed += (s2, e2) => ActualizarEstadisticas();
                    frmV.Show();
                    break;

                case "estadisticas":
                    // var frmE = new frmEstadisticas();
                    // frmE.Show();
                    MessageBox.Show("Módulo Estadísticas — próximamente");
                    break;

                case "planchas":
                    var frmP = new frmPlanchas();
                    frmP.FormClosed += (s2, e2) => ActualizarEstadisticas();
                    frmP.Show();
                    break;

                case "usuarios":
                    var frmU = new frmUsuarios();
                    frmU.Show();
                    break;

                case "panel":
                    // var frmPan = new frmPanel();
                    // frmPan.Show();
                    MessageBox.Show("Módulo Panel — próximamente");
                    break;

                case "reportes":
                    // var frmR = new frmReportes();
                    // frmR.Show();
                    MessageBox.Show("Módulo Reportes — próximamente");
                    break;
            }
        }

        // ── Cerrar sesión ─────────────────────────────
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "¿Seguro que deseas cerrar sesión?",
                "Cerrar Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                timerReloj?.Stop();
                new AuthService().Logout();
                this.Close();
            }
        }

        // ── Al cerrar el formulario ───────────────────
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerReloj?.Stop();
            base.OnFormClosed(e);
        }

        // ──────────────────────────────────────────────
        // HELPERS
        // ──────────────────────────────────────────────
        private string ObtenerIniciales()
        {
            var u = AuthService.UsuarioActual;
            if (u == null) return "?";
            string ini = "";
            if (!string.IsNullOrEmpty(u.Nombre)) ini += u.Nombre[0];
            if (!string.IsNullOrEmpty(u.Apellido)) ini += u.Apellido[0];
            return ini.ToUpper();
        }

        private string ObtenerTextoRol()
        {
            return AuthService.UsuarioActual?.Rol switch
            {
                RolUsuario.Administrador => "Administrador",
                RolUsuario.RepresentantePlancha => "Representante",
                _ => "Votante"
            };
        }

        private void HacerCirculo(Control ctrl)
        {
            ctrl.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, ctrl.Width, ctrl.Height,
                    ctrl.Width, ctrl.Height));
        }

        [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse);
    


private void lblNombreUsuario_Click(object sender, EventArgs e)
        {

        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTiempoRestante_Click(object sender, EventArgs e)
        {

        }
    }
}
