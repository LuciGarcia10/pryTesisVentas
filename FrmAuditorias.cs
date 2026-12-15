using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Forms;

namespace pryTesisVentas
{
   
    public partial class FrmAuditorias : Form
    {
        private readonly string _connectionString = clsConsultas.cadena;
        private DataTable _dtAuditorias;
        private FiltroAuditoria _filtroActual = new FiltroAuditoria
        {
            FechaDesde = DateTime.Today.AddDays(-30),
            FechaHasta = DateTime.Today,
            Modulo = "Todos",
            Texto = string.Empty
        };
        public FrmAuditorias()
        {
            InitializeComponent();
        }

        private void FrmAuditorias_Load(object sender, EventArgs e)
        {
            ConfigurarGrilla();
            CargarAuditorias();
        }

        private void ConfigurarGrilla()
        {
            dgvAuditorias.AutoGenerateColumns = false;
            dgvAuditorias.ReadOnly = true;
            dgvAuditorias.AllowUserToAddRows = false;
            dgvAuditorias.AllowUserToDeleteRows = false;
            dgvAuditorias.MultiSelect = false;
            dgvAuditorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (dgvAuditorias.Columns.Contains("FechaHora"))
            {
                dgvAuditorias.Columns["FechaHora"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            }
        }

        private void CargarAuditorias()
        {
            try
            {
                _dtAuditorias = ClsAuditoria.ObtenerAuditorias(_connectionString);
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las auditorías: " + ex.Message,
                    "Auditoría", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            using (var frmFiltro = new FrmFiltroAuditorias(_filtroActual))
            {
                if (frmFiltro.ShowDialog(this) == DialogResult.OK && frmFiltro.Criterios != null)
                {
                    _filtroActual = frmFiltro.Criterios;
                    AplicarFiltro();
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            _filtroActual = new FiltroAuditoria
            {
                FechaDesde = DateTime.Today.AddDays(-30),
                FechaHasta = DateTime.Today,
                Modulo = "Todos",
                Texto = string.Empty
            };

            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            if (_dtAuditorias == null || _filtroActual == null) return;

            var filtros = new List<string>();

            string desdeSql = _filtroActual.FechaDesde.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string hastaExclusivaSql = _filtroActual.FechaHasta.Date.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            filtros.Add($"FechaHora >= #{desdeSql}# AND FechaHora < #{hastaExclusivaSql}#");

            if (!string.IsNullOrWhiteSpace(_filtroActual.Modulo) && _filtroActual.Modulo != "Todos")
            {
                string moduloEscapado = _filtroActual.Modulo.Trim().Replace("'", "''");
                filtros.Add($"Modulo = '{moduloEscapado}'");
            }

            if (!string.IsNullOrWhiteSpace(_filtroActual.Texto))
            {
                string texto = _filtroActual.Texto.Trim().Replace("'", "''");
                filtros.Add($@"
                    (NombreUsuario LIKE '%{texto}%' OR
                     Modulo LIKE '%{texto}%' OR
                     Accion LIKE '%{texto}%' OR
                     Entidad LIKE '%{texto}%' OR
                     IdRegistro LIKE '%{texto}%' OR
                     Detalle LIKE '%{texto}%' OR
                     ValorAnterior LIKE '%{texto}%' OR
                     ValorNuevo LIKE '%{texto}%')");
            }

            _dtAuditorias.DefaultView.RowFilter = string.Join(" AND ", filtros);
            dgvAuditorias.DataSource = _dtAuditorias.DefaultView;
        }

        private void btnEstadisticas_Click(object sender, EventArgs e)=> ClsNavegacion.Actual.Ir(new frmEstadisticas());

        private void btnUsuario_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new FrmPerfil());

        private void btnAyuda_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmAyuda());

        private void btnClientes_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmCuentasCorrientes());

        private void btnProductos_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmProductos());

        private void btnPedidos_Click(object sender, EventArgs e)=> ClsNavegacion.Actual.Ir(new frmPedidos());

        private void btnInicio_Click(object sender, EventArgs e)=> ClsNavegacion.Actual.Ir(new frmInicio());

        private void btnVentas_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmVentas());

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
    public class FiltroAuditoria
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public string Modulo { get; set; } = "Todos";
        public string Texto { get; set; } = string.Empty;
    }
}
