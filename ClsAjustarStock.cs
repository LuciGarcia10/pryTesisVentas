using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryTesisVentas
{
    public class ClsAjustarStock
    {
        public void AjustarStock(string connectionString, int idProducto, string nombreProducto, int nuevaCantidad, string motivo)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int cantidadAnterior;

                        const string sqlSelect = "SELECT Cantidad FROM dbo.Productos WHERE Id = @Id;";
                        using (var cmdSelect = new SqlCommand(sqlSelect, conn, tx))
                        {
                            cmdSelect.Parameters.Add("@Id", SqlDbType.Int).Value = idProducto;
                            object result = cmdSelect.ExecuteScalar();
                            if (result == null || result == DBNull.Value)
                                throw new InvalidOperationException("No se encontró el producto.");

                            cantidadAnterior = Convert.ToInt32(result);
                        }

                        const string sqlUpdate = "UPDATE dbo.Productos SET Cantidad = @NuevaCantidad WHERE Id = @Id;";
                        using (var cmdUpdate = new SqlCommand(sqlUpdate, conn, tx))
                        {
                            cmdUpdate.Parameters.Add("@NuevaCantidad", SqlDbType.Int).Value = nuevaCantidad;
                            cmdUpdate.Parameters.Add("@Id", SqlDbType.Int).Value = idProducto;
                            cmdUpdate.ExecuteNonQuery();
                        }

                        ClsAuditoria.Registrar(
                            conn,
                            tx,
                            modulo: "Stock",
                            accion: "AJUSTE_STOCK",
                            entidad: "Producto",
                            idRegistro: idProducto.ToString(),
                            valorAnterior: $"Cantidad: {cantidadAnterior}",
                            valorNuevo: $"Cantidad: {nuevaCantidad}",
                            detalle: $"Producto: {nombreProducto} | Motivo: {motivo}"
                        );

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
