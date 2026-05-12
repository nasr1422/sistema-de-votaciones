using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SistemaVotaciones.Models;

namespace SistemaVotaciones.Data
{
    public class PlanchaRepository
    {
        // ── Obtener todas las planchas de un padrón ───
        public List<Plancha> ObtenerPorPadron(int idPadron)
        {
            string sql = @"SELECT * FROM Planchas
                           WHERE IdPadron = @IdPadron
                           ORDER BY TotalVotos DESC";
            var parametros = new[]
            {
                new SqlParameter("@IdPadron", idPadron)
            };

            DataTable dt = DatabaseHelper.EjecutarConsulta(sql, parametros);
            var lista = new List<Plancha>();

            foreach (DataRow row in dt.Rows)
                lista.Add(MapearPlancha(row));

            return lista;
        }

        // ── Obtener solo las aprobadas (para votar) ───
        public List<Plancha> ObtenerAprobadas(int idPadron)
        {
            string sql = @"SELECT * FROM Planchas
                           WHERE IdPadron = @IdPadron AND Estado = 1
                           ORDER BY Nombre";
            var parametros = new[]
            {
                new SqlParameter("@IdPadron", idPadron)
            };

            DataTable dt = DatabaseHelper.EjecutarConsulta(sql, parametros);
            var lista = new List<Plancha>();

            foreach (DataRow row in dt.Rows)
                lista.Add(MapearPlancha(row));

            return lista;
        }

        // ── Insertar plancha nueva ────────────────────
        public bool Insertar(Plancha p)
        {
            string sql = @"INSERT INTO Planchas
                           (IdPadron, Nombre, Lema, Color, RutaLogo, Estado)
                           VALUES
                           (@IdPadron, @Nombre, @Lema, @Color, @RutaLogo, @Estado)";

            var parametros = new[]
            {
                new SqlParameter("@IdPadron",  p.IdPadron),
                new SqlParameter("@Nombre",    p.Nombre),
                new SqlParameter("@Lema",      p.Lema     ?? (object)DBNull.Value),
                new SqlParameter("@Color",     p.Color    ?? (object)DBNull.Value),
                new SqlParameter("@RutaLogo",  p.RutaLogo ?? (object)DBNull.Value),
                new SqlParameter("@Estado",    (int)p.Estado)
            };

            return DatabaseHelper.EjecutarComando(sql, parametros) > 0;
        }

        // ── Aprobar o rechazar plancha ────────────────
        public bool CambiarEstado(int idPlancha, EstadoPlancha estado)
        {
            string sql = "UPDATE Planchas SET Estado = @Estado WHERE IdPlancha = @IdPlancha";
            var parametros = new[]
            {
                new SqlParameter("@Estado",    (int)estado),
                new SqlParameter("@IdPlancha", idPlancha)
            };
            return DatabaseHelper.EjecutarComando(sql, parametros) > 0;
        }

        // ── Mapear DataRow → objeto Plancha ───────────
        private Plancha MapearPlancha(DataRow row)
        {
            return new Plancha
            {
                IdPlancha = Convert.ToInt32(row["IdPlancha"]),
                Nombre = row["Nombre"].ToString(),
                Lema = row["Lema"] == DBNull.Value ? "" : row["Lema"].ToString(),
                Color = row["Color"] == DBNull.Value ? "" : row["Color"].ToString(),
                RutaLogo = row["RutaLogo"] == DBNull.Value ? "" : row["RutaLogo"].ToString(),
                Estado = (EstadoPlancha)Convert.ToInt32(row["Estado"]),
                TotalVotos = Convert.ToInt32(row["TotalVotos"]),
                FechaRegistro = Convert.ToDateTime(row["FechaRegistro"])
            };
        }
    }
}
