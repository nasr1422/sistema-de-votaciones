using System;

namespace SistemaVotaciones.Models
{
    public enum RolUsuario
    {
        Votante,
        Administrador,
        RepresentantePlancha
    }

    public class Usuario
    {
        // ── Propiedades ──────────────────────────────
        public int IdUsuario { get; set; }

        public int? IdPadron { get; set; }
        public string Matricula { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Curso { get; set; }
        public string Seccion { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public RolUsuario Rol { get; set; }
        public bool YaVoto { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        // ── Constructor vacío (para DataBinding con grillas) ──
        public Usuario()
        {
            FechaRegistro = DateTime.Now;
            Activo = true;
            YaVoto = false;
            Rol = RolUsuario.Votante;
        }

        // ── Constructor completo ──────────────────────
        public Usuario(string matricula, string nombre, string apellido,
                       string curso, string seccion, string email, RolUsuario rol)
        {
            Matricula = matricula;
            Nombre = nombre;
            Apellido = apellido;
            Curso = curso;
            Seccion = seccion;
            Email = email;
            Rol = rol;
            YaVoto = false;
            Activo = true;
            FechaRegistro = DateTime.Now;
        }

        // ── Métodos ───────────────────────────────────

        // Nombre completo para mostrar en pantalla
        public string NombreCompleto()
        {
            return $"{Nombre} {Apellido}";
        }

        // Valida que los campos obligatorios estén llenos
        public bool EsValido()
        {
            return !string.IsNullOrWhiteSpace(Matricula)
                && !string.IsNullOrWhiteSpace(Nombre)
                && !string.IsNullOrWhiteSpace(Apellido)
                && !string.IsNullOrWhiteSpace(Curso)
                && !string.IsNullOrWhiteSpace(Seccion);
        }

        // Representación en texto (útil para logs y depuración)
        public override string ToString()
        {
            return $"[{Matricula}] {NombreCompleto()} - {Curso}{Seccion} - {Rol}";
        }
    }
}
