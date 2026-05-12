using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SistemaVotaciones.Data;
using SistemaVotaciones.Services;

namespace SistemaVotaciones.froms
{
    public partial class frmEstadisticas : Form
    {
        private int _idPadron;

        // ── Controles izquierda ───────────────────────
        private Label lblVotosTotales;
        private Label lblVotosValidos;
        private Label lblVotosNulos;
        private Label lblVotosBlancos;
        private Label lblPendientes;
        private Label lblPorcentajeGeneral;
        private DataGridView dgvPlanchas;

        // ── Controles derecha ─────────────────────────
        private Panel pnlGrafica;
        private DataGridView dgvPosicion;
        private ComboBox cmbPadron;

        public frmEstadisticas()
        {
            InitializeComponent();
            _idPadron = AuthService.UsuarioActual?.IdPadron ?? 1;
            ConfigurarFormulario();
            CargarEstadisticas();
        }

        // ─────────────────────────────────────────────
        // CONFIGURACIÓN
        // ─────────────────────────────────────────────
        private void ConfigurarFormulario()
        {
            this.Text = "Estadísticas de Votación";
            this.Size = new Size(1000, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            ConstruirHeader();
            ConstruirFiltros();
            ConstruirCuerpo();
        }

        // ─────────────────────────────────────────────
        // HEADER
        // ─────────────────────────────────────────────
        private void ConstruirHeader()
        {
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(26, 35, 126)
            };

            var lblTitulo = new Label
            {
                Text = "📊  ESTADÍSTICAS DE VOTACIÓN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            };

            var btnExportar = new Button
            {
                Text = "📋  Exportar PDF",
                Size = new Size(140, 34),
                Location = new Point(830, 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(230, 81, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExportar.FlatAppearance.BorderSize = 0;
            btnExportar.Click += BtnExportar_Click;

            var btnActualizar = new Button
            {
                Text = "🔄  Actualizar",
                Size = new Size(120, 34),
                Location = new Point(700, 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(57, 73, 171),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.Click += (s, e) => CargarEstadisticas();

            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(btnActualizar);
            pnlHeader.Controls.Add(btnExportar);
            this.Controls.Add(pnlHeader);
        }

        // ─────────────────────────────────────────────
        // FILTROS
        // ─────────────────────────────────────────────
        private void ConstruirFiltros()
        {
            var pnlFiltros = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.FromArgb(245, 245, 248),
                Padding = new Padding(16, 8, 16, 8)
            };

            var sep = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Color.FromArgb(220, 220, 230)
            };

            var lblPadron = new Label
            {
                Text = "Padrón:",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(16, 14)
            };

            cmbPadron = new ComboBox
            {
                Size = new Size(200, 28),
                Location = new Point(72, 10),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            CargarPadrones();

            var btnCargar = new Button
            {
                Text = "🔍  Cargar",
                Size = new Size(100, 28),
                Location = new Point(284, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(26, 35, 126),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnCargar.FlatAppearance.BorderSize = 0;
            btnCargar.Click += (s, e) =>
            {
                if (cmbPadron.SelectedValue != null)
                {
                    _idPadron = Convert.ToInt32(cmbPadron.SelectedValue);
                    CargarEstadisticas();
                }
            };

            pnlFiltros.Controls.Add(lblPadron);
            pnlFiltros.Controls.Add(cmbPadron);
            pnlFiltros.Controls.Add(btnCargar);
            pnlFiltros.Controls.Add(sep);
            this.Controls.Add(pnlFiltros);
        }

        // ─────────────────────────────────────────────
        // CUERPO: IZQUIERDA + DERECHA
        // ─────────────────────────────────────────────
        private void ConstruirCuerpo()
        {
            var pnlCuerpo = new Panel
            {
                Dock = DockStyle.Fill
            };

            ConstruirPanelIzquierdo(pnlCuerpo);
            ConstruirPanelDerecho(pnlCuerpo);

            this.Controls.Add(pnlCuerpo);
        }

        // ─────────────────────────────────────────────
        // PANEL IZQUIERDO — resumen + tabla planchas
        // ─────────────────────────────────────────────
        private void ConstruirPanelIzquierdo(Panel padre)
        {
            var pnlIzq = new Panel
            {
                Dock = DockStyle.Left,
                Width = 310,
                BackColor = Color.FromArgb(248, 248, 252),
                Padding = new Padding(14)
            };

            var sep = new Panel
            {
                Dock = DockStyle.Right,
                Width = 1,
                BackColor = Color.FromArgb(220, 220, 230)
            };

            var lblResumen = new Label
            {
                Text = "RESUMEN GENERAL",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Tarjetas de resumen
            var pnlTarjetas = new Panel
            {
                Dock = DockStyle.Top,
                Height = 210,
                BackColor = Color.Transparent
            };

            lblVotosTotales = CrearTarjetaEstad(pnlTarjetas,
                "Total Votos Emitidos", "0",
                Color.FromArgb(21, 101, 192), 0);

            lblVotosValidos = CrearTarjetaEstad(pnlTarjetas,
                "Votos Válidos", "0",
                Color.FromArgb(46, 125, 50), 44);

            lblVotosNulos = CrearTarjetaEstad(pnlTarjetas,
                "Votos Nulos", "0",
                Color.FromArgb(230, 81, 0), 88);

            lblVotosBlancos = CrearTarjetaEstad(pnlTarjetas,
                "Votos Blancos", "0",
                Color.FromArgb(106, 27, 154), 132);

            lblPendientes = CrearTarjetaEstad(pnlTarjetas,
                "Pendientes de Votar", "0",
                Color.FromArgb(198, 40, 40), 176);

            // Porcentaje global grande
            var pnlPct = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(26, 35, 126),
                Margin = new Padding(0, 6, 0, 6)
            };

            lblPorcentajeGeneral = new Label
            {
                Text = "0%",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(160, 44),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblPctLbl = new Label
            {
                Text = "de participación\ndel padrón",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(144, 202, 249),
                AutoSize = false,
                Size = new Size(120, 40),
                Location = new Point(160, 16)
            };

            pnlPct.Controls.Add(lblPorcentajeGeneral);
            pnlPct.Controls.Add(lblPctLbl);

            // Tabla de planchas
            var lblTabTitulo = new Label
            {
                Text = "RESUMEN POR PLANCHA",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 26,
                TextAlign = ContentAlignment.MiddleLeft
            };

            dgvPlanchas = new DataGridView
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

            dgvPlanchas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 35, 126);
            dgvPlanchas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPlanchas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvPlanchas.EnableHeadersVisualStyles = false;
            dgvPlanchas.ColumnHeadersHeight = 32;
            dgvPlanchas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);

            dgvPlanchas.Columns.Add("Plancha", "Plancha");
            dgvPlanchas.Columns.Add("Votos", "Votos");
            dgvPlanchas.Columns.Add("Porcentaje", "%");
            dgvPlanchas.Columns.Add("Posicion", "Pos.");

            pnlIzq.Controls.Add(dgvPlanchas);
            pnlIzq.Controls.Add(lblTabTitulo);
            pnlIzq.Controls.Add(pnlPct);
            pnlIzq.Controls.Add(pnlTarjetas);
            pnlIzq.Controls.Add(lblResumen);
            pnlIzq.Controls.Add(sep);

            padre.Controls.Add(pnlIzq);
        }

        // ── Helper tarjeta de estadística izquierda ───
        private Label CrearTarjetaEstad(Panel padre, string titulo,
            string valor, Color color, int y)
        {
            var card = new Panel
            {
                Size = new Size(276, 38),
                Location = new Point(0, y),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var stripe = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = color
            };

            var lblTit = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(80, 80, 80),
                AutoSize = false,
                Size = new Size(190, 38),
                Location = new Point(10, 0),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblVal = new Label
            {
                Text = valor,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = color,
                AutoSize = false,
                Size = new Size(68, 38),
                Location = new Point(202, 0),
                TextAlign = ContentAlignment.MiddleRight
            };

            card.Controls.Add(stripe);
            card.Controls.Add(lblTit);
            card.Controls.Add(lblVal);
            padre.Controls.Add(card);

            return lblVal;
        }

        // ─────────────────────────────────────────────
        // PANEL DERECHO — gráfica + posición electoral
        // ─────────────────────────────────────────────
        private void ConstruirPanelDerecho(Panel padre)
        {
            var pnlDer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16)
            };

            // Título gráfica
            var lblGrafTit = new Label
            {
                Text = "DISTRIBUCIÓN DE VOTOS",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 26,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Panel gráfica de barras
            pnlGrafica = new Panel
            {
                Dock = DockStyle.Top,
                Height = 200,
                BackColor = Color.FromArgb(250, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Separador
            var sep = new Panel
            {
                Dock = DockStyle.Top,
                Height = 10,
                BackColor = Color.Transparent
            };

            // Título posición electoral
            var lblPosTit = new Label
            {
                Text = "POSICIÓN ELECTORAL",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 26,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Tabla posición
            dgvPosicion = new DataGridView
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
                GridColor = Color.FromArgb(224, 224, 224),
                RowTemplate = { Height = 36 }
            };

            dgvPosicion.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 35, 126);
            dgvPosicion.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPosicion.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvPosicion.EnableHeadersVisualStyles = false;
            dgvPosicion.ColumnHeadersHeight = 34;
            dgvPosicion.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            dgvPosicion.CellFormatting += DgvPosicion_CellFormatting;

            dgvPosicion.Columns.Add("Posicion", "#");
            dgvPosicion.Columns.Add("Plancha", "Plancha");
            dgvPosicion.Columns.Add("Candidato", "Candidato (Presidente)");
            dgvPosicion.Columns.Add("Votos", "Votos");
            dgvPosicion.Columns.Add("Porcentaje", "Porcentaje");
            dgvPosicion.Columns.Add("Estado", "Estado");

            dgvPosicion.Columns["Posicion"].FillWeight = 5;
            dgvPosicion.Columns["Plancha"].FillWeight = 20;
            dgvPosicion.Columns["Candidato"].FillWeight = 30;
            dgvPosicion.Columns["Votos"].FillWeight = 10;
            dgvPosicion.Columns["Porcentaje"].FillWeight = 15;
            dgvPosicion.Columns["Estado"].FillWeight = 20;

            pnlDer.Controls.Add(dgvPosicion);
            pnlDer.Controls.Add(lblPosTit);
            pnlDer.Controls.Add(sep);
            pnlDer.Controls.Add(pnlGrafica);
            pnlDer.Controls.Add(lblGrafTit);

            padre.Controls.Add(pnlDer);
        }

        // ─────────────────────────────────────────────
        // CARGAR DATOS
        // ─────────────────────────────────────────────
        private void CargarEstadisticas()
        {
            try
            {
                var ds = DatabaseHelper.EjecutarSPDataSet(
                    "sp_ObtenerEstadisticas",
                    new SqlParameter[]
                    {
                        new SqlParameter("@IdPadron", _idPadron)
                    });

                if (ds == null || ds.Tables.Count < 2) return;

                var dtPlanchas = ds.Tables[0];
                var dtTotales = ds.Tables[1];

                ActualizarResumen(dtTotales, dtPlanchas);
                ActualizarTablaPlanchas(dtPlanchas);
                ActualizarPosicionElectoral(dtPlanchas);
                DibujarGrafica(dtPlanchas, dtTotales);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar estadísticas:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Actualizar resumen izquierdo ──────────────
        private void ActualizarResumen(DataTable dtTotales, DataTable dtPlanchas)
        {
            if (dtTotales.Rows.Count == 0) return;
            var row = dtTotales.Rows[0];

            int totalVotaron = Convert.ToInt32(row["TotalVotaron"]);
            int totalPadron = Convert.ToInt32(row["TotalPadron"]);

            // Nulos y blancos
            string sqlNulos = @"SELECT
                SUM(CASE WHEN v.Tipo=1 THEN 1 ELSE 0 END) AS Nulos,
                SUM(CASE WHEN v.Tipo=2 THEN 1 ELSE 0 END) AS Blancos
                FROM Votos v
                JOIN Usuarios u ON u.IdUsuario = v.IdUsuario
                WHERE u.IdPadron = @IdPadron";

            var dtNulos = DatabaseHelper.EjecutarConsulta(sqlNulos,
                new SqlParameter[]
                {
                    new SqlParameter("@IdPadron", _idPadron)
                });

            int nulos = 0;
            int blancos = 0;

            if (dtNulos.Rows.Count > 0)
            {
                nulos = Convert.ToInt32(dtNulos.Rows[0]["Nulos"] == DBNull.Value ? 0 : dtNulos.Rows[0]["Nulos"]);
                blancos = Convert.ToInt32(dtNulos.Rows[0]["Blancos"] == DBNull.Value ? 0 : dtNulos.Rows[0]["Blancos"]);
            }

            int validos = totalVotaron - nulos - blancos;
            int pendientes = totalPadron - totalVotaron;

            lblVotosTotales.Text = totalVotaron.ToString();
            lblVotosValidos.Text = validos.ToString();
            lblVotosNulos.Text = nulos.ToString();
            lblVotosBlancos.Text = blancos.ToString();
            lblPendientes.Text = pendientes.ToString();
            lblPorcentajeGeneral.Text =
                $"{row["PorcentajeParticipacion"]}%";
        }

        // ── Actualizar tabla planchas izquierda ───────
        private void ActualizarTablaPlanchas(DataTable dtPlanchas)
        {
            dgvPlanchas.Rows.Clear();
            int pos = 1;

            foreach (DataRow row in dtPlanchas.Rows)
            {
                dgvPlanchas.Rows.Add(
                    row["NombrePlancha"],
                    row["TotalVotos"],
                    $"{row["Porcentaje"]}%",
                    $"#{pos}"
                );
                pos++;
            }
        }

        // ── Actualizar tabla posición electoral ───────
        private void ActualizarPosicionElectoral(DataTable dtPlanchas)
        {
            dgvPosicion.Rows.Clear();
            int pos = 1;

            foreach (DataRow row in dtPlanchas.Rows)
            {
                string idPlancha = row["IdPlancha"].ToString();

                // Obtener presidente de la plancha
                string sqlPres = @"SELECT Nombre, Apellido FROM Candidatos
                                   WHERE IdPlancha = @Id AND Cargo = 'Presidente'";
                var dtPres = DatabaseHelper.EjecutarConsulta(sqlPres,
                    new SqlParameter[]
                    {
                        new SqlParameter("@Id", idPlancha)
                    });

                string presidente = dtPres.Rows.Count > 0
                    ? $"{dtPres.Rows[0]["Nombre"]} {dtPres.Rows[0]["Apellido"]}"
                    : "—";

                string estado = pos == 1 ? "🥇 Ganando"
                              : pos == 2 ? "🥈 Segundo"
                              : pos == 3 ? "🥉 Tercero"
                              : $"#{pos}";

                dgvPosicion.Rows.Add(
                    pos,
                    row["NombrePlancha"],
                    presidente,
                    row["TotalVotos"],
                    $"{row["Porcentaje"]}%",
                    estado
                );
                pos++;
            }
        }

        // ── Dibujar gráfica de barras ─────────────────
        private void DibujarGrafica(DataTable dtPlanchas, DataTable dtTotales)
        {
            pnlGrafica.Controls.Clear();

            if (dtPlanchas.Rows.Count == 0) return;

            int totalVotos = 0;
            double maxPct = 0;

            if (dtTotales.Rows.Count > 0)
                totalVotos = Convert.ToInt32(dtTotales.Rows[0]["TotalVotaron"]);

            // Calcular max para escalar barras
            foreach (DataRow row in dtPlanchas.Rows)
            {
                double pct = Convert.ToDouble(row["Porcentaje"]);
                if (pct > maxPct) maxPct = pct;
            }
            if (maxPct == 0) maxPct = 1;

            int numPlanchas = dtPlanchas.Rows.Count + 2; // +2 para nulos y blancos
            int anchoBar = Math.Max(40, (pnlGrafica.Width - 60) / numPlanchas);
            int alturaMax = 150;
            int baseY = 170;
            int x = 30;

            foreach (DataRow row in dtPlanchas.Rows)
            {
                double pct = Convert.ToDouble(row["Porcentaje"]);
                int altura = (int)(alturaMax * pct / maxPct);
                string nombre = row["NombrePlancha"].ToString();
                string hex = row["Color"]?.ToString();

                Color barColor = Color.FromArgb(21, 101, 192);
                try
                {
                    if (!string.IsNullOrEmpty(hex))
                        barColor = ColorTranslator.FromHtml(hex);
                }
                catch { }

                // Barra
                var barra = new Panel
                {
                    Size = new Size(anchoBar - 8, altura),
                    Location = new Point(x, baseY - altura),
                    BackColor = barColor
                };

                // Porcentaje encima
                var lblPct = new Label
                {
                    Text = $"{pct}%",
                    Font = new Font("Segoe UI", 7, FontStyle.Bold),
                    ForeColor = Color.FromArgb(50, 50, 50),
                    AutoSize = false,
                    Size = new Size(anchoBar, 16),
                    Location = new Point(x - 4, baseY - altura - 18),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                // Nombre debajo
                var lblNom = new Label
                {
                    Text = nombre.Length > 8
                                ? nombre.Substring(0, 8) + "…"
                                : nombre,
                    Font = new Font("Segoe UI", 7),
                    ForeColor = Color.FromArgb(80, 80, 80),
                    AutoSize = false,
                    Size = new Size(anchoBar, 16),
                    Location = new Point(x - 4, baseY + 4),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                pnlGrafica.Controls.Add(barra);
                pnlGrafica.Controls.Add(lblPct);
                pnlGrafica.Controls.Add(lblNom);

                x += anchoBar;
            }

            // Línea base
            var lineaBase = new Panel
            {
                Size = new Size(pnlGrafica.Width - 20, 1),
                Location = new Point(10, baseY),
                BackColor = Color.FromArgb(180, 180, 200)
            };
            pnlGrafica.Controls.Add(lineaBase);
        }

        // ── Colorear filas según posición ─────────────
        private void DgvPosicion_CellFormatting(object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string estado = dgvPosicion.Rows[e.RowIndex]
                .Cells["Estado"].Value?.ToString();

            if (estado?.Contains("Ganando") == true)
            {
                dgvPosicion.Rows[e.RowIndex]
                    .DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233);
                dgvPosicion.Rows[e.RowIndex]
                    .DefaultCellStyle.ForeColor = Color.FromArgb(46, 125, 50);
            }
        }

        // ── Cargar padrón en combobox ─────────────────
        private void CargarPadrones()
        {
            string sql = "SELECT IdPadron, Nombre FROM Padrones WHERE Activo = 1";
            var dt = DatabaseHelper.EjecutarConsulta(sql);

            cmbPadron.DataSource = dt;
            cmbPadron.DisplayMember = "Nombre";
            cmbPadron.ValueMember = "IdPadron";

            if (dt.Rows.Count > 0)
                cmbPadron.SelectedValue = _idPadron;
        }

        // ── Exportar a PDF ────────────────────────────
        private void BtnExportar_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Para exportar a PDF instala el paquete:\n\n" +
                "Install-Package iTextSharp\n\n" +
                "El módulo de reportes completo viene en frmReportes.",
                "Exportar PDF",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
