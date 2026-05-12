using System;

namespace SistemaVotaciones.Models
{
    public class Candidato
    {
        // ── Propiedades ──────────────────────────────
        public int IdCandidato { get; set; }
        public int IdPlancha { get; set; }      // FK → Plancha
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Cargo { get; set; }      // Presidente, Vicepresidente, etc.
        public string Curso { get; set; }
        public string Seccion { get; set; }
        public string Matricula { get; set; }
        public string RutaFoto { get; set; }      // Ruta de la foto del candidato
        public string Propuestas { get; set; }      // Breve descripción de propuestas

        // Relación: referencia a la plancha a la que pertenece
        public Plancha Plancha { get; set; }

        // ── Constructor vacío ─────────────────────────
        public Candidato() { }

        // ── Constructor completo ──────────────────────
        public Candidato(int idPlancha, string nombre, string apellido,
                         string cargo, string curso, string seccion, string matricula)
        {
            IdPlancha = idPlancha;
            Nombre = nombre;
            Apellido = apellido;
            Cargo = cargo;
            Curso = curso;
            Seccion = seccion;
            Matricula = matricula;
        }

        // ── Métodos ───────────────────────────────────

        public string NombreCompleto()
        {
            return $"{Nombre} {Apellido}";
        }

        // Información para mostrar en la tarjeta de votación
        public string ResumenTarjeta()
        {
            return $"{Cargo}\n{NombreCompleto()}\n{Curso} - {Seccion}";
        }

        public bool EsValido()
        {
            return !string.IsNullOrWhiteSpace(Nombre)
                && !string.IsNullOrWhiteSpace(Apellido)
                && !string.IsNullOrWhiteSpace(Cargo)
                && IdPlancha > 0;
        }

        public override string ToString()
        {
            return $"{Cargo}: {NombreCompleto()} ({Curso}{Seccion})";
        }
    }
}
