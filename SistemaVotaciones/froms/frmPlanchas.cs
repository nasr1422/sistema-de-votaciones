using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SistemaVotaciones.Data;
using SistemaVotaciones.Models;
using SistemaVotaciones.Services;

namespace SistemaVotaciones.froms
{
    public partial class frmPlanchas : Form
    {
        private readonly PlanchaRepository _planchaRepo;
        private readonly UsuarioRepository _usuarioRepo;
        private Plancha _planchaSeleccionada;

        // ── Controles principales ─────────────────────
        private FlowLayoutPanel flpPlanchas;
        private Panel pnlDetalle;
        private Panel pnlHeader;
        private Panel pnlInfoPlancha;
        private DataGridView dgvCandidatos;
        private Label lblNombrePlancha;
        private Label lblLemaPlancha;
        private Label lblEstadoPlancha;
        private Label lblTotalVotos;
        private PictureBox picLogo;

        // ── Panel formulario nueva plancha ────────────
        private Panel pnlFormPlancha;
        private TextBox txtNombrePlancha;
        private TextBox txtLema;
        private TextBox txtColor;
        private Button btnGuardarPlancha;

        // ── Panel formulario candidato ────────────────
        private Panel pnlFormCandidato;
        private TextBox txtNombreCand;
        private TextBox txtApellidoCand;
        private ComboBox cmbCargo;
        private TextBox txtCursoCand;
        private TextBox txtSeccionCand;
        private TextBox txtMatriculaCand;
        private Button btnGuardarCandidato;

        public frmPlanchas()
        {
            InitializeComponent();
            _planchaRepo = new PlanchaRepository();
            _usuarioRepo = new UsuarioRepository();
            ConfigurarFormulario();
            CargarPlanchas();
        }

        // ── Configuración del formulario ──────────────
        private void ConfigurarFormulario()
        {
            this.Text = "Planchas Electorales";
            this.Size = new Size(1000, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            ConstruirHeader();
            ConstruirCuerpo();
            ConstruirFormNuevaPlancha();
            ConstruirFormCandidato();
        }

        // ── Header ────────────────────────────────────
        private void ConstruirHeader()
        {
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(26, 35, 126)
            };

            var lblTitulo = new Label
            {
                Text = "🏛  PLANCHAS ELECTORALES",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            };

            var btnNueva = new Button
            {
                Text = "➕  Nueva Plancha",
                Size = new Size(155, 34),
                Location = new Point(800, 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNueva.FlatAppearance.BorderSize = 0;
            btnNueva.Click += (s, e) => MostrarFormPlancha();

            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(btnNueva);
            this.Controls.Add(pnlHeader);
        }

        // ── Cuerpo principal: lista + detalle ─────────
        private void ConstruirCuerpo()
        {
            var pnlCuerpo = new Panel
            {
                Dock = DockStyle.Fill
            };

            // ── Panel izquierdo: lista de planchas ────
            var pnlLista = new Panel
            {
                Dock = DockStyle.Left,
                Width = 300,
                BackColor = Color.FromArgb(245, 245, 245),
                Padding = new Padding(10)
            };

            var lblListaTitulo = new Label
            {
                Text = "PLANCHAS REGISTRADAS",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft
            };

            flpPlanchas = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            var sep = new Panel
            {
                Dock = DockStyle.Right,
                Width = 1,
                BackColor = Color.FromArgb(224, 224, 224)
            };

            pnlLista.Controls.Add(flpPlanchas);
            pnlLista.Controls.Add(lblListaTitulo);
            pnlLista.Controls.Add(sep);

            // ── Panel derecho: detalle de plancha ─────
            pnlDetalle = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20),
                Visible = false
            };

            ConstruirPanelDetalle();

            pnlCuerpo.Controls.Add(pnlDetalle);
            pnlCuerpo.Controls.Add(pnlLista);
            this.Controls.Add(pnlCuerpo);
        }

        // ── Panel detalle de plancha seleccionada ─────
        private void ConstruirPanelDetalle()
        {
            // Fila superior: logo + info + acciones
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120
            };

            picLogo = new PictureBox
            {
                Size = new Size(90, 90),
                Location = new Point(0, 10),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            lblNombrePlancha = new Label
            {
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 35, 126),
                AutoSize = true,
                Location = new Point(106, 12)
            };

            lblLemaPlancha = new Label
            {
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(108, 44)
            };

            lblEstadoPlancha = new Label
            {
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(108, 68)
            };

            lblTotalVotos = new Label
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(21, 101, 192),
                AutoSize = true,
                Location = new Point(108, 90)
            };

            // Botones de acción
            var btnAprobar = new Button
            {
                Text = "✔ Aprobar",
                Size = new Size(100, 30),
                Location = new Point(560, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnAprobar.FlatAppearance.BorderSize = 0;
            btnAprobar.Click += (s, e) => CambiarEstadoPlancha(EstadoPlancha.Aprobada);

            var btnDescalificar = new Button
            {
                Text = "✖ Descalificar",
                Size = new Size(120, 30),
                Location = new Point(670, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(198, 40, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnDescalificar.FlatAppearance.BorderSize = 0;
            btnDescalificar.Click += (s, e) => CambiarEstadoPlancha(EstadoPlancha.Descalificada);

            var btnAgregarCand = new Button
            {
                Text = "➕ Candidato",
                Size = new Size(120, 30),
                Location = new Point(560, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnAgregarCand.FlatAppearance.BorderSize = 0;
            btnAgregarCand.Click += (s, e) => MostrarFormCandidato();

            var btnCargarLogo = new Button
            {
                Text = "🖼 Logo",
                Size = new Size(80, 30),
                Location = new Point(0, 105),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8),
                Cursor = Cursors.Hand
            };
            btnCargarLogo.FlatAppearance.BorderSize = 0;
            btnCargarLogo.Click += BtnCargarLogo_Click;

            pnlTop.Controls.Add(picLogo);
            pnlTop.Controls.Add(lblNombrePlancha);
            pnlTop.Controls.Add(lblLemaPlancha);
            pnlTop.Controls.Add(lblEstadoPlancha);
            pnlTop.Controls.Add(lblTotalVotos);
            pnlTop.Controls.Add(btnAprobar);
            pnlTop.Controls.Add(btnDescalificar);
            pnlTop.Controls.Add(btnAgregarCand);
            pnlTop.Controls.Add(btnCargarLogo);

            // Separador
            var sep = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(224, 224, 224)
            };

            // Título candidatos
            var lblCandTitulo = new Label
            {
                Text = "CANDIDATOS DE LA PLANCHA",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Grilla de candidatos
            dgvCandidatos = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Color.FromArgb(224, 224, 224)
            };

            dgvCandidatos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 35, 126);
            dgvCandidatos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCandidatos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvCandidatos.EnableHeadersVisualStyles = false;
            dgvCandidatos.ColumnHeadersHeight = 34;
            dgvCandidatos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);

            dgvCandidatos.Columns.Add("Cargo", "Cargo");
            dgvCandidatos.Columns.Add("Nombre", "Nombre");
            dgvCandidatos.Columns.Add("Apellido", "Apellido");
            dgvCandidatos.Columns.Add("Curso", "Curso");
            dgvCandidatos.Columns.Add("Seccion", "Sección");
            dgvCandidatos.Columns.Add("Matricula", "Matrícula");

            var colEliminar = new DataGridViewButtonColumn
            {
                Name = "Eliminar",
                HeaderText = "",
                Text = "🗑",
                UseColumnTextForButtonValue = true,
                Width = 40,
                FlatStyle = FlatStyle.Flat
            };
            dgvCandidatos.Columns.Add(colEliminar);
            dgvCandidatos.CellClick += DgvCandidatos_CellClick;

            pnlDetalle.Controls.Add(dgvCandidatos);
            pnlDetalle.Controls.Add(lblCandTitulo);
            pnlDetalle.Controls.Add(sep);
            pnlDetalle.Controls.Add(pnlTop);
        }

        // ── Formulario nueva plancha (modal panel) ────
        private void ConstruirFormNuevaPlancha()
        {
            pnlFormPlancha = new Panel
            {
                Size = new Size(340, 260),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            var lblTit = new Label
            {
                Text = "NUEVA PLANCHA",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 35, 126),
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };

            txtNombrePlancha = new TextBox
            {
                PlaceholderText = "Nombre de la plancha *",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(8, 4, 8, 4)
            };

            txtLema = new TextBox
            {
                PlaceholderText = "Lema de la plancha",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            txtColor = new TextBox
            {
                PlaceholderText = "Color hex (ej: #1565C0)",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            var pnlBtns = new Panel { Dock = DockStyle.Top, Height = 42 };

            btnGuardarPlancha = new Button
            {
                Text = "💾 Guardar",
                Size = new Size(120, 34),
                Location = new Point(8, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(26, 35, 126),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGuardarPlancha.FlatAppearance.BorderSize = 0;
            btnGuardarPlancha.Click += BtnGuardarPlancha_Click;

            var btnCancelar = new Button
            {
                Text = "Cancelar",
                Size = new Size(90, 34),
                Location = new Point(138, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(224, 224, 224),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => pnlFormPlancha.Visible = false;

            pnlBtns.Controls.AddRange(new Control[] { btnGuardarPlancha, btnCancelar });

            pnlFormPlancha.Controls.Add(pnlBtns);
            pnlFormPlancha.Controls.Add(txtColor);
            pnlFormPlancha.Controls.Add(txtLema);
            pnlFormPlancha.Controls.Add(txtNombrePlancha);
            pnlFormPlancha.Controls.Add(lblTit);

            this.Controls.Add(pnlFormPlancha);
        }

        // ── Formulario agregar candidato ──────────────
        private void ConstruirFormCandidato()
        {
            pnlFormCandidato = new Panel
            {
                Size = new Size(360, 320),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            var lblTit = new Label
            {
                Text = "AGREGAR CANDIDATO",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192),
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };

            cmbCargo = new ComboBox
            {
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCargo.Items.AddRange(new object[]{
                "Presidente",
                "Vicepresidente",
                "Secretario",
                "Tesorero",
                "Vocal 1",
                "Vocal 2"
            });

            txtNombreCand = CrearTextBox("Nombre *");
            txtApellidoCand = CrearTextBox("Apellido *");
            txtCursoCand = CrearTextBox("Curso *");
            txtSeccionCand = CrearTextBox("Sección *");
            txtMatriculaCand = CrearTextBox("Matrícula *");

            var pnlBtns = new Panel { Dock = DockStyle.Top, Height = 42 };

            btnGuardarCandidato = new Button
            {
                Text = "💾 Agregar",
                Size = new Size(120, 34),
                Location = new Point(8, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGuardarCandidato.FlatAppearance.BorderSize = 0;
            btnGuardarCandidato.Click += BtnGuardarCandidato_Click;

            var btnCancelar = new Button
            {
                Text = "Cancelar",
                Size = new Size(90, 34),
                Location = new Point(138, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(224, 224, 224),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => pnlFormCandidato.Visible = false;

            pnlBtns.Controls.AddRange(new Control[] { btnGuardarCandidato, btnCancelar });

            var lblCargo = new Label
            {
                Text = "Cargo *",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 18
            };

            pnlFormCandidato.Controls.Add(pnlBtns);
            pnlFormCandidato.Controls.Add(txtMatriculaCand);
            pnlFormCandidato.Controls.Add(txtSeccionCand);
            pnlFormCandidato.Controls.Add(txtCursoCand);
            pnlFormCandidato.Controls.Add(txtApellidoCand);
            pnlFormCandidato.Controls.Add(txtNombreCand);
            pnlFormCandidato.Controls.Add(cmbCargo);
            pnlFormCandidato.Controls.Add(lblCargo);
            pnlFormCandidato.Controls.Add(lblTit);

            this.Controls.Add(pnlFormCandidato);
        }

        // ── Cargar planchas como tarjetas ─────────────
        private void CargarPlanchas()
        {
            flpPlanchas.Controls.Clear();
            int idPadron = AuthService.UsuarioActual?.IdPadron ?? 1;
            List<Plancha> lista = _planchaRepo.ObtenerPorPadron(idPadron ?? 1);

            if (lista.Count == 0)
            {
                var lblVacio = new Label
                {
                    Text = "No hay planchas registradas.\nCrea la primera plancha.",
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = new Size(270, 80),
                    Padding = new Padding(10)
                };
                flpPlanchas.Controls.Add(lblVacio);
                return;
            }

            foreach (var p in lista)
                flpPlanchas.Controls.Add(CrearTarjetaPlancha(p));
        }

        // ── Crear tarjeta visual de plancha ───────────
        private Panel CrearTarjetaPlancha(Plancha plancha)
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
                Size = new Size(270, 80),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 6),
                Tag = plancha
            };

            var stripe = new Panel
            {
                Width = 6,
                Dock = DockStyle.Left,
                BackColor = colorPlancha
            };

            var lblNombre = new Label
            {
                Text = plancha.Nombre,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                AutoSize = false,
                Size = new Size(220, 26),
                Location = new Point(14, 8),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblLema = new Label
            {
                Text = $"\"{plancha.Lema}\"",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = false,
                Size = new Size(220, 18),
                Location = new Point(14, 34)
            };

            Color estadoColor = plancha.Estado switch
            {
                EstadoPlancha.Aprobada => Color.FromArgb(46, 125, 50),
                EstadoPlancha.Descalificada => Color.FromArgb(198, 40, 40),
                _ => Color.FromArgb(230, 81, 0)
            };

            var lblEstado = new Label
            {
                Text = plancha.Estado.ToString(),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = estadoColor,
                AutoSize = false,
                Size = new Size(220, 18),
                Location = new Point(14, 54)
            };

            card.Controls.Add(stripe);
            card.Controls.Add(lblNombre);
            card.Controls.Add(lblLema);
            card.Controls.Add(lblEstado);

            // Clic en la tarjeta → mostrar detalle
            card.Click += (s, e) => SeleccionarPlancha(plancha);
            lblNombre.Click += (s, e) => SeleccionarPlancha(plancha);
            lblLema.Click += (s, e) => SeleccionarPlancha(plancha);

            return card;
        }

        // ── Seleccionar plancha y mostrar detalle ─────
        private void SeleccionarPlancha(Plancha plancha)
        {
            _planchaSeleccionada = plancha;
            pnlDetalle.Visible = true;

            // Datos generales
            lblNombrePlancha.Text = plancha.Nombre;
            lblLemaPlancha.Text = $"\"{plancha.Lema}\"";
            lblTotalVotos.Text = $"Votos: {plancha.TotalVotos}";

            lblEstadoPlancha.Text = plancha.Estado.ToString();
            lblEstadoPlancha.ForeColor = plancha.Estado switch
            {
                EstadoPlancha.Aprobada => Color.FromArgb(46, 125, 50),
                EstadoPlancha.Descalificada => Color.FromArgb(198, 40, 40),
                _ => Color.FromArgb(230, 81, 0)
            };

            // Logo
            if (!string.IsNullOrEmpty(plancha.RutaLogo) &&
                System.IO.File.Exists(plancha.RutaLogo))
            {
                picLogo.Image = Image.FromFile(plancha.RutaLogo);
            }
            else
            {
                picLogo.BackColor = ColorTranslator.FromHtml(
                    string.IsNullOrEmpty(plancha.Color) ? "#1565C0" : plancha.Color);
                picLogo.Image = null;
            }

            // Cargar candidatos
            CargarCandidatos(plancha.IdPlancha);
        }

        // ── Cargar candidatos en grilla ───────────────
        private void CargarCandidatos(int idPlancha)
        {
            dgvCandidatos.Rows.Clear();

            string sql = @"SELECT * FROM Candidatos
                           WHERE IdPlancha = @IdPlancha
                           ORDER BY Cargo";
            var p = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@IdPlancha", idPlancha)
            };

            var dt = DatabaseHelper.EjecutarConsulta(sql, p);

            foreach (System.Data.DataRow row in dt.Rows)
            {
                dgvCandidatos.Rows.Add(
                    row["Cargo"],
                    row["Nombre"],
                    row["Apellido"],
                    row["Curso"],
                    row["Seccion"],
                    row["Matricula"]
                );
            }
        }

        // ── Guardar nueva plancha ─────────────────────
        private void BtnGuardarPlancha_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombrePlancha.Text))
            {
                MessageBox.Show("El nombre de la plancha es obligatorio.");
                return;
            }

            var plancha = new Plancha(
                txtNombrePlancha.Text.Trim(),
                txtLema.Text.Trim(),
                txtColor.Text.Trim(),
                null
            );
            plancha.IdPadron = AuthService.UsuarioActual?.IdPadron ?? 1;

            bool ok = _planchaRepo.Insertar(plancha);

            if (ok)
            {
                MessageBox.Show("Plancha registrada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlFormPlancha.Visible = false;
                LimpiarFormPlancha();
                CargarPlanchas();
            }
        }

        // ── Guardar candidato ─────────────────────────
        private void BtnGuardarCandidato_Click(object sender, EventArgs e)
        {
            if (_planchaSeleccionada == null)
            {
                MessageBox.Show("Selecciona una plancha primero.");
                return;
            }

            if (cmbCargo.SelectedIndex < 0 ||
                string.IsNullOrWhiteSpace(txtNombreCand.Text) ||
                string.IsNullOrWhiteSpace(txtApellidoCand.Text))
            {
                MessageBox.Show("Completa los campos obligatorios.");
                return;
            }

            string sql = @"INSERT INTO Candidatos
                           (IdPlancha, Nombre, Apellido, Cargo,
                            Curso, Seccion, Matricula)
                           VALUES
                           (@IdPlancha, @Nombre, @Apellido, @Cargo,
                            @Curso, @Seccion, @Matricula)";

            var parametros = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@IdPlancha", _planchaSeleccionada.IdPlancha),
                new System.Data.SqlClient.SqlParameter("@Nombre",    txtNombreCand.Text.Trim()),
                new System.Data.SqlClient.SqlParameter("@Apellido",  txtApellidoCand.Text.Trim()),
                new System.Data.SqlClient.SqlParameter("@Cargo",     cmbCargo.SelectedItem.ToString()),
                new System.Data.SqlClient.SqlParameter("@Curso",     txtCursoCand.Text.Trim()),
                new System.Data.SqlClient.SqlParameter("@Seccion",   txtSeccionCand.Text.Trim()),
                new System.Data.SqlClient.SqlParameter("@Matricula", txtMatriculaCand.Text.Trim())
            };

            bool ok = DatabaseHelper.EjecutarComando(sql, parametros) > 0;

            if (ok)
            {
                MessageBox.Show("Candidato agregado.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlFormCandidato.Visible = false;
                LimpiarFormCandidato();
                CargarCandidatos(_planchaSeleccionada.IdPlancha);
            }
        }

        // ── Eliminar candidato desde grilla ───────────
        private void DgvCandidatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex != dgvCandidatos.Columns["Eliminar"].Index) return;

            string matricula = dgvCandidatos.Rows[e.RowIndex]
                .Cells["Matricula"].Value?.ToString();

            var confirm = MessageBox.Show(
                $"¿Eliminar al candidato con matrícula {matricula}?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                string sql = "DELETE FROM Candidatos WHERE Matricula = @Matricula";
                var p = new System.Data.SqlClient.SqlParameter[]
                {
                    new System.Data.SqlClient.SqlParameter("@Matricula", matricula)
                };
                DatabaseHelper.EjecutarComando(sql, p);
                CargarCandidatos(_planchaSeleccionada.IdPlancha);
            }
        }

        // ── Cambiar estado de plancha ─────────────────
        private void CambiarEstadoPlancha(EstadoPlancha estado)
        {
            if (_planchaSeleccionada == null) return;

            bool ok = _planchaRepo.CambiarEstado(
                _planchaSeleccionada.IdPlancha, estado);

            if (ok)
            {
                MessageBox.Show($"Plancha {estado}.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _planchaSeleccionada.Estado = estado;
                CargarPlanchas();
                SeleccionarPlancha(_planchaSeleccionada);
            }
        }

        // ── Cargar logo desde archivo ─────────────────
        private void BtnCargarLogo_Click(object sender, EventArgs e)
        {
            if (_planchaSeleccionada == null) return;

            var ofd = new OpenFileDialog
            {
                Filter = "Imágenes (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Title = "Seleccionar logo de la plancha"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string sql = "UPDATE Planchas SET RutaLogo = @RutaLogo WHERE IdPlancha = @Id";
                var p = new System.Data.SqlClient.SqlParameter[]
                {
                    new System.Data.SqlClient.SqlParameter("@RutaLogo", ofd.FileName),
                    new System.Data.SqlClient.SqlParameter("@Id", _planchaSeleccionada.IdPlancha)
                };
                DatabaseHelper.EjecutarComando(sql, p);
                picLogo.Image = Image.FromFile(ofd.FileName);
                _planchaSeleccionada.RutaLogo = ofd.FileName;
            }
        }

        // ── Mostrar paneles flotantes centrados ───────
        private void MostrarFormPlancha()
        {
            CentrarPanel(pnlFormPlancha);
            pnlFormPlancha.Visible = true;
            pnlFormPlancha.BringToFront();
            txtNombrePlancha.Focus();
        }

        private void MostrarFormCandidato()
        {
            if (_planchaSeleccionada == null)
            {
                MessageBox.Show("Selecciona una plancha primero.");
                return;
            }
            CentrarPanel(pnlFormCandidato);
            pnlFormCandidato.Visible = true;
            pnlFormCandidato.BringToFront();
            cmbCargo.Focus();
        }

        private void CentrarPanel(Panel pnl)
        {
            pnl.Location = new Point(
                (this.ClientSize.Width - pnl.Width) / 2,
                (this.ClientSize.Height - pnl.Height) / 2);
        }

        // ── Limpiar formularios ───────────────────────
        private void LimpiarFormPlancha()
        {
            txtNombrePlancha.Text = "";
            txtLema.Text = "";
            txtColor.Text = "";
        }

        private void LimpiarFormCandidato()
        {
            cmbCargo.SelectedIndex = -1;
            txtNombreCand.Text = "";
            txtApellidoCand.Text = "";
            txtCursoCand.Text = "";
            txtSeccionCand.Text = "";
            txtMatriculaCand.Text = "";
        }

        // ── Helper: TextBox simple ────────────────────
        private TextBox CrearTextBox(string placeholder)
        {
            return new TextBox
            {
                PlaceholderText = placeholder,
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 4)
            };
        }
    }

}
