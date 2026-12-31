using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace pryTesisVentas
{
    public partial class frmVentas : Form
    {
        // Heredados temporalmente para evitar CS0103 si otro form los referencia
        private List<Producto> listaProductos = new List<Producto>();
        private readonly string cadenaConexion = clsConsultas.cadena;

        // Historial real de ventas cargado desde SQL Server
        private List<VentaGrillaItem> listaVentas = new List<VentaGrillaItem>();

        // Fuente reutilizable para el pill de cuenta corriente (evita fugas GDI+)
        private readonly Font fuentePillCliente = new Font("Segoe UI", 9F, FontStyle.Bold);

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
        private void btnAuditoria_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new FrmAuditorias());

        private void frmVentas_Load(object sender, EventArgs e)
        {
            ClsNavegacion.AplicarPermisosMenu(pnlEstadisticas, pnlAuditoria);

            dgvVentas.AutoGenerateColumns = false;
            ConfigurarColumnasGrilla();

            dgvVentas.CellPainting -= dgvVentas_CellPainting;
            dgvVentas.CellPainting += dgvVentas_CellPainting;

            CargarVentasDesdeBD();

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
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.BorderStyle = BorderStyle.None;
            dgvVentas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVentas.GridColor = Color.FromArgb(240, 240, 240);
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.ReadOnly = true;

            dgvVentas.EnableHeadersVisualStyles = false;
            dgvVentas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(110, 110, 110);
            dgvVentas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvVentas.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvVentas.ColumnHeadersHeight = 40;
            dgvVentas.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            dgvVentas.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvVentas.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvVentas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvVentas.DefaultCellStyle.SelectionForeColor = Color.FromArgb(50, 50, 50);
            dgvVentas.DefaultCellStyle.Padding = new Padding(10, 8, 10, 8);
            dgvVentas.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvVentas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvVentas.RowTemplate.Height = 52;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvVentas.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(242, 242, 242);
            dgvVentas.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(110, 110, 110);

            dgvVentas.Sorted -= dgvVentas_Sorted;
            dgvVentas.Sorted += dgvVentas_Sorted;



            int anchoUtil = Math.Max(600, dgvVentas.ClientSize.Width - 2);
            if (dgvVentas.Columns.Contains("colNumeroVenta"))
            {
                dgvVentas.Columns["colNumeroVenta"].Width = 75;
                dgvVentas.Columns["colNumeroVenta"].HeaderCell.Style.BackColor = Color.FromArgb(242, 242, 242);
            }
            if (dgvVentas.Columns.Contains("colPrecioTotal"))
            {
                dgvVentas.Columns["colPrecioTotal"].Width = 135;
                dgvVentas.Columns["colPrecioTotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvVentas.Columns["colPrecioTotal"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvVentas.Columns.Contains("colCliente"))
            {
                dgvVentas.Columns["colCliente"].Width = (int)(anchoUtil * 0.25);
            }
            if (dgvVentas.Columns.Contains("colDetalle"))
            {
                int usados = (dgvVentas.Columns.Contains("colNumeroVenta") ? 75 : 0)
                           + (dgvVentas.Columns.Contains("colPrecioTotal") ? 135 : 0)
                           + (dgvVentas.Columns.Contains("colCliente") ? (int)(anchoUtil * 0.25) : 0);
                dgvVentas.Columns["colDetalle"].Width = Math.Max(220, anchoUtil - usados);
            }
        }

        private void dgvVentas_Sorted(object sender, EventArgs e)
        {
            RecalcularAlturasFilas();
        }

        private void RecalcularAlturasFilas()
        {
            dgvVentas.SuspendLayout();
            foreach (DataGridViewRow fila in dgvVentas.Rows)
            {
                int altoMinimo = 52;
                string detalle = fila.Cells["colDetalle"]?.Value?.ToString() ?? "";
                int anchoDetalle = dgvVentas.Columns.Contains("colDetalle")
                    ? Math.Max(120, dgvVentas.Columns["colDetalle"].Width - 20)
                    : 300;

                Size medido = TextRenderer.MeasureText(
                    detalle,
                    dgvVentas.DefaultCellStyle.Font,
                    new Size(anchoDetalle, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl
                );

                fila.Height = Math.Max(altoMinimo, medido.Height + 20);
            }
            dgvVentas.ResumeLayout();
        }


        private void CargarVentasDesdeBD()
        {
            listaVentas.Clear();

            const string query = @"
                SELECT
                    v.IdVenta,
                    COALESCE(v.FechaVenta, v.FechaHora) AS FechaVenta,
                    v.Total,
                    v.IdCliente,
                    CASE
                        WHEN v.IdCliente IS NOT NULL AND c.IdCliente IS NOT NULL THEN CAST(1 AS BIT)
                        ELSE CAST(0 AS BIT)
                    END AS TieneCuentaCorriente,
                    ISNULL(c.Saldo, 0) AS Saldo,
                    ISNULL(c.Estado, '') AS EstadoCuenta,
                    CASE
                        WHEN v.IdCliente IS NULL OR c.IdCliente IS NULL THEN 'Sin cuenta corriente'
                        ELSE ISNULL(NULLIF(LTRIM(RTRIM(c.Nombre + ' ' + c.Apellido)), ''), 'Sin cuenta corriente')
                    END AS ClienteTexto,
                    ISNULL((
                        SELECT STUFF((
                            SELECT ', ' + CAST(dv.Cantidad AS VARCHAR(10)) + ' x ' + p.Nombre
                            FROM dbo.DetalleVenta dv
                            INNER JOIN dbo.Productos p ON p.IdProducto = dv.IdProducto
                            WHERE dv.IdVenta = v.IdVenta
                            FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '')
                    ), '') AS Detalle
                FROM dbo.Ventas v
                LEFT JOIN dbo.Clientes c ON c.IdCliente = v.IdCliente
                ORDER BY v.IdVenta DESC;";

            using (var conexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    using (var comando = new SqlCommand(query, conexion))
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            listaVentas.Add(new VentaGrillaItem
                            {
                                IdVenta = Convert.ToInt32(lector["IdVenta"]),
                                FechaVenta = lector["FechaVenta"] != DBNull.Value
                                    ? Convert.ToDateTime(lector["FechaVenta"])
                                    : DateTime.MinValue,
                                Total = lector["Total"] != DBNull.Value
                                    ? Convert.ToDecimal(lector["Total"])
                                    : 0m,
                                IdCliente = lector["IdCliente"] != DBNull.Value
                                    ? (int?)Convert.ToInt32(lector["IdCliente"])
                                    : null,
                                TieneCuentaCorriente = lector["TieneCuentaCorriente"] != DBNull.Value
                                    && Convert.ToBoolean(lector["TieneCuentaCorriente"]),
                                Saldo = lector["Saldo"] != DBNull.Value
                                    ? Convert.ToDecimal(lector["Saldo"])
                                    : 0m,
                                EstadoCuenta = lector["EstadoCuenta"] != DBNull.Value
                                    ? lector["EstadoCuenta"].ToString()
                                    : "",
                                ClienteNombre = lector["ClienteTexto"] != DBNull.Value
                                    ? lector["ClienteTexto"].ToString()
                                    : "Sin cuenta corriente",
                                Detalle = lector["Detalle"] != DBNull.Value
                                    ? lector["Detalle"].ToString()
                                    : ""
                            });
                        }
                    }

                    MostrarVentasEnGrilla(listaVentas);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar ventas desde la base de datos: " + ex.Message,
                                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void MostrarVentasEnGrilla(List<VentaGrillaItem> ventas)
        {
            dgvVentas.Rows.Clear();
            if (ventas == null) return;

            foreach (var v in ventas)
            {
                int idx = dgvVentas.Rows.Add();
                DataGridViewRow fila = dgvVentas.Rows[idx];
                fila.Tag = v;

                if (dgvVentas.Columns.Contains("colNumeroVenta"))
                    fila.Cells["colNumeroVenta"].Value = v.IdVenta.ToString("00");
                if (dgvVentas.Columns.Contains("colCliente"))
                    fila.Cells["colCliente"].Value = v.ClienteNombre;
                if (dgvVentas.Columns.Contains("colDetalle"))
                    fila.Cells["colDetalle"].Value = string.IsNullOrWhiteSpace(v.Detalle) ? "Sin detalle" : v.Detalle;
                if (dgvVentas.Columns.Contains("colPrecioTotal"))
                    fila.Cells["colPrecioTotal"].Value = "$ " + v.Total.ToString("N0");
            }
            RecalcularAlturasFilas();
        }

        private void dgvVentas_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (!dgvVentas.Columns.Contains("colCliente")) return;
            if (dgvVentas.Columns[e.ColumnIndex].Name != "colCliente") return;

            var venta = dgvVentas.Rows[e.RowIndex].Tag as VentaGrillaItem;
            if (venta == null) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground);

            string texto = string.IsNullOrWhiteSpace(venta.ClienteNombre)
                ? "Sin cuenta corriente"
                : venta.ClienteNombre.Trim();

            bool esConsumidorFinal = texto.StartsWith("Consumidor Final", StringComparison.OrdinalIgnoreCase);
            if (!venta.TieneCuentaCorriente || esConsumidorFinal)
            {
                var rectPlano = new Rectangle(
                    e.CellBounds.X + 10,
                    e.CellBounds.Y,
                    Math.Max(10, e.CellBounds.Width - 20),
                    e.CellBounds.Height
                );
                TextRenderer.DrawText(
                    e.Graphics, texto, e.CellStyle.Font, rectPlano,
                    Color.FromArgb(130, 135, 140),
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis
                );
                e.Handled = true;
                return;
            }

            Color fondo, borde, textoColor;
            string estado = (venta.EstadoCuenta ?? "").Trim().ToLowerInvariant();

            if (venta.Saldo > 0m || estado.Contains("deud") || estado.Contains("mor"))
            {
                fondo = Color.FromArgb(254, 242, 242);
                borde = Color.FromArgb(248, 113, 113);
                textoColor = Color.FromArgb(153, 27, 27);
            }
            else if (estado.Contains("inact") || estado.Contains("baja") || estado.Contains("suspend"))
            {
                fondo = Color.FromArgb(243, 244, 246);
                borde = Color.FromArgb(156, 163, 175);
                textoColor = Color.FromArgb(75, 85, 99);
            }
            else
            {
                fondo = Color.FromArgb(236, 253, 245);
                borde = Color.FromArgb(52, 211, 153);
                textoColor = Color.FromArgb(6, 95, 70);
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rectPill = new Rectangle(
                e.CellBounds.X + 8, e.CellBounds.Y + 9,
                Math.Max(40, e.CellBounds.Width - 16), Math.Max(20, e.CellBounds.Height - 18)
            );

            using (var path = CrearRectanguloRedondeado(rectPill, 8))
            using (var brushFondo = new SolidBrush(fondo))
            using (var penBorde = new Pen(borde, 1f))
            {
                e.Graphics.FillPath(brushFondo, path);
                e.Graphics.DrawPath(penBorde, path);
            }

            var rectTexto = new Rectangle(rectPill.X + 10, rectPill.Y, Math.Max(10, rectPill.Width - 20), rectPill.Height);
            TextRenderer.DrawText(
                e.Graphics, texto, fuentePillCliente, rectTexto, textoColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis
            );

            e.Handled = true;
        }


        private GraphicsPath CrearRectanguloRedondeado(Rectangle r, int radio)
        {
            int d = radio * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void FiltrarBusquedaRapida(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                MostrarVentasEnGrilla(listaVentas);
                return;
            }

            string q = texto.Trim().ToLowerInvariant();
            var filtrados = listaVentas.Where(v =>
                v.IdVenta.ToString().Contains(q) ||
                (v.ClienteNombre ?? "").ToLowerInvariant().Contains(q) ||
                (v.Detalle ?? "").ToLowerInvariant().Contains(q)
            ).ToList();

            MostrarVentasEnGrilla(filtrados);
        }

        private void txtBuscador_TextChanged(object sender, EventArgs e)
        {
            lblBuscador.Visible = string.IsNullOrEmpty(txtBuscador.Text);
            FiltrarBusquedaRapida(txtBuscador.Text);
        }

        private void lblBuscador_Click(object sender, EventArgs e) => txtBuscador.Focus();

        private void btnAgregarProductos_Click(object sender, EventArgs e)
        {
            using (var frm = new frmAñadirVenta())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    bool guardada = RegistrarVentaEnBD(
                        frm.ComprasConfirmadas,
                        frm.IdClienteSeleccionado,
                        frm.TieneCuentaCorriente
                    );

                    if (guardada)
                        CargarVentasDesdeBD();
                }
            }
        }

        private bool RegistrarVentaEnBD(List<ItemCompra> compras, int? idCliente, bool tieneCuentaCorriente)
        {
            if (compras == null || compras.Count == 0)
                return false;

            decimal totalVenta = compras.Sum(x => x.PrecioTotal);
            DateTime ahora = DateTime.Now;
            string nroComprobante = $"V-{ahora:yyyyMMddHHmmss}";

            int idFormaPago = tieneCuentaCorriente ? 2 : 1;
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
                                INSERT INTO dbo.DetalleVenta (IdVenta, IdProducto, Cantidad, PrecioUnitario)
                                VALUES (@IdVenta, @IdProducto, @Cantidad, @PrecioUnitario);", cn, tx))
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

            string seleccion = cmbFiltrar.SelectedItem.ToString().Trim().ToLowerInvariant();
            if (cmbFiltrar.SelectedIndex == 0 || seleccion == "todas" || seleccion == "filtrar")
            {
                MostrarVentasEnGrilla(listaVentas);
                return;
            }

            IEnumerable<VentaGrillaItem> query = listaVentas;
            if (seleccion.Contains("sin cuenta"))
                query = query.Where(v => !v.TieneCuentaCorriente);
            else if (seleccion.Contains("cuenta corriente") || seleccion.Contains("activa"))
                query = query.Where(v => v.TieneCuentaCorriente);
            else if (seleccion.Contains("deud"))
                query = query.Where(v => v.TieneCuentaCorriente && v.Saldo > 0m);

            MostrarVentasEnGrilla(query.ToList());
        }

        private void pctCerrar_Click(object sender, EventArgs e) => Application.Exit();

        private void frmVentas_Resize(object sender, EventArgs e)
        {
            if (pnlUsuario != null && pnlUsuario.Parent != null)
                pnlUsuario.Top = pnlUsuario.Parent.ClientSize.Height - pnlUsuario.Height - 20;
        }

        private void cmbFiltrar_DropDown(object sender, EventArgs e)
        {
            SendKeys.Send("{ESC}");
            AbrirFiltro();
        }

        private void AbrirFiltro()
        {
            using (var ventanaFiltro = new frmFiltroVentas())
            {
                ventanaFiltro.listaVentasParaFiltrar = this.listaVentas;
                ventanaFiltro.StartPosition = FormStartPosition.CenterParent;
                ventanaFiltro.ShowDialog(this);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscador.Clear();
            MostrarVentasEnGrilla(listaVentas);

            if (cmbFiltrar.Items.Count > 0)
                cmbFiltrar.SelectedIndex = 0;
            else
                cmbFiltrar.Text = "Filtrar";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            fuentePillCliente.Dispose();
            base.OnFormClosed(e);
        }
    }
}
