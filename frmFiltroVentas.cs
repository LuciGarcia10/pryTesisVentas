using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTesisVentas
{
    public partial class frmFiltroVentas : Form
    {
        // Modo ventas (nuevo)
        internal List<VentaGrillaItem> listaVentasParaFiltrar;
        public List<VentaGrillaItem> listaVentasResultado { get; set; } = new List<VentaGrillaItem>();

        // Modo productos (compatibilidad temporal con frmProductos)
        internal List<Producto> listaParaFiltrar;
        public List<Producto> listaResultado { get; set; } = new List<Producto>();

        public frmFiltroVentas()
        {
            InitializeComponent();
        }

        private void btnHoy_Click(object sender, EventArgs e)
        {
            dtpDesde.Checked = true;
            dtpHasta.Checked = true;
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;
        }

        private void btnAplicarFiltros_Click(object sender, EventArgs e)
        {
            if (listaVentasParaFiltrar != null)
            {
                AplicarFiltrosVentas();
                return;
            }

            AplicarFiltrosProductos();
        }

        private void AplicarFiltrosVentas()
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;
            bool usarFechas = dtpDesde.Checked && dtpHasta.Checked;

            string filtroCuenta = cmbCategoria.Text != null ? cmbCategoria.Text.Trim().ToLowerInvariant() : "";
            bool filtrarCuenta = !string.IsNullOrEmpty(filtroCuenta)
                                 && filtroCuenta != "elegir categoría..."
                                 && filtroCuenta != "todas"
                                 && filtroCuenta != "todos";

            string texto = txtNombre.Text.Trim().ToLowerInvariant();
            bool filtrarTexto = !string.IsNullOrEmpty(texto)
                                && texto != "elegir el nombre..."
                                && texto != "escribir el nombre...";

            var filtradas = listaVentasParaFiltrar.Where(v =>
            {
                if (usarFechas)
                {
                    if (v.FechaVenta == DateTime.MinValue) return false;
                    if (v.FechaVenta.Date < desde || v.FechaVenta.Date > hasta) return false;
                }

                if (filtrarCuenta)
                {
                    if (filtroCuenta.Contains("sin cuenta"))
                    {
                        if (v.TieneCuentaCorriente) return false;
                    }
                    else if (filtroCuenta.Contains("deud") || filtroCuenta.Contains("mor"))
                    {
                        if (!v.TieneCuentaCorriente || v.Saldo <= 0m) return false;
                    }
                    else if (filtroCuenta.Contains("inact") || filtroCuenta.Contains("baja"))
                    {
                        string est = (v.EstadoCuenta ?? "").ToLowerInvariant();
                        if (!v.TieneCuentaCorriente || (!est.Contains("inact") && !est.Contains("baja"))) return false;
                    }
                    else if (filtroCuenta.Contains("activa") || filtroCuenta.Contains("cuenta corriente"))
                    {
                        if (!v.TieneCuentaCorriente) return false;
                    }
                }

                if (filtrarTexto)
                {
                    bool matchId = v.IdVenta.ToString().Contains(texto);
                    bool matchCliente = (v.ClienteNombre ?? "").ToLowerInvariant().Contains(texto);
                    bool matchDetalle = (v.Detalle ?? "").ToLowerInvariant().Contains(texto);
                    if (!matchId && !matchCliente && !matchDetalle) return false;
                }

                return true;
            }).ToList();

            this.listaVentasResultado = filtradas;

            frmVentas formVentas = Application.OpenForms["frmVentas"] as frmVentas;
            if (formVentas != null)
            {
                formVentas.MostrarVentasEnGrilla(filtradas);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void AplicarFiltrosProductos()
        {
            if (listaParaFiltrar == null) { this.Close(); return; }

            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;
            bool usarFechas = dtpDesde.Checked && dtpHasta.Checked;

            string catSeleccionada = cmbCategoria.Text != null ? cmbCategoria.Text.Trim() : "";
            bool filtrarPorCategoria = !string.IsNullOrEmpty(catSeleccionada)
                                       && !catSeleccionada.Equals("Elegir categoría...", StringComparison.OrdinalIgnoreCase)
                                       && !catSeleccionada.Equals("Todas", StringComparison.OrdinalIgnoreCase);

            string nombreBusqueda = txtNombre.Text.Trim().ToLower();
            bool filtrarPorNombre = !string.IsNullOrEmpty(nombreBusqueda)
                                    && nombreBusqueda != "elegir el nombre..."
                                    && nombreBusqueda != "escribir el nombre...";

            var listaFiltrada = listaParaFiltrar.Where(x =>
                (!usarFechas || (x.FechaVencimiento != DateTime.MinValue &&
                     x.FechaVencimiento.Date >= desde &&
                     x.FechaVencimiento.Date <= hasta)) &&
                (!filtrarPorCategoria || (x.Categoria != null && x.Categoria.Trim().Equals(catSeleccionada, StringComparison.OrdinalIgnoreCase))) &&
                (!filtrarPorNombre || (x.Nombre != null && x.Nombre.ToLower().Contains(nombreBusqueda)))
            ).ToList();

            this.listaResultado = listaFiltrada;

            frmProductos formProd = Application.OpenForms["frmProductos"] as frmProductos;
            if (formProd != null)
            {
                formProd.ActualizarGrilla(listaFiltrada);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnEstasemana_Click(object sender, EventArgs e)
        {
            // Semana de lunes a domingo
            DateTime hoy = DateTime.Today;
            int diasDesdeLunes = (7 + (int)hoy.DayOfWeek - (int)DayOfWeek.Monday) % 7;
            DateTime lunes = hoy.AddDays(-diasDesdeLunes);

            dtpDesde.Checked = true;
            dtpHasta.Checked = true;
            dtpDesde.Value = lunes;
            dtpHasta.Value = lunes.AddDays(6);
        }

        private void btnEstemes_Click(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Today;
            DateTime inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

            dtpDesde.Checked = true;
            dtpHasta.Checked = true;
            dtpDesde.Value = inicioMes;
            dtpHasta.Value = finMes;
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            lblNombre.Visible = txtNombre.Text.Trim().Length == 0;
        }

        private void lblNombre_Click(object sender, EventArgs e) => txtNombre.Focus();

        private void txtNombre_Enter(object sender, EventArgs e) => lblNombre.Visible = false;

        private void txtNombre_Leave(object sender, EventArgs e)
        {
            // Si sale del cuadro y NO escribió nada, mostramos el label de nuevo
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                lblNombre.Visible = true;
            }
        }

        private void frmFiltroVentas_Load(object sender, EventArgs e)
        {
            dtpDesde.ShowCheckBox = true;
            dtpHasta.ShowCheckBox = true;
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;
        }

        private void btnResetearTodo_Click(object sender, EventArgs e)
        {
            LimpiarTodosLosFiltros();

            if (listaVentasParaFiltrar != null)
            {
                this.listaVentasResultado = new List<VentaGrillaItem>(this.listaVentasParaFiltrar);
                frmVentas formVentas = Application.OpenForms["frmVentas"] as frmVentas;
                if (formVentas != null)
                    formVentas.MostrarVentasEnGrilla(this.listaVentasResultado);
            }
            else if (listaParaFiltrar != null)
            {
                this.listaResultado = new List<Producto>(this.listaParaFiltrar);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void LimpiarTodosLosFiltros()
        {
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;

            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;

            txtNombre.Clear();
        }

        private void lblResetearFecha_Click(object sender, EventArgs e)
        {
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;
        }

        private void lblResetearCategoria_Click(object sender, EventArgs e)
        {
            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
        }

        private void lblResetearNombre_Click(object sender, EventArgs e) => txtNombre.Clear();

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
