using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace pryTesisVentas
{
    public partial class frmAñadirVenta : Form
    {
        private sealed class ItemComboVenta
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Texto { get; set; }
            public decimal Precio { get; set; }
            public int Stock { get; set; }
            public override string ToString() => Texto;
        }

        private readonly BindingList<ItemCompra> listaCompras = new BindingList<ItemCompra>();
        private readonly BindingSource bsCompras = new BindingSource();

        private readonly List<ItemComboVenta> cacheClientes = new List<ItemComboVenta>();
        private readonly List<ItemComboVenta> cacheProductos = new List<ItemComboVenta>();

        private ComboBox cmbClientesDisponibles;
        private ComboBox cmbProductosDisponibles;

        private Producto productoSeleccionado;
        private int? idClienteSeleccionado;
        private string nombreClienteSeleccionado;

        public List<ItemCompra> ComprasConfirmadas { get; private set; } = new List<ItemCompra>();
        public int? IdClienteSeleccionado => idClienteSeleccionado;
        public string NombreClienteSeleccionado => nombreClienteSeleccionado;

        public bool TieneCuentaCorriente =>
            idClienteSeleccionado.HasValue &&
            !string.Equals(nombreClienteSeleccionado?.Trim(), "Consumidor Final", StringComparison.OrdinalIgnoreCase);

        public frmAñadirVenta()
        {
            InitializeComponent();
            ConfigurarTabla();
            ConfigurarBuscador();
            ConfigurarBuscadorCliente();
        }

        //inicialización

        private void frmAñadirVenta_Load(object sender, EventArgs e)
        {
            ConfigurarTabla();
            InicializarCombosSeleccion();
            CargarCombosClientesYProductos();
            ConfigurarAutocompletadoDesdeCache();
            ActualizarInterfaz();
            txtNomClie.Focus();
        }

        private void InicializarCombosSeleccion()
        {
            if (cmbClientesDisponibles == null)
            {
                cmbClientesDisponibles = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = txtNomClie.Font,
                    Width = txtNomClie.Width + pctBuscarCliente.Width + 4,
                    Height = 28,
                    Left = txtNomClie.Left,
                    Top = txtNomClie.Bottom + 4,
                    Visible = false,
                    DropDownWidth = Math.Max(260, txtNomClie.Width + pctBuscarCliente.Width + 40)
                };
                cmbClientesDisponibles.SelectedIndexChanged += cmbClientesDisponibles_SelectedIndexChanged;
                cmbClientesDisponibles.DropDownClosed += (s, e) => cmbClientesDisponibles.Visible = false;
                cmbClientesDisponibles.Leave += (s, e) => cmbClientesDisponibles.Visible = false;
                (txtNomClie.Parent ?? this).Controls.Add(cmbClientesDisponibles);
                cmbClientesDisponibles.BringToFront();
            }

            if (cmbProductosDisponibles == null)
            {
                cmbProductosDisponibles = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = txtBuscar.Font,
                    Width = txtBuscar.Width + pctBuscar.Width + 4,
                    Height = 28,
                    Left = txtBuscar.Left,
                    Top = txtBuscar.Bottom + 4,
                    Visible = false,
                    DropDownWidth = Math.Max(320, txtBuscar.Width + pctBuscar.Width + 80)
                };
                cmbProductosDisponibles.SelectedIndexChanged += cmbProductosDisponibles_SelectedIndexChanged;
                cmbProductosDisponibles.DropDownClosed += (s, e) => cmbProductosDisponibles.Visible = false;
                cmbProductosDisponibles.Leave += (s, e) => cmbProductosDisponibles.Visible = false;
                (txtBuscar.Parent ?? this).Controls.Add(cmbProductosDisponibles);
                cmbProductosDisponibles.BringToFront();
            }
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

        private void ConfigurarBuscadorCliente()
        {
            txtNomClie.KeyDown -= txtNomClie_KeyDown;
            txtNomClie.KeyDown += txtNomClie_KeyDown;

            txtNomClie.TextChanged -= txtNomClie_TextChanged;
            txtNomClie.TextChanged += txtNomClie_TextChanged;

            pctBuscarCliente.Cursor = Cursors.Hand;
            pctBuscarCliente.Click -= pctBuscarCliente_Click;
            pctBuscarCliente.Click += pctBuscarCliente_Click;

            lblCliente.Text = "Buscar Cliente...";
            lblCliente.Visible = string.IsNullOrEmpty(txtNomClie.Text);
            lblCliente.Click -= lblCliente_Click;
            lblCliente.Click += lblCliente_Click;
        }

        private void ConfigurarAutocompletadoDesdeCache()
        {
            var clientes = new AutoCompleteStringCollection();
            foreach (var c in cacheClientes)
                clientes.Add(c.Nombre);

            var productos = new AutoCompleteStringCollection();
            foreach (var p in cacheProductos)
                productos.Add(p.Nombre);

            txtNomClie.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtNomClie.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtNomClie.AutoCompleteCustomSource = clientes;

            txtBuscar.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtBuscar.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtBuscar.AutoCompleteCustomSource = productos;
        }


        //Carga de datos y combos

        private void CargarCombosClientesYProductos()
        {
            cacheClientes.Clear();
            cacheProductos.Clear();

            try
            {
                using (var cn = new SqlConnection(clsConsultas.cadena))
                {
                    cn.Open();

                    using (var cmd = new SqlCommand(@"
                        SELECT IdCliente, Nombre, ISNULL(Saldo, 0) AS Saldo
                        FROM dbo.Clientes
                        ORDER BY Nombre;", cn))
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            int id = Convert.ToInt32(rd["IdCliente"]);
                            string nombre = rd["Nombre"]?.ToString()?.Trim() ?? "";
                            decimal saldo = Convert.ToDecimal(rd["Saldo"]);
                            string texto = saldo > 0m ? $"{nombre} (Saldo: ${saldo:N0})" : nombre;

                            cacheClientes.Add(new ItemComboVenta
                            {
                                Id = id,
                                Nombre = nombre,
                                Texto = texto
                            });
                        }
                    }

                    using (var cmd = new SqlCommand(@"
                        SELECT IdProducto, Nombre, PrecioVenta, StockActual
                        FROM dbo.Productos
                        WHERE StockActual > 0
                        ORDER BY Nombre;", cn))
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            int id = Convert.ToInt32(rd["IdProducto"]);
                            string nombre = rd["Nombre"]?.ToString()?.Trim() ?? "";
                            decimal precio = Convert.ToDecimal(rd["PrecioVenta"]);
                            int stock = Convert.ToInt32(rd["StockActual"]);

                            cacheProductos.Add(new ItemComboVenta
                            {
                                Id = id,
                                Nombre = nombre,
                                Precio = precio,
                                Stock = stock,
                                Texto = $"{nombre} — ${precio:N0} (Stock: {stock})"
                            });
                        }
                    }
                }

                cmbClientesDisponibles.SelectedIndexChanged -= cmbClientesDisponibles_SelectedIndexChanged;
                cmbProductosDisponibles.SelectedIndexChanged -= cmbProductosDisponibles_SelectedIndexChanged;

                cmbClientesDisponibles.DataSource = null;
                cmbClientesDisponibles.DataSource = cacheClientes;
                cmbClientesDisponibles.SelectedIndex = -1;

                cmbProductosDisponibles.DataSource = null;
                cmbProductosDisponibles.DataSource = cacheProductos;
                cmbProductosDisponibles.SelectedIndex = -1;

                cmbClientesDisponibles.SelectedIndexChanged += cmbClientesDisponibles_SelectedIndexChanged;
                cmbProductosDisponibles.SelectedIndexChanged += cmbProductosDisponibles_SelectedIndexChanged;

                cmbClientesDisponibles.Visible = false; // en el de clientes
                cmbProductosDisponibles.Visible = false; // en el de productos

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar listas de clientes y productos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void cmbClientesDisponibles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cmbClientesDisponibles.SelectedItem is ItemComboVenta sel)) return;

            idClienteSeleccionado = sel.Id;
            nombreClienteSeleccionado = sel.Nombre;
            txtNomClie.Text = sel.Nombre;
            lblCliente.Visible = false;
        }

        private void cmbProductosDisponibles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cmbProductosDisponibles.SelectedItem is ItemComboVenta sel)) return;

            productoSeleccionado = new Producto
            {
                Id = sel.Id,
                Nombre = sel.Nombre,
                Precio = sel.Precio,
                Cantidad = sel.Stock
            };

            txtBuscar.Text = sel.Nombre;
            lblBuscarArriba.Text = $"{sel.Nombre} — Stock: {sel.Stock} — {sel.Precio:C2}";
            lblBuscarArriba.Visible = true;
            if (numCantidad.Value <= 0) numCantidad.Value = 1;
        }


        //Busqueda y carrito

        private bool BuscarCliente()
        {
            string criterio = txtNomClie.Text.Trim();
            if (string.IsNullOrEmpty(criterio))
            {
                idClienteSeleccionado = null;
                nombreClienteSeleccionado = null;
                EstablecerEstadoCliente("Sin cuenta corriente", mostrarPlaceholder: true);
                return false;
            }

            try
            {
                using (var cn = new SqlConnection(clsConsultas.cadena))
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 1
                        IdCliente,
                        Nombre
                    FROM dbo.Clientes
                    WHERE Nombre LIKE @NombreLike
                    ORDER BY
                        CASE
                            WHEN Nombre = @NombreExacto THEN 0
                            WHEN Nombre LIKE @NombreInicial THEN 1
                            ELSE 2
                        END,
                        Nombre ASC", cn))
                {
                    cmd.Parameters.Add("@NombreExacto", SqlDbType.NVarChar, 150).Value = criterio;
                    cmd.Parameters.Add("@NombreInicial", SqlDbType.NVarChar, 150).Value = $"{criterio}%";
                    cmd.Parameters.Add("@NombreLike", SqlDbType.NVarChar, 150).Value = $"%{criterio}%";

                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            idClienteSeleccionado = null;
                            nombreClienteSeleccionado = null;
                            EstablecerEstadoCliente("Sin cuenta corriente", mostrarPlaceholder: false);
                            txtBuscar.Focus();
                            return false;
                        }

                        idClienteSeleccionado = Convert.ToInt32(dr["IdCliente"]);
                        nombreClienteSeleccionado = dr["Nombre"]?.ToString()?.Trim();

                        txtNomClie.Text = nombreClienteSeleccionado;
                        lblCliente.Visible = false;

                        txtBuscar.Focus();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                idClienteSeleccionado = null;
                nombreClienteSeleccionado = null;
                EstablecerEstadoCliente("Sin cuenta corriente", mostrarPlaceholder: false);
                MessageBox.Show($"Error al buscar el cliente: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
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
                using (var cn = new SqlConnection(clsConsultas.cadena))
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 1
                        IdProducto,
                        CodigoBarra,
                        Nombre,
                        CAST(IdCategoria AS NVARCHAR(50)) AS Categoria,
                        PrecioVenta,
                        StockActual,
                        FechaVencimiento
                    FROM dbo.Productos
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
            cmbProductosDisponibles.SelectedIndexChanged -= cmbProductosDisponibles_SelectedIndexChanged;
            cmbProductosDisponibles.SelectedIndex = -1;
            cmbProductosDisponibles.SelectedIndexChanged += cmbProductosDisponibles_SelectedIndexChanged;

            lblBuscarArriba.Text = "Buscar";
            lblBuscarArriba.Visible = true;
            txtBuscar.Focus();

            ActualizarInterfaz();
        }

        private void ActualizarInterfaz()
        {
            bsCompras.ResetBindings(false);
            AsegurarColumnaEliminarAlFinal();
            dgvCompras.Refresh();

            decimal precioTotalGeneral = listaCompras.Sum(item => item.PrecioTotal);
            txtPrecioTotal.Text = precioTotalGeneral.ToString("C2");
            numCantidad.Value = 0;
        }

        private void EstablecerEstadoCliente(string estado, bool mostrarPlaceholder)
        {
            lblCliente.Text = mostrarPlaceholder ? "Buscar Cliente..." : estado;
            lblCliente.Visible = mostrarPlaceholder && string.IsNullOrEmpty(txtNomClie.Text);
        }


       //Eventos de controles y cierre

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("¿Está seguro que desea cancelar la venta actual?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (listaCompras.Count == 0)
            {
                MessageBox.Show("El carrito está vacío.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!idClienteSeleccionado.HasValue && !string.IsNullOrWhiteSpace(txtNomClie.Text))
            {
                BuscarCliente();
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

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCompras.CurrentRow?.DataBoundItem is ItemCompra itemSeleccionado)
            {
                listaCompras.Remove(itemSeleccionado);
                ActualizarInterfaz();
            }
        }

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            if (listaCompras.Count > 0)
            {
                DialogResult confirmacion = MessageBox.Show(
                    "Hay productos en compras. ¿Estás seguro de que deseas salir sin guardar?",
                    "Confirmar salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.No)
                    return;
            }

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void pctBuscarCliente_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomClie.Text))
            {
                AbrirComboClientes();
                return;
            }

            BuscarCliente();
        }

        private void pctBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                AbrirComboProductos();
                return;
            }

            BuscarProducto();
        }

        private void AbrirComboClientes()
        {
            if (cmbClientesDisponibles == null || cacheClientes.Count == 0) return;

            cmbProductosDisponibles.Visible = false;
            cmbClientesDisponibles.Visible = true;
            cmbClientesDisponibles.Focus();
            cmbClientesDisponibles.DroppedDown = true;
        }

        private void AbrirComboProductos()
        {
            if (cmbProductosDisponibles == null || cacheProductos.Count == 0) return;

            cmbClientesDisponibles.Visible = false;
            cmbProductosDisponibles.Visible = true;
            cmbProductosDisponibles.Focus();
            cmbProductosDisponibles.DroppedDown = true;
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

        private void lblCliente_Click(object sender, EventArgs e) => txtNomClie.Focus();

        private void txtNomClie_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BuscarCliente();
            }
        }

        private void txtNomClie_TextChanged(object sender, EventArgs e)
        {
            string texto = txtNomClie.Text.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                idClienteSeleccionado = null;
                nombreClienteSeleccionado = null;
                lblCliente.Text = "Buscar Cliente...";
                lblCliente.Visible = true;
                return;
            }

            lblCliente.Visible = false;

            if (!string.IsNullOrEmpty(nombreClienteSeleccionado) &&
                !string.Equals(texto, nombreClienteSeleccionado, StringComparison.OrdinalIgnoreCase))
            {
                idClienteSeleccionado = null;
                nombreClienteSeleccionado = null;
            }
        }


        //Grilla de compras

        private void ConfigurarTabla()
        {
            dgvCompras.AutoGenerateColumns = false;
            dgvCompras.AllowUserToAddRows = false;
            dgvCompras.RowHeadersVisible = false;

            dgvCompras.EnableHeadersVisualStyles = false;
            dgvCompras.BackgroundColor = Color.White;
            dgvCompras.GridColor = Color.LightGray;
            dgvCompras.ScrollBars = ScrollBars.Vertical;

            dgvCompras.DefaultCellStyle.BackColor = Color.White;
            dgvCompras.DefaultCellStyle.ForeColor = Color.Black;
            dgvCompras.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvCompras.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvCompras.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvCompras.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

            if (!dgvCompras.Columns.Contains("btnEliminar"))
            {
                var colEliminar = new DataGridViewImageColumn
                {
                    Name = "btnEliminar",
                    HeaderText = "",
                    Width = 42,
                    MinimumWidth = 42,
                    Image = Properties.Resources.ptbBorrar,
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    ReadOnly = true
                };
                colEliminar.DefaultCellStyle.NullValue = null;
                dgvCompras.Columns.Add(colEliminar);
            }

            dgvCompras.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewColumn c in dgvCompras.Columns)
            {
                if (c.Name == "btnEliminar") continue;
                string n = c.Name.ToLower();
                if (n == "id" || n == "idproducto" || n.StartsWith("colid"))
                    c.Visible = false;
            }

            var visibles = dgvCompras.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible && c.Name != "btnEliminar")
                .ToList();

            int anchoEliminar = 42;
            int anchoRestante = Math.Max(180, dgvCompras.ClientSize.Width - anchoEliminar);

            var colCant = visibles.FirstOrDefault(c => c.Name.ToLower().Contains("cant"));
            var colPrecio = visibles.FirstOrDefault(c => c.Name.ToLower().Contains("precio") || c.Name.ToLower().Contains("total"));
            var colProd = visibles.FirstOrDefault(c => c != colCant && c != colPrecio);

            if (colCant != null) { colCant.Width = 65; anchoRestante -= 65; }
            if (colPrecio != null) { colPrecio.Width = 85; anchoRestante -= 85; }
            if (colProd != null) { colProd.Width = Math.Max(90, anchoRestante); }

            if (bsCompras.DataSource == null)
            {
                bsCompras.DataSource = listaCompras;
                dgvCompras.DataSource = bsCompras;
            }

            dgvCompras.CellPainting -= dgvCompras_CellPainting;
            dgvCompras.CellPainting += dgvCompras_CellPainting;
            dgvCompras.CellClick -= dgvCompras_CellClick;
            dgvCompras.CellClick += dgvCompras_CellClick;
            dgvCompras.CellMouseMove -= dgvCompras_CellMouseMove;
            dgvCompras.CellMouseMove += dgvCompras_CellMouseMove;

            AsegurarColumnaEliminarAlFinal();
        }

        private void AsegurarColumnaEliminarAlFinal()
        {
            var colDel = dgvCompras.Columns["btnEliminar"];
            if (colDel == null || dgvCompras.Columns.Count == 0) return;

            colDel.Visible = true;
            colDel.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colDel.Width = 42;
            colDel.MinimumWidth = 42;

            int maxDisplayIndex = dgvCompras.Columns.Cast<DataGridViewColumn>().Count(c => c.Visible) - 1;
            if (maxDisplayIndex >= 0 && colDel.DisplayIndex != maxDisplayIndex)
                colDel.DisplayIndex = maxDisplayIndex;
        }

        private void dgvCompras_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvCompras.Columns[e.ColumnIndex].Name != "btnEliminar") return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

            Color backColor = Color.FromArgb(255, 205, 210);
            Color borderColor = Color.FromArgb(239, 83, 80);
            const int borderRadius = 5;
            const int buttonSize = 25;

            Rectangle rect = new Rectangle(
                e.CellBounds.X + (e.CellBounds.Width - buttonSize) / 2,
                e.CellBounds.Y + (e.CellBounds.Height - buttonSize) / 2,
                buttonSize, buttonSize);

            using (GraphicsPath path = GetRoundedRect(rect, borderRadius))
            using (SolidBrush brush = new SolidBrush(backColor))
            using (Pen pen = new Pen(borderColor, 1))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }

            Image img = Properties.Resources.ptbBorrar;
            if (img != null)
            {
                Rectangle imgRect = new Rectangle(
                    rect.X + (rect.Width - 16) / 2,
                    rect.Y + (rect.Height - 16) / 2,
                    16, 16);
                e.Graphics.DrawImage(img, imgRect);
            }

            e.Handled = true;
        }

        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float diameter = radius * 2.0f;
            SizeF sizeF = new SizeF(diameter, diameter);
            RectangleF arc = new RectangleF(rect.Location, sizeF);

            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void dgvCompras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvCompras.Columns[e.ColumnIndex].Name != "btnEliminar") return;

            if (dgvCompras.Rows[e.RowIndex].DataBoundItem is ItemCompra itemSeleccionado)
            {
                listaCompras.Remove(itemSeleccionado);
                ActualizarInterfaz();
            }
        }

        private void dgvCompras_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            bool sobreEliminar = e.RowIndex >= 0 &&
                               e.ColumnIndex >= 0 &&
                               dgvCompras.Columns[e.ColumnIndex].Name == "btnEliminar";

            dgvCompras.Cursor = sobreEliminar ? Cursors.Hand : Cursors.Default;
        }


    }
}
