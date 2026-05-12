using System;
using System.Data.SqlClient;
using SistemaVotaciones.Models;

namespace SistemaVotaciones.Data
{
    public class VotoRepository
    {
        // ── Emitir voto usando el Stored Procedure ────
        // Retorna true si el voto se registró correctamente
        public bool EmitirVoto(Voto voto)
        {
            try
            {
                var parametros = new[]
                {
                    new SqlParameter("@IdUsuario",    voto.IdUsuario),
                    new SqlParameter("@IdPlancha",    (object)voto.IdPlancha ?? DBNull.Value),
                    new SqlParameter("@Tipo",         (int)voto.Tipo),
                    new SqlParameter("@CodigoHash",   voto.CodigoHash),
                    new SqlParameter("@PadronOrigen", voto.PadronOrigen)
                };

                // Usamos EjecutarSP pero como el SP no devuelve SELECT
                // usamos EjecutarComando con CommandType SP
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new SqlCommand("sp_EmitirVoto", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(parametros);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error al emitir voto:\n{ex.Message}",
                    "Error",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }

        // ── Verificar si un usuario ya votó ──────────
        public bool UsuarioYaVoto(int idUsuario)
        {
            string sql = "SELECT COUNT(*) FROM Votos WHERE IdUsuario = @IdUsuario";
            var parametros = new[]
            {
                new SqlParameter("@IdUsuario", idUsuario)
            };
            object resultado = DatabaseHelper.EjecutarEscalar(sql, parametros);
            return Convert.ToInt32(resultado) > 0;
        }

        // ── Total de votos emitidos en un padrón ──────
        public int TotalVotosEmitidos(int idPadron)
        {
            string sql = @"SELECT COUNT(*) FROM Votos v
                           JOIN Usuarios u ON u.IdUsuario = v.IdUsuario
                           WHERE u.IdPadron = @IdPadron";
            var parametros = new[]
            {
                new SqlParameter("@IdPadron", idPadron)
            };
            object resultado = DatabaseHelper.EjecutarEscalar(sql, parametros);
            return Convert.ToInt32(resultado);
        }

        // ── Total votos nulos en un padrón ────────────
        public int TotalVotosNulos(int idPadron)
        {
            string sql = @"SELECT COUNT(*) FROM Votos v
                           JOIN Usuarios u ON u.IdUsuario = v.IdUsuario
                           WHERE u.IdPadron = @IdPadron AND v.Tipo = 1";
            var parametros = new[]
            {
                new SqlParameter("@IdPadron", idPadron)
            };
            object resultado = DatabaseHelper.EjecutarEscalar(sql, parametros);
            return Convert.ToInt32(resultado);
        }
    }
}
