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
    public partial class FrmFiltroAuditorias : Form
    {
        public FiltroAuditoria Criterios { get; private set; }
        public FrmFiltroAuditorias()
        {
            InitializeComponent();
            CargarComboModulos();
            InicializarValoresPorDefecto();
        }

        public FrmFiltroAuditorias(FiltroAuditoria filtroActual) : this()
        {
            if (filtroActual == null) return;

            dtpDesde.Value = filtroActual.FechaDesde;
            dtpHasta.Value = filtroActual.FechaHasta;

            if (!string.IsNullOrWhiteSpace(filtroActual.Modulo))
            {
                int idx = cmbModulo.Items.IndexOf(filtroActual.Modulo);
                cmbModulo.SelectedIndex = idx >= 0 ? idx : 0;
            }

            txtTexto.Text = filtroActual.Texto ?? string.Empty;
            ActualizarPlaceholderTexto();
        }

        private void CargarComboModulos()
        {
            cmbModulo.Items.Clear();
            cmbModulo.Items.AddRange(new object[]
            {
                "Todos",
                "Login",
                "Stock",
                "Productos",
                "Ventas",
                "Pedidos",
                "Proveedores",
                "Usuarios"
            });
            cmbModulo.SelectedIndex = 0;
        }



        private void ActualizarPlaceholderTexto()
        {
            lblBuscarTexto.Visible = string.IsNullOrWhiteSpace(txtTexto.Text);
        }
        private void InicializarValoresPorDefecto()
        {
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            if (cmbModulo.Items.Count > 0) cmbModulo.SelectedIndex = 0;
            txtTexto.Clear();
            ActualizarPlaceholderTexto();
        }

        private void btnHoy_Click(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Today;
            dtpDesde.Value = hoy;
            dtpHasta.Value = hoy;
        }

        private void btnEstasemana_Click(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Today;
            int diasDesdeLunes = ((int)hoy.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            DateTime lunes = hoy.AddDays(-diasDesdeLunes);

            dtpDesde.Value = lunes;
            dtpHasta.Value = hoy;
        }

        private void btnEstemes_Click(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Today;
            dtpDesde.Value = new DateTime(hoy.Year, hoy.Month, 1);
            dtpHasta.Value = hoy;
        }

        private void lblResetearFecha_Click(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
        }

        private void lblResetearModulo_Click(object sender, EventArgs e)
        {
            if (cmbModulo.Items.Count > 0)
                cmbModulo.SelectedIndex = 0;
        }


        private void btnResetearTodo_Click(object sender, EventArgs e)
        {
            InicializarValoresPorDefecto();
        }

        private void btnAplicarFiltros_Click(object sender, EventArgs e)
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.",
                    "Filtro de fechas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Criterios = new FiltroAuditoria
            {
                FechaDesde = dtpDesde.Value.Date,
                FechaHasta = dtpHasta.Value.Date,
                Modulo = cmbModulo.SelectedItem?.ToString() ?? "Todos",
                Texto = txtTexto.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtTexto_TextChanged(object sender, EventArgs e)
        {
            ActualizarPlaceholderTexto();
        }

        private void lblBuscarTexto_Click(object sender, EventArgs e)
        {
            txtTexto.Focus();
        }

        private void lblResetearTexto_Click(object sender, EventArgs e)
        {
            txtTexto.Clear();
            ActualizarPlaceholderTexto();
            txtTexto.Focus();
        }

        private void FrmFiltroAuditorias_Load(object sender, EventArgs e)
        {

        }
    }
}
