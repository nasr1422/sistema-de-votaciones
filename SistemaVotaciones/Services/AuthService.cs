using System;
using SistemaVotaciones.Data;
using SistemaVotaciones.Models;

namespace SistemaVotaciones.Services
{
    public class AuthService
    {
        private readonly UsuarioRepository _usuarioRepo;

        // Usuario que está actualmente en sesión
        public static Usuario UsuarioActual { get; private set; }

        public AuthService()
        {
            _usuarioRepo = new UsuarioRepository();
        }

        // ── Login ─────────────────────────────────────
        // Devuelve true si las credenciales son correctas
        public bool Login(string matricula, string password)
        {
            if (string.IsNullOrWhiteSpace(matricula) ||
                string.IsNullOrWhiteSpace(password))
                return false;

            Usuario usuario = _usuarioRepo.ObtenerPorMatricula(matricula);

            if (usuario == null) return false;

            // Verificar contraseña con BCrypt
            bool passwordCorrecta = BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash);

            if (!passwordCorrecta) return false;

            // Guardar sesión
            UsuarioActual = usuario;

            // Registrar en log
            RegistrarAcceso(usuario.IdUsuario, "LOGIN", "Inicio de sesión exitoso");

            return true;
        }

        // ── Logout ────────────────────────────────────
        public void Logout()
        {
            if (UsuarioActual != null)
            {
                RegistrarAcceso(UsuarioActual.IdUsuario, "LOGOUT", "Cierre de sesión");
                UsuarioActual = null;
            }
        }

        // ── Verificar si hay sesión activa ────────────
        public static bool HaySesionActiva()
        {
            return UsuarioActual != null;
        }

        // ── Verificar rol del usuario en sesión ───────
        public static bool EsAdministrador()
        {
            return UsuarioActual?.Rol == RolUsuario.Administrador;
        }

        public static bool EsRepresentante()
        {
            return UsuarioActual?.Rol == RolUsuario.RepresentantePlancha;
        }

        public static bool EsVotante()
        {
            return UsuarioActual?.Rol == RolUsuario.Votante;
        }

        // ── Hashear contraseña nueva ──────────────────
        public static string HashearPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);
        }

        // ── Registrar acción en log ───────────────────
        private void RegistrarAcceso(int idUsuario, string accion, string detalle)
        {
            string sql = @"INSERT INTO LogAccesos (IdUsuario, Accion, Detalle, Exitoso)
                           VALUES (@IdUsuario, @Accion, @Detalle, 1)";

            var parametros = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@IdUsuario", idUsuario),
                new System.Data.SqlClient.SqlParameter("@Accion",    accion),
                new System.Data.SqlClient.SqlParameter("@Detalle",   detalle)
            };

            DatabaseHelper.EjecutarComando(sql, parametros);
        }
    }
}
