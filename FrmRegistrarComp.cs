using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTesisVentas
{
    public partial class FrmRegistrarComp : Form
    {
        private readonly int _idProveedorInicial;
        public FrmRegistrarComp()
        {
            InitializeComponent();
        }
        public FrmRegistrarComp(int idProveedor) : this()
        {
            _idProveedorInicial = idProveedor;
        }

        private void FrmRegistrarComp_Load(object sender, EventArgs e)
        {
            dtpFechaPedido.Value = DateTime.Now;
            CargarProveedores();
        }

        private void CargarProveedores()
        {
            string sql = "SELECT IdProveedor, Nombre FROM dbo.Proveedores ORDER BY Nombre";

            try
            {
                using (var conexion = new SqlConnection(clsConsultas.cadena))
                using (var da = new SqlDataAdapter(sql, conexion))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    cmbProveedor.DataSource = null;
                    cmbProveedor.DisplayMember = "Nombre";
                    cmbProveedor.ValueMember = "IdProveedor";
                    cmbProveedor.DataSource = dt;

                    if (_idProveedorInicial > 0 &&
                        dt.AsEnumerable().Any(r => Convert.ToInt32(r["IdProveedor"]) == _idProveedorInicial))
                    {
                        cmbProveedor.SelectedValue = _idProveedorInicial;
                    }
                    else
                    {
                        cmbProveedor.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscarArchivo_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar comprobante del proveedor";
                ofd.Filter = "Comprobantes (*.pdf;*.csv;*.txt;*.png;*.jpg;*.jpeg)|*.pdf;*.csv;*.txt;*.png;*.jpg;*.jpeg|Todos los archivos (*.*)|*.*";

                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    txtArchivo.Text = ofd.FileName;
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArchivo.Text))
            {
                MessageBox.Show("Elegí el archivo del comprobante descargado.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbProveedor.SelectedIndex == -1 || cmbProveedor.SelectedValue == null ||
                !int.TryParse(cmbProveedor.SelectedValue.ToString(), out int idProveedor))
            {
                MessageBox.Show("Seleccioná un proveedor.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string textoTotal = txtTotal.Text.Trim().Replace(",", ".");
            if (!decimal.TryParse(textoTotal, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal total) || total < 0)
            {
                MessageBox.Show("Ingresá un total válido.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int nuevoId = InsertarPedidoDesdeComprobante(idProveedor, dtpFechaPedido.Value, total);

                MessageBox.Show($"Pedido N° {nuevoId} registrado correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el pedido: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private int InsertarPedidoDesdeComprobante(int idProveedor, DateTime fechaPedido, decimal total)
        {
            string sqlContexto = @"
            DECLARE @b VARBINARY(128) = CAST(@IdUsuario AS VARBINARY(4));
            SET CONTEXT_INFO @b;";

            string sqlInsert = @"
            INSERT INTO dbo.Pedidos (FechaPedido, FechaRecibido, Total, IdProveedor, IdEstado, DireccionEntrega)
            VALUES (@FechaPedido, NULL, @Total, @IdProveedor, 1, NULL);
            SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (var conexion = new SqlConnection(clsConsultas.cadena))
            {
                conexion.Open();

                using (var cmdCtx = new SqlCommand(sqlContexto, conexion))
                {
                    cmdCtx.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = ObtenerIdUsuarioSesion();
                    cmdCtx.ExecuteNonQuery();
                }

                using (var cmd = new SqlCommand(sqlInsert, conexion))
                {
                    cmd.Parameters.Add("@FechaPedido", SqlDbType.DateTime).Value = fechaPedido;
                    cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = total;
                    cmd.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = idProveedor;

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        private int ObtenerIdUsuarioSesion()
        {
            if (ClsSesionActual.IdUsuario.HasValue && ClsSesionActual.IdUsuario.Value > 0)
                return ClsSesionActual.IdUsuario.Value;

            return 1; // Fallback si no hay sesión activa
        }

    }
}
