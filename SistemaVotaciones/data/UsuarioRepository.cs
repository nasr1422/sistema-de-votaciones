using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SistemaVotaciones.Models;

namespace SistemaVotaciones.Data
{
    public class UsuarioRepository
    {
        // ── Obtener usuario por matrícula (para login) ─
        public Usuario ObtenerPorMatricula(string matricula)
        {
            string sql = "SELECT * FROM Usuarios WHERE Matricula = @Matricula AND Activo = 1";
            var parametros = new[]
            {
                new SqlParameter("@Matricula", matricula)
            };

            DataTable dt = DatabaseHelper.EjecutarConsulta(sql, parametros);

            if (dt.Rows.Count == 0) return null;

            return MapearUsuario(dt.Rows[0]);
        }

        // ── Obtener todos los usuarios de un padrón ───
        public List<Usuario> ObtenerPorPadron(int idPadron)
        {
            string sql = @"SELECT * FROM Usuarios
                           WHERE IdPadron = @IdPadron AND Activo = 1
                           ORDER BY Apellido, Nombre";
            var parametros = new[]
            {
                new SqlParameter("@IdPadron", idPadron)
            };

            DataTable dt = DatabaseHelper.EjecutarConsulta(sql, parametros);
            var lista = new List<Usuario>();

            foreach (DataRow row in dt.Rows)
                lista.Add(MapearUsuario(row));

            return lista;
        }

        // ── Insertar usuario nuevo ────────────────────
        public bool Insertar(Usuario u, string passwordHash)
        {
            string sql = @"INSERT INTO Usuarios
                           (IdPadron, Matricula, Nombre, Apellido,
                            Curso, Seccion, Email, PasswordHash, Rol)
                           VALUES
                           (@IdPadron, @Matricula, @Nombre, @Apellido,
                            @Curso, @Seccion, @Email, @PasswordHash, @Rol)";

            var parametros = new[]
            {
                new SqlParameter("@IdPadron",     u.IdPadron ?? (object)DBNull.Value),
                new SqlParameter("@Matricula",    u.Matricula),
                new SqlParameter("@Nombre",       u.Nombre),
                new SqlParameter("@Apellido",     u.Apellido),
                new SqlParameter("@Curso",        u.Curso),
                new SqlParameter("@Seccion",      u.Seccion),
                new SqlParameter("@Email",        u.Email    ?? (object)DBNull.Value),
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@Rol",          (int)u.Rol)
            };

            return DatabaseHelper.EjecutarComando(sql, parametros) > 0;
        }

        // ── Actualizar datos del usuario ──────────────
        public bool Actualizar(Usuario u)
        {
            string sql = @"UPDATE Usuarios SET
                            Nombre    = @Nombre,
                            Apellido  = @Apellido,
                            Curso     = @Curso,
                            Seccion   = @Seccion,
                            Email     = @Email,
                            Rol       = @Rol
                           WHERE IdUsuario = @IdUsuario";

            var parametros = new[]
            {
                new SqlParameter("@Nombre",     u.Nombre),
                new SqlParameter("@Apellido",   u.Apellido),
                new SqlParameter("@Curso",      u.Curso),
                new SqlParameter("@Seccion",    u.Seccion),
                new SqlParameter("@Email",      u.Email ?? (object)DBNull.Value),
                new SqlParameter("@Rol",        (int)u.Rol),
                new SqlParameter("@IdUsuario",  u.IdUsuario)
            };

            return DatabaseHelper.EjecutarComando(sql, parametros) > 0;
        }

        // ── Dar de baja (borrado lógico) ──────────────
        public bool Desactivar(int idUsuario)
        {
            string sql = "UPDATE Usuarios SET Activo = 0 WHERE IdUsuario = @IdUsuario";
            var parametros = new[]
            {
                new SqlParameter("@IdUsuario", idUsuario)
            };
            return DatabaseHelper.EjecutarComando(sql, parametros) > 0;
        }

        // ── Verificar si matrícula ya existe ──────────
        public bool MatriculaExiste(string matricula)
        {
            string sql = "SELECT COUNT(*) FROM Usuarios WHERE Matricula = @Matricula";
            var parametros = new[]
            {
                new SqlParameter("@Matricula", matricula)
            };
            object resultado = DatabaseHelper.EjecutarEscalar(sql, parametros);
            return Convert.ToInt32(resultado) > 0;
        }

        // ── Mapear DataRow → objeto Usuario ──────────
        private Usuario MapearUsuario(DataRow row)
        {
            return new Usuario
            {
                IdUsuario = Convert.ToInt32(row["IdUsuario"]),
                Matricula = row["Matricula"].ToString(),
                Nombre = row["Nombre"].ToString(),
                Apellido = row["Apellido"].ToString(),
                Curso = row["Curso"].ToString(),
                Seccion = row["Seccion"].ToString(),
                Email = row["Email"] == DBNull.Value ? "" : row["Email"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                Rol = (RolUsuario)Convert.ToInt32(row["Rol"]),
                YaVoto = Convert.ToBoolean(row["YaVoto"]),
                Activo = Convert.ToBoolean(row["Activo"]),
                FechaRegistro = Convert.ToDateTime(row["FechaRegistro"])
            };
        }
    }
}
