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

        // 🌟 CADENA DE CONEXIÓN ACTIVADA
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
            // 🎨 ESTILIZACIÓN IDÉNTICA A CUENTAS CORRIENTES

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
            // Unimos Productos con Categorias mediante IdCategoria para traer el Nombre de la categoría
            string query = @"SELECT p.IdProducto, 
                            p.Nombre, 
                            p.StockActual, 
                            p.PrecioVenta, 
                            p.FechaVencimiento,
                            ISNULL(c.Nombre, 'Sin Categoría') AS NombreCategoria
                     FROM Productos p
                     LEFT JOIN Categorias c ON p.IdCategoria = c.IdCategoria";

            listaProductos.Clear();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            Producto p = new Producto
                            {
                                Id = Convert.ToInt32(lector["IdProducto"]),
                                Nombre = lector["Nombre"].ToString(),
                                Cantidad = Convert.ToInt32(lector["StockActual"]),
                                Precio = Convert.ToDecimal(lector["PrecioVenta"]),
                                Categoria = lector["NombreCategoria"].ToString(),
                                FechaVencimiento = lector["FechaVencimiento"] != DBNull.Value
                                                   ? Convert.ToDateTime(lector["FechaVencimiento"])
                                                   : DateTime.MinValue
                            };

                            listaProductos.Add(p);
                        }
                    }

                    // Renderizar la lista completa en la grilla
                    MostrarEnGrilla(listaProductos);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar con la base de datos: " + ex.Message,
                                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Dibuja cualquier subconjunto de productos respetando el formato visual
        public void MostrarEnGrilla(List<Producto> lista)
        {
            dgvVentas.Rows.Clear();

            foreach (var prod in lista)
            {
                int n = dgvVentas.Rows.Add();

                // 1. Armamos el subtítulo con la Categoría y el Vencimiento (si existe)
                string fechaVto = prod.FechaVencimiento != DateTime.MinValue
                    ? $" • Vto: {prod.FechaVencimiento:dd/MM/yyyy}"
                    : "";
                string subtitulo = $"{prod.Categoria}{fechaVto}";

                // 2. Colocamos en 'colProducto' el Nombre arriba y el subtítulo abajo con \n
                dgvVentas.Rows[n].Cells["colProducto"].Value = $"{prod.Nombre}\n{subtitulo}";

                // 3. Demás columnas de la grilla
                dgvVentas.Rows[n].Cells["colStock"].Value = $"{prod.Cantidad} en stock";
                dgvVentas.Rows[n].Cells["colPrecio"].Value = $"$ {prod.Precio:N2}";
                dgvVentas.Rows[n].Cells["colVentas"].Value = "0";
            }
        }

        // 3. Método auxiliar para refrescar la grilla de forma limpia
        public void ActualizarGrilla(List<Producto> lista)
        {
            dgvVentas.DataSource = null; // Limpia el origen anterior para forzar el refresco
            dgvVentas.DataSource = lista; // Asigna la nueva lista ordenada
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
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarDatosDesdeBD();
                    SumarVentasEnGrilla(frm.ComprasConfirmadas);
                }
            }
        }

        private void SumarVentasEnGrilla(List<ItemCompra> compras)
        {
            if (compras == null || compras.Count == 0)
                return;

            bool huboCambios = false;

            foreach (var compra in compras)
            {
                foreach (DataGridViewRow fila in dgvVentas.Rows)
                {
                    if (fila.IsNewRow) continue;

                    string nombreFila = ObtenerValorCelda(fila, "Productos", "nombreProd")?.ToString();
                    if (!string.Equals(nombreFila?.Trim(), compra.Producto?.Trim(), StringComparison.OrdinalIgnoreCase))
                        continue;

                    // Sumar en Ventas (ventasTotales)
                    var celdaVentas = ObtenerCelda(fila, "Ventas", "ventasTotales");
                    if (celdaVentas != null)
                    {
                        int ventasActuales = celdaVentas.Value == null || celdaVentas.Value == DBNull.Value
                            ? 0
                            : Convert.ToInt32(celdaVentas.Value);

                        celdaVentas.Value = ventasActuales + compra.Cantidad;
                        huboCambios = true;
                    }

                    // descontar Stock (stockActual) en la grilla si la BD aún no lo restó
                    var celdaStock = ObtenerCelda(fila, "Stock", "stockActual");
                    if (celdaStock != null && celdaStock.Value != null && celdaStock.Value != DBNull.Value)
                    {
                        int stockActual = Convert.ToInt32(celdaStock.Value);
                        celdaStock.Value = Math.Max(0, stockActual - compra.Cantidad);
                        huboCambios = true;
                    }

                    break;
                }
            }

            if (huboCambios)
            {
                dgvVentas.Refresh();
            }
        }
        private object ObtenerValorCelda(DataGridViewRow fila, string nombreColumna, string dataPropertyName)
        {
            return ObtenerCelda(fila, nombreColumna, dataPropertyName)?.Value;
        }
        private DataGridViewCell ObtenerCelda(DataGridViewRow fila, string nombreColumna, string dataPropertyName)
        {
            if (dgvVentas.Columns.Contains(nombreColumna))
                return fila.Cells[nombreColumna];

            foreach (DataGridViewColumn col in dgvVentas.Columns)
            {
                if (string.Equals(col.DataPropertyName, dataPropertyName, StringComparison.OrdinalIgnoreCase))
                    return fila.Cells[col.Index];
            }

            return null;
        }

        private void cmbFiltrar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltrar.SelectedItem == null) return;

            string categoriaSeleccionada = cmbFiltrar.SelectedItem.ToString().Trim();

            // Si seleccionó la opción por defecto o "Todas", mostramos toda la lista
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
                ActualizarGrilla(listaProductos);
                cmbFiltrar.Text = "Filtrar";
            }
        }

        private void btnAuditoria_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new FrmAuditorias());
        
    }
}
