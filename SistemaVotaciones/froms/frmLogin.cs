using SistemaVotaciones.Data;
using SistemaVotaciones.Services;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaVotaciones
{
    public partial class frmLogin : Form
    {
        private readonly AuthService _authService;
        private int _intentosFallidos = 0;
        private const int MaxIntentos = 3;

        public frmLogin()
        {
            InitializeComponent();
            _authService = new AuthService();
            ConfigurarFormulario();
        }

        // ── Configuración visual del formulario ───────
        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Votaciones - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Size = new Size(420, 520);
            this.BackColor = Color.White;

            // Header
            pnlHeader.BackColor = Color.FromArgb(21, 101, 192);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 130;

            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Dock = DockStyle.Fill;

            lblSubtitulo.ForeColor = Color.FromArgb(200, 220, 255);
            lblSubtitulo.Font = new Font("Segoe UI", 9);
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;

            // Campos
            EstilizarTextBox(txtMatricula);
            EstilizarTextBox(txtPassword);
            txtPassword.PasswordChar = '●';

            // Botón ingresar
            btnIngresar.BackColor = Color.FromArgb(21, 101, 192);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.Size = new Size(320, 45);
            btnIngresar.Cursor = Cursors.Hand;

            // Error label
            lblError.ForeColor = Color.FromArgb(198, 40, 40);
            lblError.Font = new Font("Segoe UI", 9);
            lblError.Visible = false;

            // Tecla Enter en los campos
            txtMatricula.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Enter) txtPassword.Focus();
            };
            txtPassword.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Enter) btnIngresar_Click(s, e);
            };
        }

        // ── Estilo uniforme para TextBox ──────────────
        private void EstilizarTextBox(TextBox txt)
        {
            txt.Font = new Font("Segoe UI", 11);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Height = 35;
        }

        // ── Evento: clic en Ingresar ──────────────────
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string matricula = txtMatricula.Text.Trim();
            string password = txtPassword.Text;

            // Validar campos vacíos
            if (string.IsNullOrEmpty(matricula) || string.IsNullOrEmpty(password))
            {
                MostrarError("Completa todos los campos.");
                return;
            }

            // Intentar login
            bool loginExitoso = _authService.Login(matricula, password);

            if (loginExitoso)
            {
                AbrirMenuSegunRol();
            }
            else
            {
                _intentosFallidos++;
                int restantes = MaxIntentos - _intentosFallidos;

                if (_intentosFallidos >= MaxIntentos)
                {
                    MessageBox.Show(
                        "Demasiados intentos fallidos.\nEl sistema se cerrará.",
                        "Acceso Bloqueado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop);
                    Application.Exit();
                    return;
                }

                MostrarError($"Matrícula o contraseña incorrecta. Intentos restantes: {restantes}");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        // ── Abrir formulario según rol ─────────────────
        private void AbrirMenuSegunRol()
        {
            this.Hide();

            // Todos los roles van al menú principal
            // El menú muestra u oculta opciones según el rol
            var menu = new frmMenu();
            menu.FormClosed += (s, e) => this.Close();
            menu.Show();
        }

        // ── Mostrar mensaje de error ───────────────────
        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;

            // Animación sutil: parpadeo del campo
            txtPassword.BackColor = Color.FromArgb(255, 235, 235);
            System.Threading.Tasks.Task.Delay(600).ContinueWith(_ =>
            {
                this.Invoke((Action)(() =>
                    txtPassword.BackColor = Color.White));
            });
        }

        // ── Al cargar el formulario ───────────────────
        private void frmLogin_Load(object sender, EventArgs e)
        {
            // Verificar conexión a la base de datos al iniciar
            if (!DatabaseHelper.ProbarConexion())
            {
                MessageBox.Show(
                    "No se pudo conectar a la base de datos.\n" +
                    "Verifica la cadena de conexión en DatabaseHelper.cs",
                    "Error de Conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            txtMatricula.Focus();
        }

        private void btnIngresar_Click_1(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string matricula = txtMatricula.Text.Trim();
            string password = txtPassword.Text;

            // Validar campos vacíos
            if (string.IsNullOrEmpty(matricula) || string.IsNullOrEmpty(password))
            {
                MostrarError("Completa todos los campos.");
                return;
            }

            // Intentar login
            bool loginExitoso = _authService.Login(matricula, password);

            if (loginExitoso)
            {
                AbrirMenuSegunRol();
            }
            else
            {
                _intentosFallidos++;
                int restantes = MaxIntentos - _intentosFallidos;

                if (_intentosFallidos >= MaxIntentos)
                {
                    MessageBox.Show(
                        "Demasiados intentos fallidos.\nEl sistema se cerrará.",
                        "Acceso Bloqueado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop);
                    Application.Exit();
                    return;
                }

                MostrarError($"Matrícula o contraseña incorrecta. Intentos restantes: {restantes}");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
