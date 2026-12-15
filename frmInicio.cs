using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D; // Asegúrate de tener esto arriba de todo
using System.Windows.Forms.DataVisualization.Charting;
using System.Data.SqlClient;


namespace pryTesisVentas
{
    public partial class frmInicio : Form
    {
        // Lista en memoria con los datos cargados desde la base de datos
        private List<Producto> listaProductos = new List<Producto>();

        private static string _nombre = "Usuario";
        private static string _rol = "Invitado";
        private static bool _avisoMostrado = false;
        public string NombreUsuario { get => _nombre; set => _nombre = value; }
        public string RolUsuario { get => _rol; set => _rol = value; }

        // Define tu cadena de conexión aquí (ajusta el nombre del servidor y BD)
        string cadenaConexion = clsConsultas.cadena;
        public frmInicio()
        {
            InitializeComponent();
            
        }

        
        private void ObtenerPedidosTotales()
        {
            string query = "SELECT COUNT(*) FROM Pedidos;";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    SqlCommand comando = new SqlCommand(query, conexion);
                    conexion.Open();

                    // ExecuteScalar es ideal porque la consulta devuelve un solo número
                    int totales = (int)comando.ExecuteScalar();

                    // Lo mostramos en la tarjeta
                    lblPedidosTotal.Text = totales.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en Pedidos Totales: " + ex.Message);
                }
            }
        }

        private void ObtenerPedidosPendientes()
        {
            // IdEstado = 1 corresponde a 'Pendiente' en tu tabla Estados
            string query = "SELECT COUNT(*) FROM Pedidos WHERE IdEstado = 1;";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    SqlCommand comando = new SqlCommand(query, conexion);
                    conexion.Open();

                    int pendientes = (int)comando.ExecuteScalar();
                    lblNumPedidosPendientes.Text = pendientes.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en Pedidos Pendientes: " + ex.Message);
                }
            }
        }

        private void ObtenerPedidosCancelados()
        {
            // IdEstado = 3 corresponde a 'Cancelado' en tu tabla Estados
            string query = "SELECT COUNT(*) FROM Pedidos WHERE IdEstado = 3;";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    SqlCommand comando = new SqlCommand(query, conexion);
                    conexion.Open();

                    int cancelados = (int)comando.ExecuteScalar();
                    lblNumPedidoscancelados.Text = cancelados.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en Pedidos Cancelados: " + ex.Message);
                }
            }
        }
        private void frmInicio_Load(object sender, EventArgs e)
        {
            ClsNavegacion.AplicarPermisosMenu(pnlEstadisticas, pnlAuditoria);
            bool esAdmin = frmIngresar.RolSesion == "Administrador";
            pnlEstadisticas.Visible = esAdmin;

            // Estilos estéticos de la grilla de ventas
            dgvVentas.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
            dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gray;

            // Inicializar las columnas y traer datos reales de la BD a la tabla de productos más vendidos
            ConfigurarColumnasGrilla();
            CargarDatosDesdeBD();

            // Funciones para gráficos, pedidos totales, pendientes y cancelados
            ObtenerPedidosTotales();
            ObtenerPedidosPendientes();
            ObtenerPedidosCancelados();

            // Control de permisos según Rol de usuario
            if (!_avisoMostrado && (RolUsuario == "Farmaceutica" || RolUsuario == "Empleado"))
            {
                _avisoMostrado = true;
                MessageBox.Show(
                    $"Sesión iniciada: {NombreUsuario} ({RolUsuario}). Acceso limitado a funciones de caja y mostrador.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            using (var original = Properties.Resources.Inicio)
            {
                int lado = 24;
                var bmp = new Bitmap(lado, lado);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    float escala = Math.Min((float)lado / original.Width, (float)lado / original.Height);
                    float w = original.Width * escala;
                    float h = original.Height * escala;
                    g.DrawImage(original, (lado - w) / 2, (lado - h) / 2, w, h);
                }

                btninicio1.Image?.Dispose();
                btninicio1.Image = bmp;
            }

            btninicio1.ImageAlign = ContentAlignment.MiddleLeft;
            btninicio1.TextImageRelation = TextImageRelation.Overlay;
            btninicio1.Padding = new Padding(0, 0, 0, 0);

            if (!string.IsNullOrWhiteSpace(NombreUsuario) && NombreUsuario != "Usuario")
            {
                btnUsuario1.Text = NombreUsuario;
            }

            frmInicio_Resize(sender, e);
            this.BeginInvoke(new Action(AcomodarTarjetas));

        }


        private void AcomodarTarjetas()
        {
            // Cambiá estos dos nombres por los tuyos
            TableLayoutPanel tabla = tlpGraficos;   // la tabla de las 3 tarjetas
            Control banner = pictureBox11;                 // el cartel verde

            // La tabla empieza y termina igual que el cartel
            int x = tabla.Parent.PointToClient(
                banner.Parent.PointToScreen(banner.Location)).X;

            tabla.Dock = DockStyle.None;
            tabla.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            tabla.AutoSize = false;
            tabla.MaximumSize = Size.Empty;
            tabla.SetBounds(x, tabla.Top, banner.Width, tabla.Height);

            // 3 columnas iguales
            tabla.ColumnStyles.Clear();
            for (int i = 0; i < 3; i++)
                tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));

            // Cada tarjeta llena su columna, con 20 px de separación
            foreach (Control tarjeta in tabla.Controls)
            {
                int columna = tabla.GetColumn(tarjeta);
                tarjeta.MaximumSize = Size.Empty;
                tarjeta.Margin = new Padding(0, 0, columna < 2 ? 20 : 0, 0);
                tarjeta.Dock = DockStyle.Fill;
            }
        }



        public void HacerCirculo(Control control)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(0, 0, control.Width, control.Height);
            control.Region = new Region(gp);
        }

        private void btnInicio_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmInicio());
        private void btnventas1_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmVentas());
        private void btnProductos_Click_1(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmProductos());
        private void btnUsuario1_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new FrmPerfil());
        private void btnPedidos_Click_1(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmPedidos());
        private void btnClientes_Click_1(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmCuentasCorrientes());
        private void btnAyuda_Click_1(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmAyuda());
        private void btnEstadisticas_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmEstadisticas());

        private void ConfigurarColumnasGrilla()
        {
            dgvVentas.Columns.Clear();

            // Cambié los textos de los títulos para que sean idénticos a tu diseño
            dgvVentas.Columns.Add("Producto", "Nombre del producto");
            dgvVentas.Columns.Add("Stock", "Stock");
            dgvVentas.Columns.Add("Precio", "Precio");
            dgvVentas.Columns.Add("Ventas", "Ventas totales");

            // Mantiene el ajuste automático para textos largos (tu descripción abajo del nombre)
            dgvVentas.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvVentas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Ajustes visuales para que ocupe todo el ancho y no tenga bordes feos
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.BorderStyle = BorderStyle.None;
            dgvVentas.BackgroundColor = Color.White;
        }

        private void CargarDatosDesdeBD()
        {
            // Consulta corregida usando los nombres reales de tus tablas (Nivel 2.sql)
            // Agregamos un "AS ventas_totales" o leemos directamente los campos existentes.
            // Como tu tabla Productos no guarda el histórico de ventas directamente, usamos StockActual o simulamos la columna requerida:
            string query = "SELECT Nombre, Descripcion, StockActual, PrecioVenta FROM Productos";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    SqlCommand comando = new SqlCommand(query, conexion);
                    SqlDataReader lector = comando.ExecuteReader();

                    listaProductos.Clear();

                    while (lector.Read())
                    {
                        string descripcion = lector["Descripcion"] != DBNull.Value ? lector["Descripcion"].ToString() : "";
                        string nombreCompleto = string.IsNullOrEmpty(descripcion)
                            ? lector["Nombre"].ToString()
                            : $"{lector["Nombre"]}\n{descripcion}";

                        Producto prod = new Producto
                        {
                            Nombre = nombreCompleto,
                            Cantidad = lector["StockActual"] != DBNull.Value ? Convert.ToInt32(lector["StockActual"]) : 0,
                            Precio = lector["PrecioVenta"] != DBNull.Value ? Convert.ToDecimal(lector["PrecioVenta"]) : 0m
                        };

                        listaProductos.Add(prod);
                    }

                    // Mostramos los productos en la grilla
                    MostrarEnGrilla(listaProductos);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar productos: " + ex.Message);
                }
            }
        }


        private void AbrirFormularioHijo(object formularioHijo)
        {
            if (this.pnlContenedorPrincipal.Controls.Count > 0)
                this.pnlContenedorPrincipal.Controls.RemoveAt(0);

            Form fh = formularioHijo as Form;
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;
            this.pnlContenedorPrincipal.Controls.Add(fh);
            this.pnlContenedorPrincipal.Tag = fh;
            fh.Show();
        }


        

        /*private void txtBuscador_TextChanged_1(object sender, EventArgs e)
        {
            // Si el cuadro de texto NO está vacío, ocultamos el label "Buscar"
            if (txtBuscador.Text != "")
            {
                lblBuscador.Visible = false;
            }
            else
            {
                // Si borró todo, volvemos a mostrar el label
                lblBuscador.Visible = true;
            }

            // --- OPCIONAL: Lógica de filtrado en tiempo real ---
            FiltrarBusquedaRapida(txtBuscador.Text);
        }*/
        public void MostrarEnGrilla(List<Producto> lista)
        {
            dgvVentas.Rows.Clear();

            foreach (var prod in lista)
            {
                dgvVentas.Rows.Add(
                    prod.Nombre,
                    $"{prod.Cantidad} en stock",
                    prod.Precio.ToString("C0"), // Formato moneda
                    "0"
                );
            }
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

        private void lblBuscador_Click(object sender, EventArgs e)
        {
            // Al tocar el texto, mandamos el foco al TextBox para poder escribir
            txtBuscador.Focus();
        }

        private void txtBuscador_Enter(object sender, EventArgs e)
        {
            // Apenas el usuario hace clic o llega con el TAB, ocultamos el label
            lblBuscador.Visible = false;
        }

        private void txtBuscador_Leave(object sender, EventArgs e)
        {
            // Si sale del cuadro y NO escribió nada, mostramos el label de nuevo
            if (string.IsNullOrWhiteSpace(txtBuscador.Text))
            {
                lblBuscador.Visible = true;
            }
        }

        
        private void txtBuscador_KeyDown(object sender, KeyEventArgs e)
        {
            // Si el usuario presiona Enter
            if (e.KeyCode == Keys.Enter)
            {
                string criterio = txtBuscador.Text.Trim();

                if (!string.IsNullOrEmpty(criterio))
                {
                    // Evita el sonido de "beep" de Windows al dar Enter
                    e.SuppressKeyPress = true;

                    // Abrir el formulario correspondiente (por ejemplo, Productos o Grilla)
                    // pasando el término de búsqueda
                    //AbrirBusquedaProductos(criterio);
                }
            }
        }

        private void txtBuscador_TextChanged(object sender, EventArgs e)
        {
            lblBuscador.Visible = string.IsNullOrEmpty(txtBuscador.Text);
            FiltrarBusquedaRapida(txtBuscador.Text);
        }

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmInicio_Resize(object sender, EventArgs e)
        {
            if (pnlUsuario != null && pnlUsuario.Parent != null)
            {
                // Ubica el panel a 20 píxeles del piso de su contenedor padre
                pnlUsuario.Top = pnlUsuario.Parent.ClientSize.Height - pnlUsuario.Height - 20;
            }
        }

        private void btnAuditoria_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new FrmAuditorias());
        
    }
}
