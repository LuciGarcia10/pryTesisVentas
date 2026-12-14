using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryTesisVentas
{
    public static class ClsAuditoria
    {
        public static void Registrar(
        string connectionString,
        string modulo,
        string accion,
        string entidad = null,
        string idRegistro = null,
        string valorAnterior = null,
        string valorNuevo = null,
        string detalle = null)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(connectionString));

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                Registrar(conn, null, modulo, accion, entidad, idRegistro, valorAnterior, valorNuevo, detalle);
            }
        }

        public static void Registrar(
            SqlConnection conn,
            SqlTransaction tx,
            string modulo,
            string accion,
            string entidad = null,
            string idRegistro = null,
            string valorAnterior = null,
            string valorNuevo = null,
            string detalle = null)
        {
            if (conn == null)
                throw new ArgumentNullException(nameof(conn));

            const string sql = @"
            INSERT INTO dbo.Auditoria
                (IdUsuario, NombreUsuario, Modulo, Accion, Entidad, IdRegistro, ValorAnterior, ValorNuevo, Detalle)
            VALUES
                (@IdUsuario, @NombreUsuario, @Modulo, @Accion, @Entidad, @IdRegistro, @ValorAnterior, @ValorNuevo, @Detalle);";

            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value =
                    (object)ClsSesionActual.IdUsuario ?? DBNull.Value;

                cmd.Parameters.Add("@NombreUsuario", SqlDbType.VarChar, 100).Value =
                    string.IsNullOrWhiteSpace(ClsSesionActual.NombreUsuario) ? "Invitado" : ClsSesionActual.NombreUsuario;

                cmd.Parameters.Add("@Modulo", SqlDbType.VarChar, 50).Value = modulo;
                cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 50).Value = accion;

                cmd.Parameters.Add("@Entidad", SqlDbType.VarChar, 50).Value =
                    (object)entidad ?? DBNull.Value;

                cmd.Parameters.Add("@IdRegistro", SqlDbType.VarChar, 50).Value =
                    (object)idRegistro ?? DBNull.Value;

                cmd.Parameters.Add("@ValorAnterior", SqlDbType.NVarChar, -1).Value =
                    (object)valorAnterior ?? DBNull.Value;

                cmd.Parameters.Add("@ValorNuevo", SqlDbType.NVarChar, -1).Value =
                    (object)valorNuevo ?? DBNull.Value;

                cmd.Parameters.Add("@Detalle", SqlDbType.NVarChar, 500).Value =
                    (object)detalle ?? DBNull.Value;

                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable ObtenerAuditorias(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(connectionString));

            const string sql = @"
        SELECT
            IdAuditoria,
            FechaHora,
            IdUsuario,
            NombreUsuario,
            Modulo,
            Accion,
            Entidad,
            IdRegistro,
            ValorAnterior,
            ValorNuevo,
            Detalle
        FROM dbo.Auditoria
        ORDER BY FechaHora DESC, IdAuditoria DESC;";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                var dt = new DataTable();
                conn.Open();
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
                return dt;
            }
        }
    }
}
