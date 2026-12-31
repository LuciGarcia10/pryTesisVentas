using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;

namespace pryTesisVentas
{
    public partial class frmVentas : Form
    {
        // Lista en memoria con los datos cargados desde la base de datos
        private List<Producto> listaProductos = new List<Producto>();

        // CADENA DE CONEXION ACTIVADA
        private readonly string cadenaConexion = clsConsultas.cadena;

        public frmVentas()
        {
            InitializeComponent();
        }

        private void btnInicio_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmInicio());
        private void btnVentas_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmVentas());
        private void btnPedidos_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmPedidos());
        private void btnProductos_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmProductos());
        private void btnClientes_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmCuentasCorrientes());
        private void btnAyuda_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmAyuda());
        private void btnEstadisticas_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmEstadisticas());

        private void frmVentas_Load(object sender, EventArgs e)
        {
            ClsNavegacion.AplicarPermisosMenu(pnlEstadisticas, pnlAuditoria);
            dgvVentas.AutoGenerateColumns = false;
            ConfigurarColumnasGrilla();
            CargarDatosDesdeBD();
            frmVentas_Resize(sender, e);
            pnlEstadisticas.Visible = (frmIngresar.RolSesion == "Administrador");

            using (var original = Properties.Resources.Ventas)
            {
                int lado = 24;
                var bmp = new Bitmap(lado, lado);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    float escala = Math.Min((float)lado / original.Width, (float)lado / original.Height);
                    float w = original.Width * escala, h = original.Height * escala;
                    g.DrawImage(original, (lado - w) / 2, (lado - h) / 2, w, h);
                }
                btnVentas.Image = bmp;
            }
            btnVentas.ImageAlign = ContentAlignment.MiddleLeft;
            btnVentas.TextImageRelation = TextImageRelation.Overlay;
            btnVentas.Padding = new Padding(0, 0, 0, 0);
        }

        private void ConfigurarColumnasGrilla()
        {
            // ESTILIZACION

            // Bordes y estructura general
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.BorderStyle = BorderStyle.None;
            dgvVentas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVentas.GridColor = Color.FromArgb(240, 240, 240);
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.AllowUserToAddRows = false;

            // Encabezados
            dgvVentas.EnableHeadersVisualStyles = false;
            dgvVentas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(110, 110, 110);
            dgvVentas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvVentas.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvVentas.ColumnHeadersHeight = 40;

            // Filas y selección
            dgvVentas.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvVentas.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvVentas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 250, 245);
            dgvVentas.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvVentas.DefaultCellStyle.Padding = new Padding(10);
            dgvVentas.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvVentas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Dimensiones
            dgvVentas.RowTemplate.Height = 50;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    

        private void CargarDatosDesdeBD()
        {
            var ventasPorProducto = new Dictionary<int, int>();
            listaProductos.Clear();

            const string queryVentas = @"
             SELECT IdProducto, ISNULL(SUM(Cantidad), 0) AS TotalVendido
             FROM dbo.DetalleVenta
             GROUP BY IdProducto;";

            const string queryProductos = @"
               SELECT p.IdProducto,
               p.Nombre,
               p.StockActual,
               p.PrecioVenta,
               p.FechaVencimiento,
               ISNULL(c.Nombre, 'Sin Categoría') AS NombreCategoria
               FROM dbo.Productos p
               LEFT JOIN dbo.Categorias c ON p.IdCategoria = c.IdCategoria;";

            using (var cn = new SqlConnection(cadenaConexion))
            {
                try
                {
                    cn.Open();

                    using (var cmdVentas = new SqlCommand(queryVentas, cn))
                    using (var rdVentas = cmdVentas.ExecuteReader())
                    {
                        while (rdVentas.Read())
                        {
                            int idProd = Convert.ToInt32(rdVentas["IdProducto"]);
                            int totalVendido = Convert.ToInt32(rdVentas["TotalVendido"]);
                            ventasPorProducto[idProd] = totalVendido;
                        }
                    }

                    using (var cmdProd = new SqlCommand(queryProductos, cn))
                    using (var lector = cmdProd.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            listaProductos.Add(new Producto
                            {
                                Id = Convert.ToInt32(lector["IdProducto"]),
                                Nombre = lector["Nombre"].ToString(),
                                Cantidad = Convert.ToInt32(lector["StockActual"]),
                                Precio = Convert.ToDecimal(lector["PrecioVenta"]),
                                Categoria = lector["NombreCategoria"].ToString(),
                                FechaVencimiento = lector["FechaVencimiento"] != DBNull.Value
                                    ? Convert.ToDateTime(lector["FechaVencimiento"])
                                    : DateTime.MinValue
                            });
                        }
                    }

                    MostrarEnGrilla(listaProductos, ventasPorProducto);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar con la base de datos: " + ex.Message,
                                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Dibuja cualquier subconjunto de productos respetando el formato visual
        public void MostrarEnGrilla(List<Producto> lista, Dictionary<int, int> ventasPorProducto = null)
        {
            dgvVentas.Rows.Clear();

            foreach (var prod in lista)
            {
                int n = dgvVentas.Rows.Add();
                dgvVentas.Rows[n].Tag = prod.Id;

                string fechaVto = prod.FechaVencimiento != DateTime.MinValue
                    ? $" • Vto: {prod.FechaVencimiento:dd/MM/yyyy}"
                    : "";
                string subtitulo = $"{prod.Categoria}{fechaVto}";

                dgvVentas.Rows[n].Cells["colProducto"].Value = $"{prod.Nombre}\n{subtitulo}";
                dgvVentas.Rows[n].Cells["colStock"].Value = $"{prod.Cantidad} en stock";
                dgvVentas.Rows[n].Cells["colPrecio"].Value = $"$ {prod.Precio:N2}";

                int ventas = (ventasPorProducto != null && ventasPorProducto.TryGetValue(prod.Id, out int v)) ? v : 0;
                dgvVentas.Rows[n].Cells["colVentas"].Value = ventas;
            }
        }

        //Metodo auxiliar para actualizar la grilla 
        public void ActualizarGrilla(List<Producto> lista)
        {
            listaProductos = lista ?? new List<Producto>();
            MostrarEnGrilla(listaProductos);
        }

        
        private void FiltrarBusquedaRapida(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                MostrarEnGrilla(listaProductos);
                return;
            }

            string busqueda = texto.Trim().ToLower();

            var filtrados = listaProductos
                .Where(x => x.Nombre != null && x.Nombre.ToLower().Contains(busqueda))
                .ToList();

            MostrarEnGrilla(filtrados);
        }

        private void AbrirFiltro()
        {
            using (frmFiltroVentas ventanaFiltro = new frmFiltroVentas())
            {
                ventanaFiltro.listaParaFiltrar = this.listaProductos;
                ventanaFiltro.StartPosition = FormStartPosition.CenterParent;
                ventanaFiltro.ShowDialog(this);
            }
        }

        private void cmbFiltrar_MouseClick(object sender, MouseEventArgs e)
        {
        }

        
        private void txtBuscador_TextChanged(object sender, EventArgs e)
        {
            lblBuscador.Visible = string.IsNullOrEmpty(txtBuscador.Text);
            FiltrarBusquedaRapida(txtBuscador.Text);
        }

        private void lblBuscador_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregarProductos_Click(object sender, EventArgs e)
        {
            using (frmAñadirVenta frm = new frmAñadirVenta())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    bool guardada = RegistrarVentaEnBD(
                        frm.ComprasConfirmadas,
                        frm.IdClienteSeleccionado,
                        frm.TieneCuentaCorriente);

                    if (!guardada)
                        return;

                    CargarDatosDesdeBD();
                    // Se quitó SumarVentasEnGrilla(frm.ComprasConfirmadas); para evitar sumar dos veces

                    MessageBox.Show("Venta registrada con éxito.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }    

       
        private bool RegistrarVentaEnBD(List<ItemCompra> compras,int? idCliente,bool tieneCuentaCorriente)
        {
            if (compras == null || compras.Count == 0)
                return false;

            decimal totalVenta = compras.Sum(x => x.PrecioTotal);
            DateTime ahora = DateTime.Now;
            string nroComprobante = $"V-{ahora:yyyyMMddHHmmss}";

            int idFormaPago = tieneCuentaCorriente ? 2 : 1; // 1 = Efectivo, 2 = Cuenta Corriente
            int idUsuario = ObtenerIdUsuarioActual();

            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idClienteFinal = ResolverIdClienteVenta(cn, tx, idCliente, tieneCuentaCorriente);

                        int idVenta;
                        using (var cmdVenta = new SqlCommand(@"
                    INSERT INTO dbo.Ventas
                        (FechaHora, Total, IdCliente, IdFormaPago, IdUsuario, NroComprobante, FechaVenta)
                    VALUES
                        (@FechaHora, @Total, @IdCliente, @IdFormaPago, @IdUsuario, @NroComprobante, @FechaVenta);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
                        {
                            cmdVenta.Parameters.Add("@FechaHora", SqlDbType.DateTime).Value = ahora;
                            AgregarDecimal(cmdVenta, "@Total", totalVenta);
                            cmdVenta.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idClienteFinal;
                            cmdVenta.Parameters.Add("@IdFormaPago", SqlDbType.Int).Value = idFormaPago;
                            cmdVenta.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                            cmdVenta.Parameters.Add("@NroComprobante", SqlDbType.VarChar, 50).Value = nroComprobante;
                            cmdVenta.Parameters.Add("@FechaVenta", SqlDbType.Date).Value = ahora.Date;

                            idVenta = Convert.ToInt32(cmdVenta.ExecuteScalar());
                        }

                        foreach (var item in compras)
                        {
                            using (var cmdDetalle = new SqlCommand(@"
                                INSERT INTO dbo.DetalleVenta
                                (IdVenta, IdProducto, Cantidad, PrecioUnitario)
                                VALUES
                                (@IdVenta, @IdProducto, @Cantidad, @PrecioUnitario);", cn, tx))
                            {
                                cmdDetalle.Parameters.Add("@IdVenta", SqlDbType.Int).Value = idVenta;
                                cmdDetalle.Parameters.Add("@IdProducto", SqlDbType.Int).Value = item.IdProducto;
                                cmdDetalle.Parameters.Add("@Cantidad", SqlDbType.Int).Value = item.Cantidad;
                                AgregarDecimal(cmdDetalle, "@PrecioUnitario", item.PrecioUnitario);
                                cmdDetalle.ExecuteNonQuery();
                            }

                            using (var cmdStock = new SqlCommand(@"
                                UPDATE dbo.Productos
                                SET StockActual = StockActual - @Cantidad
                                WHERE IdProducto = @IdProducto AND StockActual >= @Cantidad;", cn, tx))
                            {
                                cmdStock.Parameters.Add("@IdProducto", SqlDbType.Int).Value = item.IdProducto;
                                cmdStock.Parameters.Add("@Cantidad", SqlDbType.Int).Value = item.Cantidad;

                                if (cmdStock.ExecuteNonQuery() == 0)
                                    throw new InvalidOperationException($"Stock insuficiente para {item.Producto}.");
                            }
                        }

                        if (tieneCuentaCorriente && idCliente.HasValue)
                        {
                            using (var cmdCliente = new SqlCommand(@"
                        UPDATE dbo.Clientes
                        SET Saldo = ISNULL(Saldo, 0) + @Monto,
                            Estado = CASE WHEN ISNULL(Saldo, 0) + @Monto > 0 THEN 'Pendiente' ELSE 'Abonado' END
                        WHERE IdCliente = @IdCliente;", cn, tx))
                            {
                                cmdCliente.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente.Value;
                                AgregarDecimal(cmdCliente, "@Monto", totalVenta);
                                cmdCliente.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        MessageBox.Show($"No se pudo registrar la venta: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
        }

        private int ResolverIdClienteVenta(SqlConnection cn, SqlTransaction tx, int? idCliente, bool tieneCuentaCorriente)
        {
            if (tieneCuentaCorriente && idCliente.HasValue)
                return idCliente.Value;

            int? idConsumidorFinal = ObtenerIdClienteConsumidorFinal(cn, tx);
            if (!idConsumidorFinal.HasValue)
                throw new InvalidOperationException("No se encontró el cliente 'Consumidor Final' en dbo.Clientes.");

            return idConsumidorFinal.Value;
        }
        private int? ObtenerIdClienteConsumidorFinal(SqlConnection cn, SqlTransaction tx)
        {
            using (var cmd = new SqlCommand(@"
             SELECT TOP 1 IdCliente
             FROM dbo.Clientes
             WHERE LTRIM(RTRIM(Nombre)) LIKE 'Consumidor Final%'
             ORDER BY IdCliente ASC;", cn, tx))
            {
                object res = cmd.ExecuteScalar();
                return (res != null && res != DBNull.Value) ? Convert.ToInt32(res) : (int?)null;
            }
        }

        private static SqlParameter AgregarDecimal(SqlCommand cmd, string nombre, decimal valor)
        {
            var p = cmd.Parameters.Add(nombre, SqlDbType.Decimal);
            p.Precision = 18;
            p.Scale = 2;
            p.Value = valor;
            return p;
        }
        private int ObtenerIdUsuarioActual()
        {
            if (ClsSesionActual.IdUsuario.HasValue && ClsSesionActual.IdUsuario.Value > 0)
                return ClsSesionActual.IdUsuario.Value;

            return frmIngresar.IdUsuarioSesion > 0 ? frmIngresar.IdUsuarioSesion : 1;
        }
        
       
        private void cmbFiltrar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltrar.SelectedItem == null) return;

            string categoriaSeleccionada = cmbFiltrar.SelectedItem.ToString().Trim();

            // Si selecciono la opción por defecto o "Todas", mostramos toda la lista
            if (cmbFiltrar.SelectedIndex == 0 || categoriaSeleccionada.Equals("Todas", StringComparison.OrdinalIgnoreCase))
            {
                MostrarEnGrilla(listaProductos);
                return;
            }

            // Filtrar con Trim() para evitar errores con espacios en blanco de SQL
            var filtrados = listaProductos
                .Where(p => !string.IsNullOrEmpty(p.Categoria) &&
                            p.Categoria.Trim().Equals(categoriaSeleccionada, StringComparison.OrdinalIgnoreCase))
                .ToList();

            MostrarEnGrilla(filtrados);
        }

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmVentas_Resize(object sender, EventArgs e)
        {
            if (pnlUsuario != null && pnlUsuario.Parent != null)
            {
                // Ubica el panel a 20 píxeles del piso de su contenedor padre
                pnlUsuario.Top = pnlUsuario.Parent.ClientSize.Height - pnlUsuario.Height - 20;
            }
        }



        private void cmbFiltrar_DropDown(object sender, EventArgs e)
        {
            SendKeys.Send("{ESC}");
            AbrirFiltro();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (listaProductos != null && listaProductos.Count > 0)
            {
                MostrarEnGrilla(listaProductos);
                cmbFiltrar.Text = "Filtrar";
            }
        }

        private void btnAuditoria_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new FrmAuditorias());
        
    }
}
