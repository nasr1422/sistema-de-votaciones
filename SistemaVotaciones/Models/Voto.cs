using System;

namespace SistemaVotaciones.Models
{
    public enum TipoVoto
    {
        Plancha,   // Voto a una plancha específica
        Nulo,      // Voto nulo
        Blanco     // Voto en blanco
    }

    public class Voto
    {
        // ── Propiedades ──────────────────────────────
        public int IdVoto { get; set; }
        public int IdUsuario { get; set; }    // FK → Usuario (quién votó)
        public int? IdPlancha { get; set; }    // FK → Plancha (null si es nulo/blanco)
        public TipoVoto Tipo { get; set; }
        public DateTime FechaHora { get; set; }
        public string CodigoHash { get; set; }    // Hash único para integridad del voto
        public string PadronOrigen { get; set; }    // Padrón al que pertenece el votante

        // ── Constructor vacío ─────────────────────────
        public Voto()
        {
            FechaHora = DateTime.Now;
            CodigoHash = GenerarHash();
        }

        // ── Constructor: voto a plancha ───────────────
        public Voto(int idUsuario, int idPlancha, string padronOrigen)
        {
            IdUsuario = idUsuario;
            IdPlancha = idPlancha;
            Tipo = TipoVoto.Plancha;
            FechaHora = DateTime.Now;
            PadronOrigen = padronOrigen;
            CodigoHash = GenerarHash();
        }

        // ── Constructor: voto nulo o blanco ──────────
        public Voto(int idUsuario, TipoVoto tipo, string padronOrigen)
        {
            IdUsuario = idUsuario;
            IdPlancha = null;
            Tipo = tipo;
            FechaHora = DateTime.Now;
            PadronOrigen = padronOrigen;
            CodigoHash = GenerarHash();
        }

        // ── Métodos ───────────────────────────────────

        // Genera un hash único para evitar manipulación del voto
        private string GenerarHash()
        {
            string datos = $"{IdUsuario}{IdPlancha}{FechaHora.Ticks}{Guid.NewGuid()}";
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(datos);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash).Substring(0, 20);
            }
        }

        // Indica si el voto fue a una plancha válida
        public bool EsVotoValido() => Tipo == TipoVoto.Plancha && IdPlancha.HasValue;

        public override string ToString()
        {
            return Tipo == TipoVoto.Plancha
                ? $"Voto válido → Plancha #{IdPlancha} | {FechaHora:dd/MM/yyyy HH:mm}"
                : $"Voto {Tipo} | {FechaHora:dd/MM/yyyy HH:mm}";
        }
    }
}
