using System;
using System.Collections.Generic;
using System.Drawing;

namespace SistemaVotaciones.Models
{
    public enum EstadoPlancha
    {
        Pendiente,
        Aprobada,
        Descalificada
    }

    public class Plancha
    {
        // ── Propiedades ──────────────────────────────
        public int IdPlancha { get; set; }

        public int? IdPadron { get; set; }
        public string Nombre { get; set; }
        public string Lema { get; set; }
        public string Color { get; set; }        // Color hex ej: "#FF0000"
        public string RutaLogo { get; set; }        // Ruta de imagen del logo
        public EstadoPlancha Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int TotalVotos { get; set; }

        // Relación: una plancha tiene varios candidatos
        public List<Candidato> Candidatos { get; set; }

        // ── Constructor vacío ─────────────────────────
        public Plancha()
        {
            Candidatos = new List<Candidato>();
            Estado = EstadoPlancha.Pendiente;
            FechaRegistro = DateTime.Now;
            TotalVotos = 0;
        }

        // ── Constructor completo ──────────────────────
        public Plancha(string nombre, string lema, string color, string rutaLogo)
        {
            Nombre = nombre;
            Lema = lema;
            Color = color;
            RutaLogo = rutaLogo;
            Estado = EstadoPlancha.Pendiente;
            FechaRegistro = DateTime.Now;
            TotalVotos = 0;
            Candidatos = new List<Candidato>();
        }

        // ── Métodos ───────────────────────────────────

        // Agrega un candidato a la plancha
        public void AgregarCandidato(Candidato candidato)
        {
            candidato.IdPlancha = this.IdPlancha;
            Candidatos.Add(candidato);
        }

        // Devuelve el candidato a presidente de la plancha
        public Candidato ObtenerPresidente()
        {
            return Candidatos.Find(c => c.Cargo == "Presidente");
        }

        // Calcula el porcentaje de votos respecto al total del padrón
        public double CalcularPorcentaje(int totalVotosPadron)
        {
            if (totalVotosPadron == 0) return 0;
            return Math.Round((TotalVotos * 100.0) / totalVotosPadron, 2);
        }

        // Valida que la plancha tenga al menos un presidente
        public bool EsValida()
        {
            return !string.IsNullOrWhiteSpace(Nombre)
                && Candidatos.Exists(c => c.Cargo == "Presidente");
        }

        public override string ToString()
        {
            return $"Plancha: {Nombre} | Lema: {Lema} | Votos: {TotalVotos}";
        }
    }
}
