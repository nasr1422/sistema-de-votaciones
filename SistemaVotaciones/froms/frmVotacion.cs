using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SistemaVotaciones.Data;
using SistemaVotaciones.Models;
using SistemaVotaciones.Services;

namespace SistemaVotaciones.froms
{
    public partial class frmVotacion : Form
    {
        private readonly PlanchaRepository _planchaRepo;
        private readonly VotoRepository _votoRepo;
        private Plancha _planchaSeleccionada = null;
        private List<Plancha> _planchas = new List<Plancha>();

        // ── Controles ─────────────────────────────────
        private Panel pnlHeader;
        private Panel pnlAdvertencia;
        private FlowLayoutPanel flpPlanchas;
        private Panel pnlAcciones;
        private Label lblPlanchaElegida;
        private Button btnConfirmar;
        private Button btnNulo;
        private Button btnBlanco;
        private Panel pnlConfirmacion;

        public frmVotacion()
        {
            InitializeComponent();
            _planchaRepo = new PlanchaRepository();
            _votoRepo = new VotoRepository();
            ConfigurarFormulario();
            VerificarEstadoVotante();
        }

        // ── Configuración del formulario ──────────────
        private void ConfigurarFormulario()
        {
            this.Text = "Emitir Voto";
            this.Size = new Size(860, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            ConstruirHeader();
            ConstruirAdvertencia();
            ConstruirAreaPlanchas();
            ConstruirPanelAcciones();
            ConstruirPanelConfirmacion();
        }

        // ── Header con datos del votante ──────────────
        private void ConstruirHeader()
        {
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(21, 101, 192)
            };

            var u = AuthService.UsuarioActual;

            var lblVotante = new Label
            {
                Text = $"👤  {u?.NombreCompleto() ?? "Votante"}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 10)
            };

            var lblInfo = new Label
            {
                Text = $"Matrícula: {u?.Matricula}   |   " +
                            $"Curso: {u?.Curso} {u?.Seccion}   |   " +
                            $"Padrón: {u?.IdPadron}",
                ForeColor = Color.FromArgb(179, 212, 252),
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(18, 36)
            };

            var lblHora = new Label
            {
                Text = DateTime.Now.ToString("hh:mm tt"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(760, 20)
            };

            pnlHeader.Controls.Add(lblVotante);
            pnlHeader.Controls.Add(lblInfo);
            pnlHeader.Controls.Add(lblHora);
            this.Controls.Add(pnlHeader);
        }

        // ── Advertencia informativa ───────────────────
        private void ConstruirAdvertencia()
        {
            pnlAdvertencia = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                BackColor = Color.FromArgb(255, 248, 225)
            };

            var sep = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Color.FromArgb(255, 224, 130)
            };

            var lblAviso = new Label
            {
                Text = "⚠  Selecciona una plancha y confirma tu voto. " +
                            "Esta acción es IRREVERSIBLE. Tu voto es secreto.",
                ForeColor = Color.FromArgb(230, 81, 0),
                Font = new Font("Segoe UI", 9),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0)
            };

            pnlAdvertencia.Controls.Add(lblAviso);
            pnlAdvertencia.Controls.Add(sep);
            this.Controls.Add(pnlAdvertencia);
        }

        // ── Área de tarjetas de planchas ──────────────
        private void ConstruirAreaPlanchas()
        {
            var pnlArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 250, 250),
                Padding = new Padding(20, 16, 20, 0)
            };

            var lblTitulo = new Label
            {
                Text = "ELIGE TU PLANCHA",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter
            };

            flpPlanchas = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(10)
            };

            pnlArea.Controls.Add(flpPlanchas);
            pnlArea.Controls.Add(lblTitulo);
            this.Controls.Add(pnlArea);
        }

        // ── Panel inferior de acciones ────────────────
        private void ConstruirPanelAcciones()
        {
            pnlAcciones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 72,
                BackColor = Color.White,
                Padding = new Padding(20, 10, 20, 10)
            };

            var sep = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(224, 224, 224)
            };

            lblPlanchaElegida = new Label
            {
                Text = "Ninguna plancha seleccionada",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, 22)
            };

            btnConfirmar = new Button
            {
                Text = "✔  CONFIRMAR VOTO",
                Size = new Size(190, 42),
                Location = new Point(440, 14),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.Click += BtnConfirmar_Click;

            btnNulo = new Button
            {
                Text = "Voto Nulo",
                Size = new Size(110, 42),
                Location = new Point(644, 14),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(245, 245, 245),
                ForeColor = Color.FromArgb(80, 80, 80),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnNulo.FlatAppearance.BorderSize = 1;
            btnNulo.Click += BtnNulo_Click;

            btnBlanco = new Button
            {
                Text = "Voto Blanco",
                Size = new Size(110, 42),
                Location = new Point(762, 14),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(245, 245, 245),
                ForeColor = Color.FromArgb(80, 80, 80),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnBlanco.FlatAppearance.BorderSize = 1;
            btnBlanco.Click += BtnBlanco_Click;

            pnlAcciones.Controls.Add(sep);
            pnlAcciones.Controls.Add(lblPlanchaElegida);
            pnlAcciones.Controls.Add(btnConfirmar);
            pnlAcciones.Controls.Add(btnNulo);
            pnlAcciones.Controls.Add(btnBlanco);
            this.Controls.Add(pnlAcciones);
        }

        // ── Panel de confirmación final (overlay) ─────
        private void ConstruirPanelConfirmacion()
        {
            pnlConfirmacion = new Panel
            {
                Size = new Size(420, 240),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            var lblTitulo = new Label
            {
                Text = "⚠  CONFIRMAR VOTO",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192),
                Dock = DockStyle.Top,
                Height = 44,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var sep = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(224, 224, 224)
            };

            var lblPregunta = new Label
            {
                Name = "lblPreguntaConfirm",
                Text = "¿Estás SEGURO de emitir tu voto?\nEsta acción no se puede deshacer.",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(50, 50, 50),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 70
            };

            var lblPlancha = new Label
            {
                Name = "lblPlanchaConfirm",
                Text = "",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 35, 126),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 36
            };

            var pnlBtns = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                Padding = new Padding(20, 10, 20, 10)
            };

            var btnSi = new Button
            {
                Text = "✔  SÍ, VOTAR",
                Size = new Size(160, 40),
                Location = new Point(20, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSi.FlatAppearance.BorderSize = 0;
            btnSi.Click += BtnSiVotar_Click;

            var btnNo = new Button
            {
                Text = "✖  Cancelar",
                Size = new Size(140, 40),
                Location = new Point(196, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(224, 224, 224),
                ForeColor = Color.FromArgb(50, 50, 50),
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand
            };
            btnNo.FlatAppearance.BorderSize = 0;
            btnNo.Click += (s, e) => pnlConfirmacion.Visible = false;

            pnlBtns.Controls.AddRange(new Control[] { btnSi, btnNo });

            pnlConfirmacion.Controls.Add(pnlBtns);
            pnlConfirmacion.Controls.Add(lblPlancha);
            pnlConfirmacion.Controls.Add(lblPregunta);
            pnlConfirmacion.Controls.Add(sep);
            pnlConfirmacion.Controls.Add(lblTitulo);

            this.Controls.Add(pnlConfirmacion);
        }

        // ── Verificar si el usuario puede votar ───────
        private void VerificarEstadoVotante()
        {
            var usuario = AuthService.UsuarioActual;

            if (usuario == null)
            {
                MessageBox.Show("Sesión no válida.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Regla: un usuario no puede votar dos veces
            if (usuario.YaVoto || _votoRepo.UsuarioYaVoto(usuario.IdUsuario))
            {
                MostrarPantallaYaVoto();
                return;
            }

            // Cargar las planchas del padrón
            CargarPlanchas();
        }

        // ── Cargar planchas aprobadas ─────────────────
        private void CargarPlanchas()
        {
            flpPlanchas.Controls.Clear();
            int idPadron = AuthService.UsuarioActual?.IdPadron ?? 1;
            _planchas = _planchaRepo.ObtenerAprobadas(idPadron ?? 1);

            if (_planchas.Count == 0)
            {
                var lblSinPlanchas = new Label
                {
                    Text = "No hay planchas aprobadas para votar.",
                    Font = new Font("Segoe UI", 12),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Margin = new Padding(20)
                };
                flpPlanchas.Controls.Add(lblSinPlanchas);
                return;
            }

            foreach (var p in _planchas)
                flpPlanchas.Controls.Add(CrearTarjetaVoto(p));
        }

        // ── Crear tarjeta de voto para cada plancha ───
        private Panel CrearTarjetaVoto(Plancha plancha)
        {
            Color colorPlancha = Color.FromArgb(21, 101, 192);
            try
            {
                if (!string.IsNullOrEmpty(plancha.Color))
                    colorPlancha = ColorTranslator.FromHtml(plancha.Color);
            }
            catch { }

            var card = new Panel
            {
                Size = new Size(220, 260),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Margin = new Padding(10),
                Tag = plancha
            };

            // Franja de color superior
            var franja = new Panel
            {
                Dock = DockStyle.Top,
                Height = 8,
                BackColor = colorPlancha
            };

            // Logo / inicial
            var picLogo = new Panel
            {
                Size = new Size(70, 70),
                Location = new Point(75, 20),
                BackColor = colorPlancha
            };
            picLogo.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 70, 70, 70, 70));

            var lblIniciales = new Label
            {
                Text = plancha.Nombre.Length >= 2
                            ? plancha.Nombre.Substring(0, 2).ToUpper()
                            : plancha.Nombre.ToUpper(),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            picLogo.Controls.Add(lblIniciales);

            if (!string.IsNullOrEmpty(plancha.RutaLogo) &&
                System.IO.File.Exists(plancha.RutaLogo))
            {
                var pb = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    Image = Image.FromFile(plancha.RutaLogo),
                    SizeMode = PictureBoxSizeMode.Zoom
                };
                picLogo.Controls.Clear();
                picLogo.Controls.Add(pb);
            }

            // Nombre plancha
            var lblNombre = new Label
            {
                Text = plancha.Nombre,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = colorPlancha,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(200, 24),
                Location = new Point(10, 100)
            };

            // Lema
            var lblLema = new Label
            {
                Text = $"\"{plancha.Lema}\"",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(200, 18),
                Location = new Point(10, 126)
            };

            // Separador
            var sepLin = new Panel
            {
                Size = new Size(180, 1),
                Location = new Point(20, 150),
                BackColor = Color.FromArgb(224, 224, 224)
            };

            // Candidatos principales
            var lblPresLabel = new Label
            {
                Text = "PRESIDENTE",
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(200, 16),
                Location = new Point(10, 158)
            };

            var lblPresidente = new Label
            {
                Text = "Cargando...",
                Name = $"lblPres_{plancha.IdPlancha}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(200, 22),
                Location = new Point(10, 174)
            };

            var lblViceLabel = new Label
            {
                Text = "VICEPRESIDENTE",
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(200, 16),
                Location = new Point(10, 198)
            };

            var lblVice = new Label
            {
                Text = "Cargando...",
                Name = $"lblVice_{plancha.IdPlancha}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(80, 80, 80),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(200, 20),
                Location = new Point(10, 214)
            };

            // Indicador de selección
            var lblSeleccionado = new Label
            {
                Name = $"lblSel_{plancha.IdPlancha}",
                Text = "✔ SELECCIONADO",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = colorPlancha,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(220, 22),
                Location = new Point(0, 238),
                Visible = false
            };

            card.Controls.Add(franja);
            card.Controls.Add(picLogo);
            card.Controls.Add(lblNombre);
            card.Controls.Add(lblLema);
            card.Controls.Add(sepLin);
            card.Controls.Add(lblPresLabel);
            card.Controls.Add(lblPresidente);
            card.Controls.Add(lblViceLabel);
            card.Controls.Add(lblVice);
            card.Controls.Add(lblSeleccionado);

            // Cargar candidatos de esta plancha
            CargarCandidatosTarjeta(plancha.IdPlancha, lblPresidente, lblVice);

            // Evento clic para seleccionar
            Action seleccionar = () => SeleccionarPlancha(plancha, card);
            card.Click += (s, e) => seleccionar();
            lblNombre.Click += (s, e) => seleccionar();
            lblLema.Click += (s, e) => seleccionar();
            lblPresidente.Click += (s, e) => seleccionar();
            lblVice.Click += (s, e) => seleccionar();
            picLogo.Click += (s, e) => seleccionar();
            lblIniciales.Click += (s, e) => seleccionar();

            return card;
        }

        // ── Cargar candidatos en la tarjeta ───────────
        private void CargarCandidatosTarjeta(int idPlancha,
            Label lblPresidente, Label lblVice)
        {
            string sql = @"SELECT Cargo, Nombre, Apellido FROM Candidatos
                           WHERE IdPlancha = @Id AND Cargo IN
                           ('Presidente','Vicepresidente')";
            var p = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@Id", idPlancha)
            };

            var dt = DatabaseHelper.EjecutarConsulta(sql, p);

            lblPresidente.Text = "—";
            lblVice.Text = "—";

            foreach (System.Data.DataRow row in dt.Rows)
            {
                string cargo = row["Cargo"].ToString();
                string nombre = $"{row["Nombre"]} {row["Apellido"]}";

                if (cargo == "Presidente") lblPresidente.Text = nombre;
                else if (cargo == "Vicepresidente") lblVice.Text = nombre;
            }
        }

        // ── Seleccionar una plancha ───────────────────
        private void SeleccionarPlancha(Plancha plancha, Panel cardSeleccionada)
        {
            _planchaSeleccionada = plancha;

            // Quitar selección de todas las tarjetas
            foreach (Control ctrl in flpPlanchas.Controls)
            {
                if (ctrl is Panel card)
                {
                    card.BackColor = Color.White;
                    var sel = card.Controls[$"lblSel_{(card.Tag as Plancha)?.IdPlancha}"];
                    if (sel != null) sel.Visible = false;
                }
            }

            // Marcar la seleccionada
            cardSeleccionada.BackColor = Color.FromArgb(232, 240, 254);
            var lblSel = cardSeleccionada.Controls[
                $"lblSel_{plancha.IdPlancha}"];
            if (lblSel != null) lblSel.Visible = true;

            // Actualizar label inferior
            lblPlanchaElegida.Text = $"Plancha elegida: {plancha.Nombre}";
            lblPlanchaElegida.ForeColor = Color.FromArgb(21, 101, 192);
            btnConfirmar.Enabled = true;
        }

        // ── Confirmar voto a plancha ──────────────────
        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            if (_planchaSeleccionada == null) return;
            MostrarConfirmacion(
                $"Plancha: {_planchaSeleccionada.Nombre}",
                TipoVoto.Plancha);
        }

        // ── Voto nulo ─────────────────────────────────
        private void BtnNulo_Click(object sender, EventArgs e)
        {
            _planchaSeleccionada = null;
            MostrarConfirmacion("VOTO NULO", TipoVoto.Nulo);
        }

        // ── Voto blanco ───────────────────────────────
        private void BtnBlanco_Click(object sender, EventArgs e)
        {
            _planchaSeleccionada = null;
            MostrarConfirmacion("VOTO EN BLANCO", TipoVoto.Blanco);
        }

        // ── Mostrar panel de confirmación ─────────────
        private void MostrarConfirmacion(string textoVoto, TipoVoto tipo)
        {
            // Actualizar texto del panel
            var lblPlancha = pnlConfirmacion.Controls["lblPlanchaConfirm"] as Label;
            if (lblPlancha != null)
            {
                lblPlancha.Text = textoVoto;
                lblPlancha.Tag = tipo;
            }

            // Centrar panel
            pnlConfirmacion.Location = new Point(
                (this.ClientSize.Width - pnlConfirmacion.Width) / 2,
                (this.ClientSize.Height - pnlConfirmacion.Height) / 2);

            pnlConfirmacion.Visible = true;
            pnlConfirmacion.BringToFront();
        }

        // ── Emitir el voto definitivamente ────────────
        private void BtnSiVotar_Click(object sender, EventArgs e)
        {
            var usuario = AuthService.UsuarioActual;
            if (usuario == null) return;

            var lblPlancha = pnlConfirmacion.Controls["lblPlanchaConfirm"] as Label;
            TipoVoto tipo = (TipoVoto)(lblPlancha?.Tag ?? TipoVoto.Nulo);

            Voto voto;

            if (tipo == TipoVoto.Plancha && _planchaSeleccionada != null)
                voto = new Voto(usuario.IdUsuario,
                                _planchaSeleccionada.IdPlancha,
                                $"Padrón {usuario.IdPadron}");
            else
                voto = new Voto(usuario.IdUsuario, tipo,
                                $"Padrón {usuario.IdPadron}");

            // Guardar en la base de datos
            bool ok = _votoRepo.EmitirVoto(voto);

            if (ok)
            {
                // Actualizar sesión local
                usuario.YaVoto = true;

                pnlConfirmacion.Visible = false;
                MostrarPantallaVotoExitoso();
            }
        }

        // ── Pantalla de éxito post-voto ───────────────
        private void MostrarPantallaVotoExitoso()
        {
            // Deshabilitar toda interacción
            flpPlanchas.Enabled = false;
            btnConfirmar.Enabled = false;
            btnNulo.Enabled = false;
            btnBlanco.Enabled = false;

            var pnlExito = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            var lblCheck = new Label
            {
                Text = "✔",
                Font = new Font("Segoe UI", 72),
                ForeColor = Color.FromArgb(46, 125, 50),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 120
            };

            var lblMensaje = new Label
            {
                Text = "¡Tu voto fue emitido con éxito!",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 35, 126),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };

            var lblSub = new Label
            {
                Text = "Tu voto es secreto y ha quedado registrado de forma segura.\n" +
                            "Gracias por participar en las elecciones.",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            var pnlBtn = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60
            };

            var btnCerrar = new Button
            {
                Text = "Cerrar",
                Size = new Size(160, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Location = new Point(
                (840 - 160) / 2, 10);
            btnCerrar.Click += (s, e) => this.Close();

            pnlBtn.Controls.Add(btnCerrar);

            pnlExito.Controls.Add(pnlBtn);
            pnlExito.Controls.Add(lblSub);
            pnlExito.Controls.Add(lblMensaje);
            pnlExito.Controls.Add(lblCheck);

            this.Controls.Add(pnlExito);
            pnlExito.BringToFront();
        }

        // ── Pantalla cuando el usuario ya votó ────────
        private void MostrarPantallaYaVoto()
        {
            flpPlanchas.Enabled = false;
            btnConfirmar.Enabled = false;
            btnNulo.Enabled = false;
            btnBlanco.Enabled = false;

            var pnlYaVoto = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            var lblIcono = new Label
            {
                Text = "🔒",
                Font = new Font("Segoe UI", 60),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 110
            };

            var lblMensaje = new Label
            {
                Text = "Ya emitiste tu voto",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 35, 126),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 46
            };

            var lblSub = new Label
            {
                Text = "No es posible votar más de una vez.\n" +
                            "Tu participación ya fue registrada.",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 56
            };

            var btnCerrar = new Button
            {
                Text = "Cerrar",
                Size = new Size(160, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(198, 40, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Dock = DockStyle.Top
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (s, e) => this.Close();

            pnlYaVoto.Controls.Add(btnCerrar);
            pnlYaVoto.Controls.Add(lblSub);
            pnlYaVoto.Controls.Add(lblMensaje);
            pnlYaVoto.Controls.Add(lblIcono);

            this.Controls.Add(pnlYaVoto);
            pnlYaVoto.BringToFront();
        }

        // ── Necesario para bordes redondeados ─────────
        [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse);
    }
}
