using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTesisVentas
{
    public partial class frmNuevoPedido : Form
    {
        private readonly DataTable dtProductos = new DataTable();
        private readonly DataTable dtProveedores = new DataTable();
        public frmNuevoPedido()
        {
            InitializeComponent();
            CargarProductosDesdeBase();
        }

        
        private void frmNuevoPedido_Load(object sender, EventArgs e)
        {
            CargarProductosDesdeBase();
            FiltrarProveedoresPorProducto(null);

            cmbProductos.SelectionChangeCommitted += cmbProductos_ProductoCambiado;
            cmbProductos.SelectedIndexChanged += cmbProductos_ProductoCambiado;
        }


        private bool _actualizandoComboProductos = false;
        private void CargarProductosDesdeBase()
        {
            string cadenaConexion = clsConsultas.cadena;
            string query = @"
            SELECT IdProducto, Nombre
                FROM dbo.Productos
                ORDER BY Nombre ASC";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    SqlDataAdapter adaptador = new SqlDataAdapter(query, conexion);
                    dtProductos.Clear();
                    adaptador.Fill(dtProductos);

                    _actualizandoComboProductos = true;
                    cmbProductos.DropDownStyle = ComboBoxStyle.DropDown;
                    cmbProductos.AutoCompleteMode = AutoCompleteMode.None;
                    cmbProductos.DisplayMember = "Nombre";
                    cmbProductos.ValueMember = "IdProducto";
                    cmbProductos.DataSource = dtProductos.Copy();
                    cmbProductos.SelectedIndex = -1;
                    cmbProductos.Text = "";
                    _actualizandoComboProductos = false;
                }
                catch (Exception ex)
                {
                    _actualizandoComboProductos = false;
                    MessageBox.Show("Error al traer los productos de la base: " + ex.Message,
                        "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cmbProductos_ProductoCambiado(object sender, EventArgs e)
        {
            if (_actualizandoComboProductos)
                return;

            if (cmbProductos.SelectedIndex != -1 &&
                cmbProductos.SelectedItem is DataRowView filaProd &&
                filaProd["IdProducto"] != DBNull.Value)
            {
                int idProd = Convert.ToInt32(filaProd["IdProducto"]);
                FiltrarProveedoresPorProducto(idProd);
            }
            else
            {
                FiltrarProveedoresPorProducto(null);
            }
        }

        private void CargarProveedoresDesdeBase()
        {
            string cadenaConexion = clsConsultas.cadena;
            string query = @"
            SELECT IdProveedor, Nombre, Canal, UrlWeb, Telefono, Estado
            FROM dbo.Proveedores
            WHERE Estado = 1
            ORDER BY Nombre ASC";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    SqlDataAdapter adaptador = new SqlDataAdapter(query, conexion);
                    dtProveedores.Clear();
                    adaptador.Fill(dtProveedores);

                    cmbProveedores.DisplayMember = "Nombre";
                    cmbProveedores.ValueMember = "IdProveedor";
                    cmbProveedores.DataSource = dtProveedores;

                    cmbProveedores.SelectedIndex = -1;
                    cmbProveedores.Text = "Elegir Proveedor...";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al traer los proveedores de la base: " + ex.Message,
                        "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnCanalProveedor_Click(object sender, EventArgs e)
        {
            if (cmbProveedores.SelectedIndex == -1 || !(cmbProveedores.SelectedItem is DataRowView filaProv))
            {
                MessageBox.Show("Seleccioná un proveedor primero.", "DigitalFarma",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombreProveedor = filaProv["Nombre"]?.ToString().Trim() ?? "Proveedor";
            string canal = filaProv["Canal"]?.ToString().Trim() ?? "";

            if (string.Equals(canal, "Web", StringComparison.OrdinalIgnoreCase))
            {
                string urlProveedor = filaProv["UrlWeb"]?.ToString().Trim() ?? "";
                if (string.IsNullOrWhiteSpace(urlProveedor))
                {
                    MessageBox.Show($"'{nombreProveedor}' tiene canal Web pero no tiene URL cargada.",
                        "DigitalFarma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                FrmNavProveedor frmWeb = new FrmNavProveedor(nombreProveedor, urlProveedor);
                frmWeb.Show();
            }
            else if (string.Equals(canal, "WhatsApp", StringComparison.OrdinalIgnoreCase))
            {
                string telefonoProveedor = filaProv["Telefono"]?.ToString().Trim() ?? "";
                if (string.IsNullOrWhiteSpace(telefonoProveedor))
                {
                    MessageBox.Show($"'{nombreProveedor}' tiene canal WhatsApp pero no tiene teléfono cargado.",
                        "DigitalFarma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idProveedor = Convert.ToInt32(filaProv["IdProveedor"]);
                string productoInicial = cmbProductos.SelectedIndex != -1 ? cmbProductos.Text.Trim() : "";

                FrmPedidoWhatsApp frmWpp = new FrmPedidoWhatsApp(idProveedor, nombreProveedor, telefonoProveedor, productoInicial);
                if (frmWpp.ShowDialog() == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("El proveedor seleccionado no tiene un canal válido configurado.",
                    "DigitalFarma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void btnCanalProveedor_Click(object sender, EventArgs e)
        {
            if (cmbProveedores.SelectedIndex == -1 || !(cmbProveedores.SelectedItem is DataRowView filaProv))
            {
                MessageBox.Show("Seleccioná un proveedor primero.", "DigitalFarma",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombreProveedor = filaProv["Nombre"]?.ToString().Trim();
            if (string.IsNullOrWhiteSpace(nombreProveedor))
            {
                nombreProveedor = "Proveedor";
            }

            string canal = filaProv["Canal"]?.ToString().Trim() ?? "";

            if (string.Equals(canal, "Web", StringComparison.OrdinalIgnoreCase))
            {
                string urlProveedor = filaProv["UrlWeb"]?.ToString().Trim() ?? "";
                if (string.IsNullOrWhiteSpace(urlProveedor))
                {
                    MessageBox.Show($"'{nombreProveedor}' tiene canal Web pero no tiene URL cargada.",
                        "DigitalFarma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var frmWeb = new FrmNavProveedor(nombreProveedor, urlProveedor);
                frmWeb.Show();
            }
            else if (string.Equals(canal, "WhatsApp", StringComparison.OrdinalIgnoreCase))
            {
                string telefonoProveedor = filaProv["Telefono"]?.ToString().Trim() ?? "";
                if (string.IsNullOrWhiteSpace(telefonoProveedor))
                {
                    MessageBox.Show($"'{nombreProveedor}' tiene canal WhatsApp pero no tiene teléfono cargado.",
                        "DigitalFarma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string productoInicial = cmbProductos.SelectedIndex != -1 ? cmbProductos.Text.Trim() : "";
                var frmWpp = new FrmPedidoWhatsApp(nombreProveedor, telefonoProveedor, productoInicial);
                frmWpp.ShowDialog();
            }
            else
            {
                MessageBox.Show("El proveedor seleccionado no tiene un canal válido configurado.",
                    "DigitalFarma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private static string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            string normalizado = texto.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalizado.Length);

            foreach (char c in normalizado)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString().ToLowerInvariant().Trim();
        }

        private void FiltrarProveedoresPorProducto(int? idProducto)
        {
            string cadenaConexion = clsConsultas.cadena;

            string query = idProducto.HasValue
                ? @"
            SELECT DISTINCT prov.IdProveedor, prov.Nombre, prov.Canal, prov.UrlWeb, prov.Telefono, prov.Estado
            FROM dbo.Proveedores prov
            INNER JOIN dbo.ProveedorProducto pp ON prov.IdProveedor = pp.IdProveedor
            WHERE prov.Estado = 1
              AND pp.IdProducto = @IdProducto
            ORDER BY prov.Nombre ASC"
                : @"
            SELECT IdProveedor, Nombre, Canal, UrlWeb, Telefono, Estado
            FROM dbo.Proveedores
            WHERE Estado = 1
            ORDER BY Nombre ASC";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        if (idProducto.HasValue)
                        {
                            cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = idProducto.Value;
                        }

                        SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                        dtProveedores.Clear();
                        adaptador.Fill(dtProveedores);
                    }

                    cmbProveedores.DataSource = null;
                    cmbProveedores.DisplayMember = "Nombre";
                    cmbProveedores.ValueMember = "IdProveedor";
                    cmbProveedores.DataSource = dtProveedores;

                    cmbProveedores.SelectedIndex = -1;
                    cmbProveedores.Text = dtProveedores.Rows.Count > 0
                        ? "Elegir Proveedor..."
                        : "Sin proveedores asignados";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al filtrar proveedores: " + ex.Message,
                        "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cmbProductos_TextUpdate(object sender, EventArgs e)
        {
            if (_actualizandoComboProductos || dtProductos.Rows.Count == 0)
                return;

            string textoActual = cmbProductos.Text;
            int posicionCursor = cmbProductos.SelectionStart;
            string filtro = NormalizarTexto(textoActual);

            DataTable dtFiltrado = dtProductos.Clone();

            foreach (DataRow fila in dtProductos.Rows)
            {
                string nombreProd = fila["Nombre"]?.ToString() ?? "";
                if (string.IsNullOrEmpty(filtro) || NormalizarTexto(nombreProd).Contains(filtro))
                {
                    dtFiltrado.ImportRow(fila);
                }
            }

            _actualizandoComboProductos = true;

            cmbProductos.DataSource = dtFiltrado;
            cmbProductos.DisplayMember = "Nombre";
            cmbProductos.ValueMember = "IdProducto";

            // Restauramos lo que escribió el usuario y la posición del cursor
            cmbProductos.Text = textoActual;
            cmbProductos.SelectionStart = Math.Min(posicionCursor, cmbProductos.Text.Length);
            cmbProductos.SelectionLength = 0;

            if (dtFiltrado.Rows.Count > 0 && !string.IsNullOrWhiteSpace(textoActual))
            {
                cmbProductos.DroppedDown = true;
                Cursor.Current = Cursors.Default;
            }

            _actualizandoComboProductos = false;
        }
    }
    
}
