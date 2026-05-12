using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaVotaciones.Models
{
    public class Padron
    {
        // ── Propiedades ──────────────────────────────
        public int IdPadron { get; set; }
        public string Nombre { get; set; }    // Ej: "5to A", "Colegio General"
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool Activo { get; set; }

        // Relaciones
        public List<Usuario> Votantes { get; set; }
        public List<Plancha> Planchas { get; set; }

        // ── Constructor vacío ─────────────────────────
        public Padron()
        {
            Votantes = new List<Usuario>();
            Planchas = new List<Plancha>();
            Activo = true;
        }

        // ── Constructor completo ──────────────────────
        public Padron(string nombre, string descripcion,
                      DateTime fechaInicio, DateTime fechaFin)
        {
            Nombre = nombre;
            Descripcion = descripcion;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
            Activo = true;
            Votantes = new List<Usuario>();
            Planchas = new List<Plancha>();
        }

        // ── Métodos ───────────────────────────────────

        // Total de personas habilitadas para votar
        public int TotalPadron() => Votantes.Count;

        // Cuántos ya votaron
        public int TotalVotaron() => Votantes.Count(u => u.YaVoto);

        // Cuántos NO han votado aún
        public int TotalPendientes() => Votantes.Count(u => !u.YaVoto);

        // Porcentaje de participación
        public double PorcentajeParticipacion()
        {
            if (TotalPadron() == 0) return 0;
            return Math.Round((TotalVotaron() * 100.0) / TotalPadron(), 2);
        }

        // Verifica si la votación está activa en este momento
        public bool VotacionEnCurso()
        {
            return Activo
                && DateTime.Now >= FechaInicio
                && DateTime.Now <= FechaFin;
        }

        // Tiempo restante para que cierre la votación
        public TimeSpan TiempoRestante()
        {
            if (!VotacionEnCurso()) return TimeSpan.Zero;
            return FechaFin - DateTime.Now;
        }

        // Verifica si un usuario pertenece a este padrón
        public bool UsuarioPerteneceAlPadron(int idUsuario)
        {
            return Votantes.Any(u => u.IdUsuario == idUsuario);
        }

        // Plancha con más votos (ganadora provisional)
        public Plancha PlanchaLider()
        {
            if (Planchas == null || Planchas.Count == 0) return null;
            return Planchas.OrderByDescending(p => p.TotalVotos).First();
        }

        public override string ToString()
        {
            return $"Padrón: {Nombre} | Votantes: {TotalPadron()} | " +
                   $"Participación: {PorcentajeParticipacion()}%";
        }
    }
}