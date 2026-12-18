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
using System.IO;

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
            if(frmIngresar.RolSesion != "Administrador")
            {
                MessageBox.Show(
                    "No tiene los permisos necesarios para acceder a auditorías.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                this.Close();
                return;
            }
            ConfigurarGrilla();
            CargarAuditorias();
        }
        private static string EscaparRowFilter(string valor)
        {
            return (valor ?? string.Empty)
                .Trim()
                .Replace("'", "''")
                .Replace("[", "[[]");
        }
        private void ConfigurarGrilla()
        {
            dgvAuditorias.AutoGenerateColumns = false;
            dgvAuditorias.ReadOnly = true;
            dgvAuditorias.AllowUserToAddRows = false;
            dgvAuditorias.AllowUserToDeleteRows = false;
            dgvAuditorias.AllowUserToResizeRows = false;
            dgvAuditorias.MultiSelect = false;
            dgvAuditorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuditorias.RowHeadersVisible = false;

            // Fondo y bordes limpios
            dgvAuditorias.BackgroundColor = Color.White;
            dgvAuditorias.BorderStyle = BorderStyle.None;
            dgvAuditorias.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAuditorias.GridColor = Color.FromArgb(230, 235, 232);

            // Encabezados (clave para que no salgan blancos ni se pinte solo "ID")
            dgvAuditorias.EnableHeadersVisualStyles = false;
            dgvAuditorias.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvAuditorias.ColumnHeadersHeight = 40;
            dgvAuditorias.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(236, 245, 240);
            dgvAuditorias.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 70, 50);
            dgvAuditorias.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvAuditorias.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 245, 240);
            dgvAuditorias.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 70, 50);

            // Filas y celdas (soluciona el texto invisible)
            dgvAuditorias.RowTemplate.Height = 38;
            dgvAuditorias.DefaultCellStyle.BackColor = Color.White;
            dgvAuditorias.DefaultCellStyle.ForeColor = Color.FromArgb(40, 45, 42);
            dgvAuditorias.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvAuditorias.DefaultCellStyle.SelectionBackColor = Color.FromArgb(218, 240, 228);
            dgvAuditorias.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 60, 40);
            dgvAuditorias.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            // Filas alternas suaves para mejorar lectura
            dgvAuditorias.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 250);
            dgvAuditorias.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(40, 45, 42);

            // Distribuir columnas en todo el ancho de la grilla
            dgvAuditorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            AjustarColumnas();
        }
        private void AjustarColumnas()
        {
            if (dgvAuditorias.Columns.Contains("ClmAuditoria"))
            {
                dgvAuditorias.Columns["ClmAuditoria"].FillWeight = 8;
                dgvAuditorias.Columns["ClmAuditoria"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvAuditorias.Columns["ClmAuditoria"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvAuditorias.Columns.Contains("FechaHora"))
            {
                dgvAuditorias.Columns["FechaHora"].FillWeight = 18;
                dgvAuditorias.Columns["FechaHora"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            if (dgvAuditorias.Columns.Contains("NombreUsuario"))
                dgvAuditorias.Columns["NombreUsuario"].FillWeight = 16;

            if (dgvAuditorias.Columns.Contains("Modulo"))
                dgvAuditorias.Columns["Modulo"].FillWeight = 13;
            else if (dgvAuditorias.Columns.Contains("modulo"))
                dgvAuditorias.Columns["modulo"].FillWeight = 13;

            if (dgvAuditorias.Columns.Contains("Accion"))
                dgvAuditorias.Columns["Accion"].FillWeight = 15;

            if (dgvAuditorias.Columns.Contains("Entidad"))
                dgvAuditorias.Columns["Entidad"].FillWeight = 13;

            if (dgvAuditorias.Columns.Contains("Resumen"))
                dgvAuditorias.Columns["Resumen"].FillWeight = 32;
        }

        private void CargarAuditorias()
        {
            try
            {
                _dtAuditorias = ClsAuditoria.ObtenerAuditorias(_connectionString);

                if (_dtAuditorias != null && !_dtAuditorias.Columns.Contains("Resumen"))
                {
                    _dtAuditorias.Columns.Add("Resumen", typeof(string));

                    foreach (DataRow row in _dtAuditorias.Rows)
                    {
                        string detalle = row["Detalle"] != DBNull.Value ? row["Detalle"].ToString() : "";
                        string anterior = row["ValorAnterior"] != DBNull.Value ? row["ValorAnterior"].ToString() : "";
                        string nuevo = row["ValorNuevo"] != DBNull.Value ? row["ValorNuevo"].ToString() : "";

                        if (!string.IsNullOrWhiteSpace(anterior) || !string.IsNullOrWhiteSpace(nuevo))
                        {
                            row["Resumen"] = $"{detalle} ({anterior} → {nuevo})".Trim();
                        }
                        else
                        {
                            row["Resumen"] = detalle;
                        }
                    }
                }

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

            if (_dtAuditorias.Columns.Contains("FechaHora"))
            {
                string desdeSql = _filtroActual.FechaDesde.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                string hastaExclusivaSql = _filtroActual.FechaHasta.Date.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                filtros.Add($"FechaHora >= #{desdeSql}# AND FechaHora < #{hastaExclusivaSql}#");
            }

            if (_dtAuditorias.Columns.Contains("Modulo") &&
                !string.IsNullOrWhiteSpace(_filtroActual.Modulo) &&
                _filtroActual.Modulo != "Todos")
            {
                string moduloEscapado = EscaparRowFilter(_filtroActual.Modulo);
                filtros.Add($"Modulo = '{moduloEscapado}'");
            }

            if (!string.IsNullOrWhiteSpace(_filtroActual.Texto))
            {
                string texto = EscaparRowFilter(_filtroActual.Texto);
                var condicionesTexto = new List<string>();

                string[] columnasTexto =
                {
                "NombreUsuario",
                "Modulo",
                "Accion",
                "Entidad",
                "Detalle",
                "ValorAnterior",
                "ValorNuevo"
        };

                foreach (string col in columnasTexto)
                {
                    if (_dtAuditorias.Columns.Contains(col))
                    {
                        condicionesTexto.Add($"{col} LIKE '%{texto}%'");
                    }
                }

                if (_dtAuditorias.Columns.Contains("IdRegistro"))
                {
                    Type tipoId = _dtAuditorias.Columns["IdRegistro"].DataType;
                    if (tipoId == typeof(string))
                    {
                        condicionesTexto.Add($"IdRegistro LIKE '%{texto}%'");
                    }
                    else if (long.TryParse(_filtroActual.Texto.Trim(), out long idNum))
                    {
                        condicionesTexto.Add($"IdRegistro = {idNum}");
                    }
                }

                if (condicionesTexto.Count > 0)
                {
                    filtros.Add($"({string.Join(" OR ", condicionesTexto)})");
                }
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

        private void dgvAuditorias_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRowView drv = dgvAuditorias.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;

            string id = drv["IdAuditoria"]?.ToString() ?? "-";
            string fecha = drv["FechaHora"] != DBNull.Value
                ? Convert.ToDateTime(drv["FechaHora"]).ToString("dd/MM/yyyy HH:mm:ss")
                : "-";
            string usuario = drv["NombreUsuario"]?.ToString() ?? "-";
            string modulo = drv["Modulo"]?.ToString() ?? "-";
            string accion = drv["Accion"]?.ToString() ?? "-";
            string entidad = drv["Entidad"]?.ToString() ?? "-";
            string idReg = drv["IdRegistro"] != DBNull.Value && !string.IsNullOrWhiteSpace(drv["IdRegistro"].ToString())
                ? drv["IdRegistro"].ToString()
                : "-";
            string valAnterior = drv["ValorAnterior"] != DBNull.Value && !string.IsNullOrWhiteSpace(drv["ValorAnterior"].ToString())
                ? drv["ValorAnterior"].ToString()
                : "Sin valor previo";
            string valNuevo = drv["ValorNuevo"] != DBNull.Value && !string.IsNullOrWhiteSpace(drv["ValorNuevo"].ToString())
                ? drv["ValorNuevo"].ToString()
                : "Sin valor nuevo";
            string detalle = drv["Detalle"]?.ToString() ?? "-";

            string mensaje =
                $"Auditoría #{id}\n" +
                $"──────────────────────────────\n" +
                $"Fecha y hora: {fecha}\n" +
                $"Usuario: {usuario}\n" +
                $"Módulo: {modulo}\n" +
                $"Acción: {accion}\n" +
                $"Entidad: {entidad} (ID: {idReg})\n" +
                $"──────────────────────────────\n" +
                $"Valor anterior: {valAnterior}\n" +
                $"Valor nuevo: {valNuevo}\n" +
                $"──────────────────────────────\n" +
                $"Detalle:\n{detalle}";

            MessageBox.Show(mensaje, "Detalle de Auditoría", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExp_Click(object sender, EventArgs e)
        {
            if (dgvAuditorias.Rows.Count == 0)
            {
                MessageBox.Show("No hay registros para exportar.", "Exportar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Exportar auditorías a Excel";
                dialog.Filter = "Archivo CSV compatible con Excel (*.csv)|*.csv";
                dialog.FileName = $"Auditorias_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    ExportarDataGridViewACsv(dgvAuditorias, dialog.FileName);
                    MessageBox.Show("Auditorías exportadas correctamente.", "Exportar",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar las auditorías: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void ExportarDataGridViewACsv(DataGridView grid, string rutaArchivo)
        {
            const char separador = ';';
            var columnasVisibles = grid.Columns
             .Cast<DataGridViewColumn>()
             .Where(c => c.Visible && !(c is DataGridViewButtonColumn))
             .OrderBy(c => c.DisplayIndex)
             .ToList();


            var sb = new StringBuilder();

            // Encabezados
            sb.AppendLine(string.Join(separador.ToString(),
                columnasVisibles.Select(c => EscaparCsv(c.HeaderText, separador))));

            // Filas visibles (respeta el filtro activo en dgvAuditorias)
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow || !row.Visible)
                    continue;

                var celdas = columnasVisibles.Select(col =>
                {
                    object valor = row.Cells[col.Index].Value;
                    string texto = valor == null || valor == DBNull.Value
                        ? string.Empty
                        : valor is DateTime dt
                            ? dt.ToString("dd/MM/yyyy HH:mm", CultureInfo.GetCultureInfo("es-AR"))
                            : valor.ToString();

                    return EscaparCsv(texto, separador);
                });

                sb.AppendLine(string.Join(separador.ToString(), celdas));
            }

            // UTF-8 con BOM para que Excel abra bien tildes, ñ y °
            File.WriteAllText(rutaArchivo, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private static string EscaparCsv(string valor, char separador)
        {
            if (string.IsNullOrEmpty(valor))
                return "\"\"";

            string limpio = valor.Replace("\"", "\"\"");
            if (limpio.Contains(separador) || limpio.Contains('"') || limpio.Contains('\r') || limpio.Contains('\n'))
                return $"\"{limpio}\"";

            return limpio;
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
