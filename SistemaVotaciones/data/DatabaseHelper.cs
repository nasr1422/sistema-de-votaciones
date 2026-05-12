using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemaVotaciones.Data
{
    public class DatabaseHelper
    {
        // ── Cadena de conexión ────────────────────────
        // Cambia "TU_SERVIDOR" por el nombre de tu instancia SQL Server
        // Ejemplo: "localhost", ".\SQLEXPRESS", "(localdb)\MSSQLLocalDB"
        private static readonly string _connectionString =
            "Server=TU_SERVIDOR;" +
            "Database=SistemaVotaciones;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        // ── Obtener conexión abierta ──────────────────
        public static SqlConnection GetConnection()
        {
            try
            {
                var conn = new SqlConnection(_connectionString);
                conn.Open();
                return conn;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Error al conectar con la base de datos:\n{ex.Message}",
                    "Error de Conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return null;
            }
        }

        // ── Verificar si la conexión funciona ─────────
        public static bool ProbarConexion()
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    return conn.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }

        // ── Ejecutar consulta SELECT → DataTable ──────
        public static DataTable EjecutarConsulta(string sql,
            SqlParameter[] parametros = null)
        {
            var tabla = new DataTable();
            try
            {
                using (var conn = GetConnection())
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (parametros != null)
                        cmd.Parameters.AddRange(parametros);

                    using (var adapter = new SqlDataAdapter(cmd))
                        adapter.Fill(tabla);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Error al ejecutar consulta:\n{ex.Message}",
                    "Error SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            return tabla;
        }

        // ── Ejecutar INSERT / UPDATE / DELETE ─────────
        // Devuelve filas afectadas (-1 si hubo error)
        public static int EjecutarComando(string sql,
            SqlParameter[] parametros = null)
        {
            try
            {
                using (var conn = GetConnection())
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (parametros != null)
                        cmd.Parameters.AddRange(parametros);

                    return cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Error al ejecutar comando:\n{ex.Message}",
                    "Error SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return -1;
            }
        }

        // ── Ejecutar y devolver un solo valor ─────────
        // Útil para COUNT, MAX, SUM, etc.
        public static object EjecutarEscalar(string sql,
            SqlParameter[] parametros = null)
        {
            try
            {
                using (var conn = GetConnection())
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (parametros != null)
                        cmd.Parameters.AddRange(parametros);

                    return cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Error al ejecutar escalar:\n{ex.Message}",
                    "Error SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return null;
            }
        }

        // ── Ejecutar Stored Procedure → DataTable ─────
        public static DataTable EjecutarSP(string nombreSP,
            SqlParameter[] parametros = null)
        {
            var tabla = new DataTable();
            try
            {
                using (var conn = GetConnection())
                using (var cmd = new SqlCommand(nombreSP, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parametros != null)
                        cmd.Parameters.AddRange(parametros);

                    using (var adapter = new SqlDataAdapter(cmd))
                        adapter.Fill(tabla);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Error al ejecutar procedimiento:\n{ex.Message}",
                    "Error SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            return tabla;
        }

        // ── Ejecutar SP que devuelve múltiples tablas ─
        // Útil para sp_ObtenerEstadisticas (devuelve 2 SELECTs)
        public static DataSet EjecutarSPDataSet(string nombreSP,
            SqlParameter[] parametros = null)
        {
            var ds = new DataSet();
            try
            {
                using (var conn = GetConnection())
                using (var cmd = new SqlCommand(nombreSP, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parametros != null)
                        cmd.Parameters.AddRange(parametros);

                    using (var adapter = new SqlDataAdapter(cmd))
                        adapter.Fill(ds);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Error al ejecutar procedimiento:\n{ex.Message}",
                    "Error SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            return ds;
        }
    }
}
