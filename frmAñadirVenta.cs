using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTesisVentas
{
    public partial class frmAñadirVenta : Form
    {
        private List<ItemCompra> listaCompras = new List<ItemCompra>();
        private Producto productoSeleccionado;
        public List<ItemCompra> ComprasConfirmadas { get; private set; } = new List<ItemCompra>();
        private readonly string cadenaConexion = ConfigurationManager.ConnectionStrings["CadenaConexion"].ConnectionString;
        public frmAñadirVenta()
        {
            InitializeComponent();
            ConfigurarTabla();
            ConfigurarBuscador();
        }
        private void ConfigurarTabla()
        {
            // Configuramos el DataGridView para que use nuestra lista
            dgvCompras.DataSource = null;
            dgvCompras.AutoGenerateColumns = false;

            dgvCompras.EnableHeadersVisualStyles = false;
            dgvCompras.BackgroundColor = Color.White;
            dgvCompras.GridColor = Color.LightGray;

            dgvCompras.DefaultCellStyle.BackColor = Color.White;
            dgvCompras.DefaultCellStyle.ForeColor = Color.Black;
            dgvCompras.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvCompras.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvCompras.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvCompras.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
        }

        private void ConfigurarBuscador()
        {
            txtBuscar.KeyDown -= txtBuscar_KeyDown;
            txtBuscar.KeyDown += txtBuscar_KeyDown;

            txtBuscar.TextChanged -= txtBuscar_TextChanged;
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            pctBuscar.Cursor = Cursors.Hand;
            pctBuscar.Click -= pctBuscar_Click;
            pctBuscar.Click += pctBuscar_Click;

            lblBuscarArriba.Text = "Buscar";
            lblBuscarArriba.Visible = string.IsNullOrEmpty(txtBuscar.Text);
        }
        private void frmAñadirVenta_Load(object sender, EventArgs e)
        {

        }

        
        private void ActualizarInterfaz()
        {
            //Actualizar dgv
            dgvCompras.DataSource = null;
            dgvCompras.DataSource = listaCompras;

            //Calcular el precio total
            decimal precioTotalGeneral = listaCompras.Sum(item => item.PrecioTotal);

            //Mostrar el total en el txt en pesos
            txtPrecioTotal.Text = precioTotalGeneral.ToString("C2");
            numCantidad.Value = 0;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("¿Está seguro que desea cancelar la venta actual?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close(); // Cierra la ventana actual
            }
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (listaCompras.Count == 0)
            {
                MessageBox.Show("El carrito está vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ComprasConfirmadas = listaCompras
                .Select(item => new ItemCompra
                {
                    IdProducto = item.IdProducto,
                    Producto = item.Producto,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario
                })
                .ToList();

            MessageBox.Show("Venta procesada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            listaCompras.Clear();
            productoSeleccionado = null;
            ActualizarInterfaz();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCompras.CurrentRow != null)
            {
                //Obtener el objeto seleccionado en la fila
                ItemCompra itemSeleccionado = (ItemCompra)dgvCompras.CurrentRow.DataBoundItem;

                //Sacar de la lista
                listaCompras.Remove(itemSeleccionado);

                ActualizarInterfaz();
            }
            else
            {
                MessageBox.Show("Seleccione un producto del carrito para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvCompras_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void lblCerrar_Click(object sender, EventArgs e)
        {
        }

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            // Si la grilla o lista del carrito tiene elementos cargados
            if (dgvCompras.Rows.Count > 0)
            {
                DialogResult confirmacion = MessageBox.Show(
                    "Hay productos en compras. ¿Estás seguro de que deseas salir sin guardar?",
                    "Confirmar salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.No)
                {
                    return; // Cancela el cierre y vuelve a la ventana
                }
            }

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void pctBuscar_Click(object sender, EventArgs e)
        {
            BuscarProducto();
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BuscarProducto();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();

            // Oculta el label si hay texto escrito; lo muestra si está vacío
            lblBuscarArriba.Visible = string.IsNullOrEmpty(texto);

            if (productoSeleccionado != null)
            {
                bool coincideNombre = string.Equals(texto, productoSeleccionado.Nombre, StringComparison.OrdinalIgnoreCase);
                bool coincideId = int.TryParse(texto, out int idIngresado) && idIngresado == productoSeleccionado.Id;

                if (!coincideNombre && !coincideId)
                {
                    productoSeleccionado = null;
                    lblBuscarArriba.Text = "Buscar";
                }
            }
        }

        private bool BuscarProducto()
        {
            string criterio = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(criterio))
            {
                MessageBox.Show("Ingresá un código de barras, ID o nombre de producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblBuscarArriba.Text = "Buscar";
                txtBuscar.Focus();
                return false;
            }

            bool esId = int.TryParse(criterio, out int idBuscado);

            try
            {
                using (var cn = new SqlConnection(cadenaConexion))
                using (var cmd = new SqlCommand(@"
            SELECT TOP 1
                IdProducto,
                CodigoBarra,
                Nombre,
                CAST(IdCategoria AS NVARCHAR(50)) AS Categoria,
                PrecioVenta,
                StockActual,
                FechaVencimiento
            FROM Productos
            WHERE CodigoBarra = @CodigoExacto
               OR (@EsId = 1 AND IdProducto = @Id)
               OR Nombre LIKE @NombreLike
            ORDER BY
                CASE
                    WHEN CodigoBarra = @CodigoExacto THEN 0
                    WHEN @EsId = 1 AND IdProducto = @Id THEN 1
                    ELSE 2
                END,
                FechaVencimiento ASC,
                Nombre ASC", cn))
                {
                    cmd.Parameters.Add("@CodigoExacto", SqlDbType.NVarChar, 50).Value = criterio;
                    cmd.Parameters.Add("@EsId", SqlDbType.Bit).Value = esId;
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = esId ? idBuscado : 0;
                    cmd.Parameters.Add("@NombreLike", SqlDbType.NVarChar, 150).Value = $"%{criterio}%";

                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            productoSeleccionado = null;
                            lblBuscarArriba.Text = "Producto no encontrado";
                            MessageBox.Show("No se encontró ningún producto.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtBuscar.SelectAll();
                            txtBuscar.Focus();
                            return false;
                        }

                        productoSeleccionado = new Producto
                        {
                            Id = Convert.ToInt32(dr["IdProducto"]),
                            Cantidad = dr["StockActual"] != DBNull.Value ? Convert.ToInt32(dr["StockActual"]) : 0,
                            Nombre = dr["Nombre"]?.ToString(),
                            Categoria = dr["Categoria"]?.ToString(),
                            Precio = dr["PrecioVenta"] != DBNull.Value ? Convert.ToDecimal(dr["PrecioVenta"]) : 0m,
                            FechaVencimiento = dr["FechaVencimiento"] != DBNull.Value
                                ? Convert.ToDateTime(dr["FechaVencimiento"])
                                : DateTime.MinValue
                        };
                    }
                }

                txtBuscar.Text = productoSeleccionado.Nombre;
                lblBuscarArriba.Text = $"{productoSeleccionado.Nombre} — Stock: {productoSeleccionado.Cantidad} — {productoSeleccionado.Precio:C2}";
                if (numCantidad.Value <= 0) numCantidad.Value = 1;
                numCantidad.Focus();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar el producto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnAñadiraVentas_Click(object sender, EventArgs e)
        {
            int cantidad = (int)numCantidad.Value;
            if (cantidad <= 0)
            {
                MessageBox.Show("Por favor, seleccione una cantidad mayor a cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (productoSeleccionado == null && !BuscarProducto())
                return;

            var itemExistente = listaCompras.FirstOrDefault(p => p.IdProducto == productoSeleccionado.Id);
            int cantidadFinal = (itemExistente?.Cantidad ?? 0) + cantidad;

            if (cantidadFinal > productoSeleccionado.Cantidad)
            {
                MessageBox.Show(
                    $"Stock insuficiente para {productoSeleccionado.Nombre}. Disponible: {productoSeleccionado.Cantidad}.",
                    "Stock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (itemExistente != null)
            {
                itemExistente.Cantidad = cantidadFinal;
            }
            else
            {
                listaCompras.Add(new ItemCompra
                {
                    IdProducto = productoSeleccionado.Id,
                    Producto = productoSeleccionado.Nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = productoSeleccionado.Precio
                });
            }

            productoSeleccionado = null;
            txtBuscar.Clear();
            lblBuscarArriba.Text = "Buscar";
            lblBuscarArriba.Visible = true;
            txtBuscar.Focus();

            ActualizarInterfaz();
        }
    }

}
