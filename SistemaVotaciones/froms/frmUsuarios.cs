using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SistemaVotaciones.Data;
using SistemaVotaciones.Models;
using SistemaVotaciones.Services;

namespace SistemaVotaciones.froms
{
    public partial class frmUsuarios : Form
    {
        private readonly UsuarioRepository _usuarioRepo;
        private readonly AuthService _authService;
        private int _idUsuarioEditando = 0;
        private bool _modoEdicion = false;

        // ── Controles creados por código ──────────────
        private Panel pnlHeader;
        private Panel pnlFiltros;
        private Panel pnlFormulario;
        private DataGridView dgvUsuarios;
        private TextBox txtBuscar;
        private ComboBox cmbCurso;
        private Label lblTituloForm;
        private TextBox txtMatricula;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private ComboBox cmbCursoForm;
        private TextBox txtSeccion;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private ComboBox cmbRol;
        private Button btnNuevo;
        private Button btnGuardar;

        public frmUsuarios()
        {
            InitializeComponent();
            _usuarioRepo = new UsuarioRepository();
            _authService = new AuthService();
            ConfigurarFormulario();
            CargarUsuarios();
        }

        // ── Configurar todo el formulario ─────────────
        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Usuarios";
            this.Size = new Size(950, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            ConstruirHeader();
            ConstruirFiltros();
            ConstruirFormularioLateral();
            ConstruirGrilla();
        }

        // ── Header ────────────────────────────────────
        private void ConstruirHeader()
        {
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(21, 101, 192)
            };

            var lblTitulo = new Label
            {
                Text = "👥  GESTIÓN DE USUARIOS",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            };

            btnNuevo = new Button
            {
                Text = "➕  Nuevo Usuario",
                Size = new Size(150, 34),
                Location = new Point(760, 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += BtnNuevo_Click;

            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(btnNuevo);
            this.Controls.Add(pnlHeader);
        }

        // ── Barra de filtros ──────────────────────────
        private void ConstruirFiltros()
        {
            pnlFiltros = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Color.FromArgb(245, 245, 245),
                Padding = new Padding(10, 8, 10, 8)
            };

            txtBuscar = new TextBox
            {
                Size = new Size(260, 30),
                Location = new Point(12, 10),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            // PlaceholderText solo en .NET 5+
            // txtBuscar.PlaceholderText = "Buscar por nombre o matrícula...";

            cmbCurso = new ComboBox
            {
                Size = new Size(140, 30),
                Location = new Point(284, 10),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCurso.Items.AddRange(new object[]{
                "Todos", "1ro", "2do", "3ro", "4to", "5to", "6to"
            });
            cmbCurso.SelectedIndex = 0;

            var btnBuscar = new Button
            {
                Text = "🔍  Buscar",
                Size = new Size(100, 30),
                Location = new Point(436, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Click += (s, e) => CargarUsuarios();

            var btnExportar = new Button
            {
                Text = "📋  Exportar",
                Size = new Size(100, 30),
                Location = new Point(548, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(230, 81, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnExportar.FlatAppearance.BorderSize = 0;
            btnExportar.Click += BtnExportar_Click;

            pnlFiltros.Controls.AddRange(new Control[]{
                txtBuscar, cmbCurso, btnBuscar, btnExportar
            });
            this.Controls.Add(pnlFiltros);
        }

        // ── Panel formulario lateral ──────────────────
        private void ConstruirFormularioLateral()
        {
            pnlFormulario = new Panel
            {
                Dock = DockStyle.Right,
                Width = 300,
                BackColor = Color.White,
                Padding = new Padding(16),
                Visible = false
            };

            // Separador izquierdo
            var sep = new Panel
            {
                Dock = DockStyle.Left,
                Width = 1,
                BackColor = Color.FromArgb(224, 224, 224)
            };
            pnlFormulario.Controls.Add(sep);

            lblTituloForm = new Label
            {
                Text = "NUEVO USUARIO",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192),
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Campos del formulario
            txtMatricula = CrearCampo("Matrícula *");
            txtNombre = CrearCampo("Nombre *");
            txtApellido = CrearCampo("Apellido *");

            cmbCursoForm = new ComboBox
            {
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 0, 0, 6)
            };
            cmbCursoForm.Items.AddRange(new object[]{
                "1ro","2do","3ro","4to","5to","6to"
            });

            txtSeccion = CrearCampo("Sección * (Ej: A, B, C)");
            txtEmail = CrearCampo("Email (opcional)");
            txtPassword = CrearCampo("Contraseña *");
            txtPassword.PasswordChar = '●';

            cmbRol = new ComboBox
            {
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 0, 0, 10)
            };
            cmbRol.Items.AddRange(new object[]{
                "Votante", "Administrador", "Representante de Plancha"
            });
            cmbRol.SelectedIndex = 0;

            // Botones
            var pnlBotones = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42
            };

            btnGuardar = new Button
            {
                Text = "💾  Guardar",
                Size = new Size(120, 36),
                Location = new Point(0, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            var btnCancelar = new Button
            {
                Text = "Cancelar",
                Size = new Size(90, 36),
                Location = new Point(130, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(224, 224, 224),
                ForeColor = Color.FromArgb(50, 50, 50),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => OcultarFormulario();

            pnlBotones.Controls.AddRange(new Control[] { btnGuardar, btnCancelar });

            // Etiquetas de cursos y rol
            var lblCurso = new Label
            {
                Text = "Curso *",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 18
            };
            var lblRol = new Label
            {
                Text = "Rol *",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 18
            };

            // Agregar controles en orden INVERSO (Dock:Top apila de abajo hacia arriba)
            pnlFormulario.Controls.Add(pnlBotones);
            pnlFormulario.Controls.Add(lblRol);
            pnlFormulario.Controls.Add(cmbRol);
            pnlFormulario.Controls.Add(txtPassword);
            pnlFormulario.Controls.Add(txtEmail);
            pnlFormulario.Controls.Add(txtSeccion);
            pnlFormulario.Controls.Add(lblCurso);
            pnlFormulario.Controls.Add(cmbCursoForm);
            pnlFormulario.Controls.Add(txtApellido);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(txtMatricula);
            pnlFormulario.Controls.Add(lblTituloForm);

            this.Controls.Add(pnlFormulario);
        }

        // ── DataGridView ──────────────────────────────
        private void ConstruirGrilla()
        {
            dgvUsuarios = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Color.FromArgb(224, 224, 224)
            };

            // Estilo del header
            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 35, 126);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvUsuarios.ColumnHeadersHeight = 36;
            dgvUsuarios.EnableHeadersVisualStyles = false;

            // Estilo de filas alternas
            dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);

            // Columnas
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "IdUsuario", HeaderText = "ID", Width = 50, FillWeight = 5 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Matricula", HeaderText = "Matrícula", FillWeight = 15 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Nombre", HeaderText = "Nombre", FillWeight = 20 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Apellido", HeaderText = "Apellido", FillWeight = 20 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Curso", HeaderText = "Curso", FillWeight = 10 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Seccion", HeaderText = "Sección", FillWeight = 10 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Rol", HeaderText = "Rol", FillWeight = 15 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "YaVoto", HeaderText = "Votó", FillWeight = 10 });

            // Columnas de acción
            var colEditar = new DataGridViewButtonColumn
            {
                Name = "Editar",
                HeaderText = "",
                Text = "✏ Editar",
                UseColumnTextForButtonValue = true,
                FillWeight = 10,
                FlatStyle = FlatStyle.Flat
            };
            var colEliminar = new DataGridViewButtonColumn
            {
                Name = "Eliminar",
                HeaderText = "",
                Text = "🗑 Borrar",
                UseColumnTextForButtonValue = true,
                FillWeight = 10,
                FlatStyle = FlatStyle.Flat
            };

            dgvUsuarios.Columns.Add(colEditar);
            dgvUsuarios.Columns.Add(colEliminar);
            dgvUsuarios.CellClick += DgvUsuarios_CellClick;
            dgvUsuarios.CellFormatting += DgvUsuarios_CellFormatting;

            this.Controls.Add(dgvUsuarios);
        }

        // ── Cargar usuarios en la grilla ──────────────
        private void CargarUsuarios()
        {
            dgvUsuarios.Rows.Clear();

            // Obtener padrón activo del usuario en sesión
            int idPadron = AuthService.UsuarioActual?.IdPadron ?? 1;
            List<Usuario> lista = _usuarioRepo.ObtenerPorPadron(idPadron ?? 1);

            // Filtro de búsqueda
            string busqueda = txtBuscar?.Text.Trim().ToLower() ?? "";
            string curso = cmbCurso?.SelectedItem?.ToString() ?? "Todos";

            foreach (var u in lista)
            {
                if (!string.IsNullOrEmpty(busqueda))
                    if (!u.Nombre.ToLower().Contains(busqueda) &&
                        !u.Apellido.ToLower().Contains(busqueda) &&
                        !u.Matricula.ToLower().Contains(busqueda))
                        continue;

                if (curso != "Todos" && u.Curso != curso)
                    continue;

                dgvUsuarios.Rows.Add(
                    u.IdUsuario,
                    u.Matricula,
                    u.Nombre,
                    u.Apellido,
                    u.Curso,
                    u.Seccion,
                    u.Rol.ToString(),
                    u.YaVoto ? "✅ Sí" : "⬜ No"
                );
            }

            // Total en el header
            this.Text = $"Gestión de Usuarios — {dgvUsuarios.Rows.Count} registros";
        }

        // ── Clic en botones de la grilla ──────────────
        private void DgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == dgvUsuarios.Columns["Editar"].Index)
            {
                int id = Convert.ToInt32(dgvUsuarios.Rows[e.RowIndex].Cells["IdUsuario"].Value);
                CargarUsuarioEnFormulario(id);
            }
            else if (e.ColumnIndex == dgvUsuarios.Columns["Eliminar"].Index)
            {
                int id = Convert.ToInt32(dgvUsuarios.Rows[e.RowIndex].Cells["IdUsuario"].Value);
                EliminarUsuario(id);
            }
        }

        // ── Colorear filas de la grilla ───────────────
        private void DgvUsuarios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvUsuarios.Rows[e.RowIndex];
            var voto = row.Cells["YaVoto"].Value?.ToString();

            if (voto == "✅ Sí")
                row.DefaultCellStyle.ForeColor = Color.FromArgb(46, 125, 50);

            // Color botón editar
            if (dgvUsuarios.Columns[e.ColumnIndex].Name == "Editar")
            {
                e.CellStyle.BackColor = Color.FromArgb(21, 101, 192);
                e.CellStyle.ForeColor = Color.White;
            }
            // Color botón eliminar
            if (dgvUsuarios.Columns[e.ColumnIndex].Name == "Eliminar")
            {
                e.CellStyle.BackColor = Color.FromArgb(198, 40, 40);
                e.CellStyle.ForeColor = Color.White;
            }
        }

        // ── Mostrar formulario para nuevo usuario ─────
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            _modoEdicion = false;
            _idUsuarioEditando = 0;
            LimpiarFormulario();
            lblTituloForm.Text = "NUEVO USUARIO";
            pnlFormulario.Visible = true;
            txtMatricula.ReadOnly = false;
            txtMatricula.Focus();
        }

        // ── Guardar usuario (crear o editar) ──────────
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            var usuario = new Usuario
            {
                Matricula = txtMatricula.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Curso = cmbCursoForm.SelectedItem?.ToString(),
                Seccion = txtSeccion.Text.Trim().ToUpper(),
                Email = txtEmail.Text.Trim(),
                Rol = (RolUsuario)cmbRol.SelectedIndex,
                IdPadron = AuthService.UsuarioActual?.IdPadron ?? 1
            };

            bool ok;

            if (_modoEdicion)
            {
                usuario.IdUsuario = _idUsuarioEditando;
                ok = _usuarioRepo.Actualizar(usuario);
            }
            else
            {
                // Verificar matrícula duplicada
                if (_usuarioRepo.MatriculaExiste(usuario.Matricula))
                {
                    MessageBox.Show(
                        "Esa matrícula ya está registrada.",
                        "Matrícula Duplicada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtMatricula.Focus();
                    return;
                }

                string hash = AuthService.HashearPassword(txtPassword.Text);
                ok = _usuarioRepo.Insertar(usuario, hash);
            }

            if (ok)
            {
                MessageBox.Show(
                    _modoEdicion ? "Usuario actualizado correctamente." : "Usuario registrado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                OcultarFormulario();
                CargarUsuarios();
            }
        }

        // ── Cargar usuario en formulario para editar ──
        private void CargarUsuarioEnFormulario(int idUsuario)
        {
            // Buscar en la grilla
            foreach (DataGridViewRow row in dgvUsuarios.Rows)
            {
                if (Convert.ToInt32(row.Cells["IdUsuario"].Value) == idUsuario)
                {
                    _modoEdicion = true;
                    _idUsuarioEditando = idUsuario;
                    lblTituloForm.Text = "EDITAR USUARIO";
                    txtMatricula.Text = row.Cells["Matricula"].Value?.ToString();
                    txtMatricula.ReadOnly = true;  // No se puede cambiar matrícula
                    txtNombre.Text = row.Cells["Nombre"].Value?.ToString();
                    txtApellido.Text = row.Cells["Apellido"].Value?.ToString();
                    cmbCursoForm.Text = row.Cells["Curso"].Value?.ToString();
                    txtSeccion.Text = row.Cells["Seccion"].Value?.ToString();
                    txtPassword.Text = "";
                    txtPassword.Enabled = false;  // No editar contraseña aquí

                    string rol = row.Cells["Rol"].Value?.ToString();
                    cmbRol.SelectedIndex = rol == "Administrador" ? 1 :
                                            rol == "RepresentantePlancha" ? 2 : 0;

                    pnlFormulario.Visible = true;
                    break;
                }
            }
        }

        // ── Eliminar usuario ──────────────────────────
        private void EliminarUsuario(int idUsuario)
        {
            var confirm = MessageBox.Show(
                "¿Seguro que deseas eliminar este usuario?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                bool ok = _usuarioRepo.Desactivar(idUsuario);
                if (ok)
                {
                    MessageBox.Show("Usuario eliminado.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarUsuarios();
                }
            }
        }

        // ── Exportar lista a CSV ──────────────────────
        private void BtnExportar_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog
            {
                Filter = "CSV (*.csv)|*.csv",
                FileName = $"Usuarios_{DateTime.Now:yyyyMMdd}"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("Matrícula,Nombre,Apellido,Curso,Sección,Rol,Votó");

                foreach (DataGridViewRow row in dgvUsuarios.Rows)
                {
                    sb.AppendLine(
                        $"{row.Cells["Matricula"].Value}," +
                        $"{row.Cells["Nombre"].Value}," +
                        $"{row.Cells["Apellido"].Value}," +
                        $"{row.Cells["Curso"].Value}," +
                        $"{row.Cells["Seccion"].Value}," +
                        $"{row.Cells["Rol"].Value}," +
                        $"{row.Cells["YaVoto"].Value}");
                }

                System.IO.File.WriteAllText(sfd.FileName, sb.ToString(),
                    System.Text.Encoding.UTF8);

                MessageBox.Show("Lista exportada correctamente.", "Exportado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ── Validar campos del formulario ─────────────
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            { MessageBox.Show("La matrícula es obligatoria."); txtMatricula.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            { MessageBox.Show("El nombre es obligatorio."); txtNombre.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            { MessageBox.Show("El apellido es obligatorio."); txtApellido.Focus(); return false; }

            if (cmbCursoForm.SelectedIndex < 0)
            { MessageBox.Show("Selecciona un curso."); cmbCursoForm.Focus(); return false; }

            if (string.IsNullOrWhiteSpace(txtSeccion.Text))
            { MessageBox.Show("La sección es obligatoria."); txtSeccion.Focus(); return false; }

            if (!_modoEdicion && string.IsNullOrWhiteSpace(txtPassword.Text))
            { MessageBox.Show("La contraseña es obligatoria."); txtPassword.Focus(); return false; }

            if (!_modoEdicion && txtPassword.Text.Length < 6)
            { MessageBox.Show("La contraseña debe tener al menos 6 caracteres."); return false; }

            return true;
        }

        // ── Limpiar formulario ────────────────────────
        private void LimpiarFormulario()
        {
            txtMatricula.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            cmbCursoForm.SelectedIndex = -1;
            txtSeccion.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtPassword.Enabled = true;
            cmbRol.SelectedIndex = 0;
        }

        // ── Ocultar panel lateral ─────────────────────
        private void OcultarFormulario()
        {
            pnlFormulario.Visible = false;
            LimpiarFormulario();
        }

        // ── Helper: crear TextBox con etiqueta ────────
        private TextBox CrearCampo(string etiqueta)
        {
            var lbl = new Label
            {
                Text = etiqueta,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 18
            };
            pnlFormulario.Controls.Add(lbl);

            var txt = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 6)
            };
            return txt;
        }
    }
}
