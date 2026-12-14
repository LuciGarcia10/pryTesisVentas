using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTesisVentas
{
    public partial class FrmPedidoWhatsApp : Form
    {

        private readonly string _nombreProveedor;
        private readonly string _telefonoProveedor;
        private readonly string _productoInicial;
        private readonly DataTable dtProductos = new DataTable();

        public FrmPedidoWhatsApp(string nombreProveedor, string telefonoProveedor, string productoInicial = "")
        {
            InitializeComponent();
            _nombreProveedor = nombreProveedor;
            _telefonoProveedor = telefonoProveedor;
            _productoInicial = productoInicial;
        }

        public int IdProveedor { get; set; }

        public FrmPedidoWhatsApp(int idProveedor, string nombreProveedor, string telefonoProveedor, string productoInicial = "")
            : this(nombreProveedor, telefonoProveedor, productoInicial)
        {
            this.IdProveedor = idProveedor;
        }

        private void FrmPedidoWhatsApp_Load(object sender, EventArgs e)
        {
            lblNombreProducto.Text = $"Proveedor {_nombreProveedor}";
            ConfigurarTabla();
            CargarProductosDesdeBase();

            // Si ya eligió un producto en frmNuevoPedido, lo dejamos preseleccionado
            if (!string.IsNullOrWhiteSpace(_productoInicial))
            {
                int indice = cmbProductos.FindStringExact(_productoInicial);
                if (indice != -1)
                {
                    cmbProductos.SelectedIndex = indice;
                }
            }
        }

        private void ConfigurarTabla()
        {
            dgvDetallePedido.AllowUserToAddRows = false;
            dgvDetallePedido.ReadOnly = true;
            dgvDetallePedido.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetallePedido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvDetallePedido.Columns.Count == 0)
            {
                dgvDetallePedido.Columns.Add("Cantidad", "Cantidad");
                dgvDetallePedido.Columns.Add("Producto", "Producto");
            }
        }

        private void CargarProductosDesdeBase()
        {
            string cadenaConexion = clsConsultas.cadena;

            string query = this.IdProveedor > 0
                ? @"
                    SELECT DISTINCT p.IdProducto, p.Nombre
                    FROM dbo.Productos p
                    INNER JOIN dbo.ProveedorProducto pp ON p.IdProducto = pp.IdProducto
                    WHERE pp.IdProveedor = @IdProveedor
                    ORDER BY p.Nombre ASC"
                : @"
                    SELECT IdProducto, Nombre
                    FROM dbo.Productos
                    ORDER BY Nombre ASC";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        if (this.IdProveedor > 0)
                        {
                            cmd.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = this.IdProveedor;
                        }

                        SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                        dtProductos.Clear();
                        adaptador.Fill(dtProductos);
                    }

                    cmbProductos.DisplayMember = "Nombre";
                    cmbProductos.ValueMember = "IdProducto";
                    cmbProductos.DataSource = dtProductos;

                    cmbProductos.SelectedIndex = -1;
                    cmbProductos.Text = dtProductos.Rows.Count > 0
                        ? "Elegir Producto..."
                        : "Sin productos asignados";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los productos: " + ex.Message,
                        "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string producto = cmbProductos.Text.Trim();
            int cantidad = (int)numCantidad.Value;

            if (string.IsNullOrWhiteSpace(producto) || cmbProductos.SelectedIndex == -1 || cmbProductos.SelectedValue == null)
            {
                MessageBox.Show("Seleccioná un producto de la lista.", "DigitalFarma",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cantidad <= 0)
            {
                MessageBox.Show("Ingresá una cantidad mayor a 0.", "DigitalFarma",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idProducto = Convert.ToInt32(cmbProductos.SelectedValue);

            foreach (DataGridViewRow fila in dgvDetallePedido.Rows)
            {
                if (string.Equals(fila.Cells["Producto"].Value?.ToString(), producto, StringComparison.OrdinalIgnoreCase))
                {
                    int cantidadActual = Convert.ToInt32(fila.Cells["Cantidad"].Value);
                    fila.Cells["Cantidad"].Value = cantidadActual + cantidad;
                    if (fila.Tag == null) fila.Tag = idProducto;
                    LimpiarSeleccionActual();
                    return;
                }
            }

            int indiceNuevaFila = dgvDetallePedido.Rows.Add(cantidad, producto);
            dgvDetallePedido.Rows[indiceNuevaFila].Tag = idProducto;
            LimpiarSeleccionActual();
        }

        private void LimpiarSeleccionActual()
        {
            cmbProductos.SelectedIndex = -1;
            cmbProductos.Text = "Elegir Producto...";
            numCantidad.Value = 0;
        }

        private void dgvDetallePedido_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string producto = dgvDetallePedido.Rows[e.RowIndex].Cells["Producto"].Value?.ToString() ?? "";
            DialogResult rta = MessageBox.Show(
                $"¿Querés quitar '{producto}' de la lista del pedido?",
                "Quitar producto",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rta == DialogResult.Yes)
            {
                dgvDetallePedido.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void btnEnviarWpp_Click(object sender, EventArgs e)
        {
            var itemsPedido = new List<string>();
            var detalles = new List<(int IdProducto, int Cantidad)>();

            foreach (DataGridViewRow fila in dgvDetallePedido.Rows)
            {
                int cant = Convert.ToInt32(fila.Cells["Cantidad"].Value ?? 0);
                string prod = fila.Cells["Producto"].Value?.ToString()?.Trim() ?? "";

                if (!string.IsNullOrWhiteSpace(prod) && cant > 0 && fila.Tag != null)
                {
                    int idProd = Convert.ToInt32(fila.Tag);
                    itemsPedido.Add($"• {cant} x {prod}");
                    detalles.Add((idProd, cant));
                }
            }

            if (itemsPedido.Count == 0 || detalles.Count == 0)
            {
                MessageBox.Show("Agregá al menos un producto válido a la tabla antes de enviar el pedido.",
                    "DigitalFarma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string telefonoLimpio = new string((_telefonoProveedor ?? "").Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(telefonoLimpio))
            {
                MessageBox.Show($"El proveedor {_nombreProveedor} no tiene un teléfono de WhatsApp válido configurado.",
                    "DigitalFarma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!GuardarPedidoWhatsAppEnBD(detalles))
            {
                return;
            }

            string mensaje = $"Hola les escribimos desde *DigitalFarma* para solicitar el siguiente pedido:\n\n" +
                             string.Join("\n", itemsPedido) +
                             "\n\nAgradecemos nos confirmen disponibilidad y plazos de entrega. Muchas gracias.";

            string urlWhatsApp = $"https://api.whatsapp.com/send?phone={telefonoLimpio}&text={Uri.EscapeDataString(mensaje)}";

            Process.Start(new ProcessStartInfo
            {
                FileName = urlWhatsApp,
                UseShellExecute = true
            });

            MessageBox.Show(
                $"Pedido registrado y mensaje de WhatsApp abierto para el Proveedor {_nombreProveedor}.",
                "DigitalFarma",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool GuardarPedidoWhatsAppEnBD(List<(int IdProducto, int Cantidad)> detalles)
        {
            using (SqlConnection conexion = new SqlConnection(clsConsultas.cadena))
            {
                conexion.Open();
                using (SqlTransaction tx = conexion.BeginTransaction())
                {
                    try
                    {
                        // Calculamos precios y subtotales en memoria para obtener el Total del pedido
                        var lineasCalculadas = new List<(int IdProducto, int Cantidad, decimal PrecioCosto, decimal Subtotal)>();
                        decimal totalPedido = 0m;

                        foreach (var item in detalles)
                        {
                            decimal precioCosto = ObtenerPrecioCostoProducto(conexion, tx, item.IdProducto);
                            decimal subtotal = precioCosto * item.Cantidad;
                            totalPedido += subtotal;
                            lineasCalculadas.Add((item.IdProducto, item.Cantidad, precioCosto, subtotal));
                        }

                        string insertPedido = @"
                    INSERT INTO dbo.Pedidos (FechaPedido, FechaRecibido, Total, IdProveedor, IdEstado, DireccionEntrega)
                    VALUES (@FechaPedido, NULL, @Total, @IdProveedor, @IdEstado, NULL);
                    SELECT CAST(SCOPE_IDENTITY() AS int);";

                        int nuevoIdPedido;
                        using (SqlCommand cmdPedido = new SqlCommand(insertPedido, conexion, tx))
                        {
                            cmdPedido.Parameters.Add("@FechaPedido", SqlDbType.DateTime).Value = DateTime.Now;
                            cmdPedido.Parameters.Add("@Total", SqlDbType.Decimal).Value = totalPedido;
                            cmdPedido.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = this.IdProveedor;
                            cmdPedido.Parameters.Add("@IdEstado", SqlDbType.Int).Value = 1; // Pendiente

                            nuevoIdPedido = Convert.ToInt32(cmdPedido.ExecuteScalar());
                        }

                        bool esIdentity = EsColumnaIdentity(conexion, tx, "DetallePedido", "IdDetallePedido");
                        int siguienteIdDetalle = esIdentity ? 0 : ObtenerSiguienteIdDetalle(conexion, tx);

                        foreach (var linea in lineasCalculadas)
                        {
                            if (esIdentity)
                            {
                                string insertDetalleIdentity = @"
                            INSERT INTO dbo.DetallePedido (IdPedido, IdProducto, Cantidad, PrecioCosto)
                            VALUES (@IdPedido, @IdProducto, @Cantidad, @PrecioCosto);";

                                using (SqlCommand cmdDet = new SqlCommand(insertDetalleIdentity, conexion, tx))
                                {
                                    cmdDet.Parameters.Add("@IdPedido", SqlDbType.Int).Value = nuevoIdPedido;
                                    cmdDet.Parameters.Add("@IdProducto", SqlDbType.Int).Value = linea.IdProducto;
                                    cmdDet.Parameters.Add("@Cantidad", SqlDbType.Int).Value = linea.Cantidad;
                                    cmdDet.Parameters.Add("@PrecioCosto", SqlDbType.Decimal).Value = linea.PrecioCosto;
                                    cmdDet.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string insertDetalleManual = @"
                            INSERT INTO dbo.DetallePedido (IdDetallePedido, IdPedido, IdProducto, Cantidad, PrecioCosto)
                            VALUES (@IdDetallePedido, @IdPedido, @IdProducto, @Cantidad, @PrecioCosto);";

                                using (SqlCommand cmdDet = new SqlCommand(insertDetalleManual, conexion, tx))
                                {
                                    cmdDet.Parameters.Add("@IdDetallePedido", SqlDbType.Int).Value = siguienteIdDetalle++;
                                    cmdDet.Parameters.Add("@IdPedido", SqlDbType.Int).Value = nuevoIdPedido;
                                    cmdDet.Parameters.Add("@IdProducto", SqlDbType.Int).Value = linea.IdProducto;
                                    cmdDet.Parameters.Add("@Cantidad", SqlDbType.Int).Value = linea.Cantidad;
                                    cmdDet.Parameters.Add("@PrecioCosto", SqlDbType.Decimal).Value = linea.PrecioCosto;
                                    cmdDet.ExecuteNonQuery();
                                }
                            }
                        }

                        tx.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        MessageBox.Show("No se pudo guardar el pedido en la base de datos: " + ex.Message,
                            "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
        }

        private decimal ObtenerPrecioCostoProducto(SqlConnection conexion, SqlTransaction tx, int idProducto)
        {
            string queryProd = "SELECT PrecioVenta FROM dbo.Productos WHERE IdProducto = @IdProducto;";
            using (SqlCommand cmd = new SqlCommand(queryProd, conexion, tx))
            {
                cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = idProducto;
                object res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                {
                    return Convert.ToDecimal(res);
                }
            }

            return 0m;
        }

        private bool EsColumnaIdentity(SqlConnection conexion, SqlTransaction tx, string tabla, string columna)
        {
            string query = "SELECT COLUMNPROPERTY(OBJECT_ID(@Tabla), @Columna, 'IsIdentity');";
            using (SqlCommand cmd = new SqlCommand(query, conexion, tx))
            {
                cmd.Parameters.Add("@Tabla", SqlDbType.NVarChar).Value = "dbo." + tabla;
                cmd.Parameters.Add("@Columna", SqlDbType.NVarChar).Value = columna;
                object res = cmd.ExecuteScalar();
                return res != null && res != DBNull.Value && Convert.ToInt32(res) == 1;
            }
        }

        private int ObtenerSiguienteIdDetalle(SqlConnection conexion, SqlTransaction tx)
        {
            string query = "SELECT ISNULL(MAX(IdDetallePedido), -1) + 1 FROM dbo.DetallePedido;";
            using (SqlCommand cmd = new SqlCommand(query, conexion, tx))
            {
                object res = cmd.ExecuteScalar();
                return (res != null && res != DBNull.Value) ? Convert.ToInt32(res) : 0;
            }
        }



        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
