using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace pryTesisVentas
{
    public partial class frmEstadisticas : Form
    {
        public frmEstadisticas()
        {
            InitializeComponent();
        }
        private void DesplazarSeccionesDebajo(Control pnlTop, int margen = 14)
        {
            Control refPedidos = this.Controls.Cast<Control>()
             .Where(c => c != pnlTop
                 && c.Visible
                 && c.Top >= pnlTop.Top
                 && c.Top < crtGananciasMensuales.Parent.Top)
            .OrderBy(c => c.Top)
            .FirstOrDefault();

            if (refPedidos == null) return;

            int objetivoTopPedidos = pnlTop.Bottom + margen;
            int deltaY = objetivoTopPedidos - refPedidos.Top;
            if (deltaY <= 0) return; // solo baja si hace falta, nunca acumula

            int corteY = refPedidos.Top - 2;
            foreach (Control c in this.Controls)
            {
                if (c == pnlTop) continue;
                if (c.Top >= corteY)
                    c.Top += deltaY;
            }
        }

        private bool _ajustandoLayout;

        private void ProgramarAjusteLayout()
        {
            if (!IsHandleCreated || _ajustandoLayout) return;

            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || _ajustandoLayout) return;
                _ajustandoLayout = true;
                try
                {
                    AjustarGanancias();
                }
                finally
                {
                    _ajustandoLayout = false;
                }
            }));
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ConfigurarGraficoTopProductos();
            ProgramarAjusteLayout();
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (WindowState != FormWindowState.Minimized)
                ProgramarAjusteLayout();
        }
        private int _anchoBaseGanancias = -1;
        private void AjustarGanancias()
        {
            Control fondo = crtGananciasMensuales.Parent;
            Control contenedor = lblBalance.Parent.Parent;   // el panel transparente
            Control zona = contenedor.Parent;

            // Achica el gráfico y su panel (sin acumular reducciones)
            if (_anchoBaseGanancias < 0)
                _anchoBaseGanancias = crtGananciasMensuales.Width;

            crtGananciasMensuales.Dock = DockStyle.None;
            crtGananciasMensuales.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            crtGananciasMensuales.Width = _anchoBaseGanancias * 3 / 4;

            fondo.Dock = DockStyle.None;
            fondo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            fondo.AutoSize = false;
            fondo.Width = crtGananciasMensuales.Right + 10;

            // Inicio: junto al gráfico. Fin: borde derecho de la ventana
            int inicio = zona.PointToClient(
                fondo.Parent.PointToScreen(new Point(fondo.Right + 10, 0))).X;
            int fin = zona.PointToClient(
                this.PointToScreen(new Point(this.ClientSize.Width - 15, 0))).X;

            // Estira el panel transparente
            contenedor.Dock = DockStyle.None;
            contenedor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            contenedor.AutoSize = false;
            contenedor.MaximumSize = Size.Empty;
            contenedor.SetBounds(inicio, contenedor.Top, fin - inicio, contenedor.Height);

            // Si es una tabla, la columna ocupa todo el ancho
            if (contenedor is TableLayoutPanel tabla && tabla.ColumnStyles.Count == 1)
                tabla.ColumnStyles[0] = new ColumnStyle(SizeType.Percent, 100);

            // Estira las tarjetas de adentro
            foreach (Control tarjeta in contenedor.Controls)
            {
                tarjeta.Dock = DockStyle.None;
                tarjeta.AutoSize = false;
                tarjeta.MaximumSize = Size.Empty;
                tarjeta.Left = 0;
                tarjeta.Width = contenedor.ClientSize.Width - tarjeta.Margin.Horizontal;
                tarjeta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            }

            // Sección Clientes
            Control cajaClientes = panel15;

            // El panel del círculo termina donde termina el de ganancias
            int finGrafico = pnlClintes.Parent.PointToClient(
                fondo.Parent.PointToScreen(new Point(fondo.Right, 0))).X;
            pnlClintes.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlClintes.Width = finGrafico - pnlClintes.Left;

            // La caja de las 2 tarjetas copia la posición y el ancho de la de arriba
            int x = cajaClientes.Parent.PointToClient(
                contenedor.Parent.PointToScreen(contenedor.Location)).X;
            cajaClientes.Dock = DockStyle.None;
            cajaClientes.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cajaClientes.AutoSize = false;
            cajaClientes.MaximumSize = Size.Empty;
            cajaClientes.SetBounds(x, cajaClientes.Top, contenedor.Width, cajaClientes.Height);

            if (cajaClientes is TableLayoutPanel t && t.ColumnStyles.Count == 1)
                t.ColumnStyles[0] = new ColumnStyle(SizeType.Percent, 100);

            // Estira las 2 tarjetas
            foreach (Control tarjeta in cajaClientes.Controls)
            {
                tarjeta.Dock = DockStyle.None;
                tarjeta.AutoSize = false;
                tarjeta.MaximumSize = Size.Empty;
                tarjeta.Left = 0;
                tarjeta.Width = cajaClientes.ClientSize.Width - tarjeta.Margin.Horizontal;
                tarjeta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            }

            // Sección Productos más vendidos (Top 5 / Top 10) sin scroll
            Control pnlTop = this.Controls.Find("pnlTopProductos", true).FirstOrDefault();
            if (pnlTop != null && pnlTop.Parent != null)
            {
                if (pnlTop is ScrollableControl scTop)
                {
                    scTop.AutoScroll = false;
                    scTop.AutoScrollMinSize = Size.Empty;
                }

                foreach (Control hijo in pnlTop.Controls)
                {
                    if (hijo is ScrollableControl scHijo)
                    {
                        scHijo.AutoScroll = false;
                        scHijo.AutoScrollMinSize = Size.Empty;
                    }
                }

                Control padreTop = pnlTop.Parent;
                int izqTop = padreTop.PointToClient(
                    pnlClintes.Parent.PointToScreen(new Point(pnlClintes.Left, 0))).X;
                int derTop = padreTop.PointToClient(
                    this.PointToScreen(new Point(this.ClientSize.Width - 15, 0))).X;

                pnlTop.Dock = DockStyle.None;
                pnlTop.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                pnlTop.AutoSize = false;
                pnlTop.MaximumSize = Size.Empty;

                int topCantidad = ObtenerTopSeleccionado();
                int altoDeseado = topCantidad >= 10 ? 210 : 175;
                pnlTop.SetBounds(izqTop, pnlTop.Top, Math.Max(300, derTop - izqTop), altoDeseado);

                Control chartTop = pnlTop.Controls.Find("chartTopProductos", true).FirstOrDefault();
                Control cmbTop = pnlTop.Controls.Find("cmbTopProductos", true).FirstOrDefault();

                int topActual = 8;

                Label lblTitulo = pnlTop.Controls
                    .OfType<Label>()
                    .FirstOrDefault(l => l.Text.IndexOf("Productos", StringComparison.OrdinalIgnoreCase) >= 0);

                if (lblTitulo != null)
                {
                    lblTitulo.AutoSize = true;
                    lblTitulo.Location = new Point(15, 6);
                    topActual = lblTitulo.Bottom + 4;
                }

                if (cmbTop != null)
                {
                    cmbTop.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    cmbTop.Location = new Point(15, topActual);
                    topActual = cmbTop.Bottom + 6;
                }

                if (chartTop != null)
                {
                    chartTop.Dock = DockStyle.None;
                    chartTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                    chartTop.SetBounds(
                        15,
                        topActual,
                        Math.Max(200, pnlTop.ClientSize.Width - 30),
                        Math.Max(105, pnlTop.ClientSize.Height - topActual - 6)
                    );
                }
                DesplazarSeccionesDebajo(pnlTop, 8);
            }
        }

        private void btnInicio_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmInicio());
        private void btnVentas_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmVentas());
        private void btnPedidos_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmPedidos());
        private void btnProductos_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmProductos());
        private void btnClientes_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmCuentasCorrientes());
        private void btnAyuda_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmAyuda());
        private void btnEstadisticas_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new frmEstadisticas());
        private void btnPerfil_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new FrmPerfil());

        private void frmEstadisticas_Load(object sender, EventArgs e)
        {
            ClsNavegacion.AplicarPermisosMenu(pnlEstadisticas, pnlAuditoria);
            if (frmIngresar.RolSesion != "Administrador")
            {
                MessageBox.Show("No tiene los permisos necesarios para acceder a estadísticas.",
                                "Acceso denegado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // FUNDAMENTAL: Detiene el renderizado fallido en el editor de Visual Studio
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            // CARGA DE INDICADORES SUPERIORES DESDE LA CLASE CONSULTAS
            try
            {
                // GANANCIAS (Mes Actual)
                decimal gananciasMes = clsConsultas.ObtenerGananciasMesActual();
                if (gananciasMes >= 1000)
                    lblGanancias.Text = "$" + (gananciasMes / 1000).ToString("N1") + "k";
                else
                    lblGanancias.Text = gananciasMes.ToString("C0");

                // BALANCE (Ventas - Compras)
                decimal balanceTotal = clsConsultas.ObtenerBalanceTotal();
                if (Math.Abs(balanceTotal) >= 1000)
                    lblBalance.Text = "$" + (balanceTotal / 1000).ToString("N1") + "k";
                else
                    lblBalance.Text = balanceTotal.ToString("C0");

                // Color del Balance
                lblBalance.ForeColor = (balanceTotal < 0) ? Color.Red : Color.FromArgb(64, 64, 64);

                // PEDIDOS TOTALES
                decimal cantPedidos = clsConsultas.ObtenerTotalVentas();
                if (cantPedidos >= 1000)
                    lblPedidosTotales.Text = (cantPedidos / 1000).ToString("N1") + "k";
                else
                    lblPedidosTotales.Text = cantPedidos.ToString("N0");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al cargar indicadores: " + ex.Message);
            }

            // AJUSTE DE CONTENEDORES (UI)
            Control contenedor = chartClientes.Parent;
            if (contenedor != null)
            {
                contenedor.Height = 220;
                if (contenedor is Panel) ((Panel)contenedor).AutoScroll = false;
            }

            chartClientes.Location = new Point(10, 10);
            chartClientes.Size = new Size(200, 200);

            // CONFIGURAR SELECTOR TOP 5 / TOP 10
            var cmbTop = this.Controls.Find("cmbTopProductos", true).FirstOrDefault() as ComboBox;
            if (cmbTop != null)
            {
                if (cmbTop.Items.Count == 0)
                {
                    cmbTop.Items.Add("Top 5");
                    cmbTop.Items.Add("Top 10");
                }
                cmbTop.SelectedIndexChanged -= cmbTopProductos_SelectedIndexChanged;
                cmbTop.SelectedIndexChanged += cmbTopProductos_SelectedIndexChanged;
                if (cmbTop.SelectedIndex == -1)
                    cmbTop.SelectedIndex = 0;
            }

            // LLAMADAS A LOS MÉTODOS DE CONFIGURACIÓN
            ConfigurarGraficoClientes();
            ConfigurarGraficoBarras();
            ConfigurarGraficoTopProductos();

            // El botón no escala las imágenes, así que la achicamos a 24x24
            using (var icono = Properties.Resources.Estadisticas)
            {
                btnEstadisticas.Image = new Bitmap(icono, new Size(24, 24));
            }
            btnEstadisticas.ImageAlign = ContentAlignment.MiddleLeft;
            btnEstadisticas.TextImageRelation = TextImageRelation.Overlay;

            // Ancho suficiente para que entre la leyenda
            pnlClintes.Width = 500;
            this.BeginInvoke(new Action(AjustarGanancias));
        }

        private void ConfigurarGraficoBarras()
        {
            crtGananciasMensuales.Series.Clear();
            crtGananciasMensuales.Titles.Clear();

            var serieGanancias = crtGananciasMensuales.Series.Add("Ganancias");
            serieGanancias.ChartType = SeriesChartType.Column;

            string[] meses = { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
            double[] valores = { 45, 52, 68, 50, 40, 52, 58, 95, 70, 62, 48, 65 };

            for (int i = 0; i < meses.Length; i++)
            {
                int p = serieGanancias.Points.AddXY(meses[i], valores[i]);
                // Color verde DigitalFarma destacado en Agosto, celeste suave para los demás
                serieGanancias.Points[p].Color = (meses[i] == "Ago") ? Color.FromArgb(0, 182, 147) : Color.FromArgb(220, 243, 239);
            }

            // ESTILIZADO DE EJES (Saca las líneas grises molestas del fondo)
            if (crtGananciasMensuales.ChartAreas.Count > 0)
            {
                var areaBarras = crtGananciasMensuales.ChartAreas[0];
                areaBarras.AxisX.MajorGrid.Enabled = false; // Quita las líneas verticales
                areaBarras.AxisY.MajorGrid.LineColor = Color.FromArgb(240, 240, 240); // Líneas horizontales muy suaves
                areaBarras.AxisX.Interval = 1;
                areaBarras.BackColor = Color.White;
            }
        }
        public void HacerCirculo(Control control)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(0, 0, control.Width, control.Height);
            control.Region = new Region(gp);
        }
        private void ConfigurarGraficoClientes()
        {
            chartClientes.Series.Clear();
            chartClientes.Legends.Clear();
            chartClientes.Titles.Clear();

            var serie = new Series("ClientesNuevos");
            serie.ChartType = SeriesChartType.Doughnut;

            // Tus valores simulados
            serie.Points.AddY(15);
            serie.Points.AddY(20);
            serie.Points.AddY(65);

            serie.Points[0].Color = Color.FromArgb(236, 0, 140);   // Rosa fucsia
            serie.Points[1].Color = Color.FromArgb(124, 77, 255);  // Violeta
            serie.Points[2].Color = Color.FromArgb(240, 240, 250);  // Gris/Azulado base muy suave

            serie["PieStartAngle"] = "270";
            serie["DoughnutRadius"] = "60"; // Ajustado para que el centro no ahogue al label
            serie["PieLabelStyle"] = "Disabled";
            serie.BorderWidth = 0;
            chartClientes.Series.Add(serie);

            if (chartClientes.ChartAreas.Count > 0)
            {
                var chartArea = chartClientes.ChartAreas[0];
                chartArea.BackColor = Color.Transparent;

                // Restablecemos el cálculo automático nativo para eliminar la excepción visual
                chartArea.Position.Auto = true;
                chartArea.InnerPlotPosition.Auto = true;
            }

            // CONFIGURACIÓN DEL TEXTO CENTRAL (Etiqueta flotante)
            if (lbl15 != null)
            {
                lbl15.Parent = chartClientes;
                lbl15.BackColor = Color.White;
                lbl15.Text = "15%\r\nNuevos";
                lbl15.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lbl15.ForeColor = Color.FromArgb(64, 64, 64);
                lbl15.TextAlign = ContentAlignment.MiddleCenter;

                // Reducimos levemente el tamaño para que encaje perfecto en el centro de la dona sin solapar los bordes
                lbl15.Size = new Size(75, 75);

                // Centrado exacto matemático relativo al Chart control
                lbl15.Location = new Point(
                    (chartClientes.Width - lbl15.Width) / 2,
                    (chartClientes.Height - lbl15.Height) / 2
                );

                lbl15.BringToFront();
                HacerCirculo(lbl15);
            }
            chartClientes.Invalidate();
        }

        // Método para refrescar todos los números y gráficos
        private void ActualizarDatos()
        {
            try
            {
                // 1. REFRESCAR INDICADORES DESDE LA BASE DE DATOS
                decimal gananciasMes = clsConsultas.ObtenerGananciasMesActual();
                if (gananciasMes >= 1000)
                    lblGanancias.Text = "$" + (gananciasMes / 1000).ToString("N1") + "k";
                else
                    lblGanancias.Text = gananciasMes.ToString("C0");

                decimal balanceTotal = clsConsultas.ObtenerBalanceTotal();
                if (Math.Abs(balanceTotal) >= 1000)
                    lblBalance.Text = "$" + (balanceTotal / 1000).ToString("N1") + "k";
                else
                    lblBalance.Text = balanceTotal.ToString("C0");

                lblBalance.ForeColor = (balanceTotal < 0) ? Color.Red : Color.FromArgb(64, 64, 64);

                decimal cantPedidos = clsConsultas.ObtenerTotalVentas();
                if (cantPedidos >= 1000)
                    lblPedidosTotales.Text = (cantPedidos / 1000).ToString("N1") + "k";
                else
                    lblPedidosTotales.Text = cantPedidos.ToString("N0");

                // 2. REFRESCAR GRÁFICOS
                ConfigurarGraficoClientes();
                ConfigurarGraficoBarras();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar los datos en tiempo real: " + ex.Message);
            }
        }

        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            // Cada 1 minuto el reloj va a ejecutar esto automáticamente
            ActualizarDatos();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            ActualizarDatos();
        }

        private void pctCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAuditoria_Click(object sender, EventArgs e) => ClsNavegacion.Actual.Ir(new FrmAuditorias());

        private void ConfigurarGraficoTopProductos()
        {
            var chartTop = this.Controls.Find("chartTopProductos", true).FirstOrDefault() as Chart;
            if (chartTop == null) return;

            int top = ObtenerTopSeleccionado();

            chartTop.Series.Clear();
            chartTop.Legends.Clear();
            chartTop.Titles.Clear();

            var serie = new Series("TopProductos");
            serie.ChartType = SeriesChartType.Bar;
            serie.IsValueShownAsLabel = true;
            serie.LabelFormat = "N0";
            serie.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            serie.LabelForeColor = Color.FromArgb(64, 64, 64);

            DataTable dt = null;
            try
            {
                dt = clsConsultas.ObtenerTopProductosMasVendidos(top);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener top productos: " + ex.Message);
            }

            var dgvTop = this.Controls.Find("dgvTopProductos", true).FirstOrDefault() as DataGridView;

            if (dt != null && dt.Rows.Count > 0)
            {
                var filas = dt.AsEnumerable().Reverse().ToList();
                int total = filas.Count;

                for (int i = 0; i < total; i++)
                {
                    string nombre = filas[i]["Producto"].ToString();
                    double cantidad = Convert.ToDouble(filas[i]["UnidadesVendidas"]);

                    int idx = serie.Points.AddXY(nombre, cantidad);
                    bool esPrimero = (i == total - 1);
                    serie.Points[idx].Color = esPrimero
                        ? Color.FromArgb(0, 182, 147)
                        : Color.FromArgb(220, 243, 239);
                }

                if (dgvTop != null)
                    dgvTop.DataSource = dt;
            }
            else
            {
                serie.Points.AddXY("Sin datos", 0);
                if (dgvTop != null)
                    dgvTop.DataSource = null;
            }

            chartTop.Series.Add(serie);

            if (chartTop.ChartAreas.Count > 0)
            {
                var area = chartTop.ChartAreas[0];
                area.BackColor = Color.White;

                // Nombres de productos (eje de categorías en Bar)
                area.AxisX.MajorGrid.Enabled = false;
                area.AxisX.Interval = 1;
                area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8);

                // Valores / unidades vendidas (eje numérico en Bar)
                area.AxisY.MajorGrid.LineColor = Color.FromArgb(240, 240, 240);
                area.AxisY.LabelStyle.Enabled = true;
                area.AxisY.MajorTickMark.Enabled = true;
                area.AxisY.LabelStyle.Format = "N0";
                area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8);

                // Aprovecha mejor el alto reducido dejando aire abajo para los números
                area.Position.Auto = false;
                area.Position = new ElementPosition(0, 0, 100, 100);
                area.InnerPlotPosition.Auto = false;
                area.InnerPlotPosition = new ElementPosition(24, 4, 74, 78);
            }

            chartTop.Invalidate();
        }

        private int ObtenerTopSeleccionado()
        {
            var cmbTop = this.Controls.Find("cmbTopProductos", true).FirstOrDefault() as ComboBox;
            if (cmbTop != null && cmbTop.SelectedItem?.ToString() == "Top 10")
                return 10;

            return 5;
        }
        private void cmbTopProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConfigurarGraficoTopProductos();
        }
    }

}
