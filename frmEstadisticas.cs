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


        private void AjustarGanancias()
        {
            Control fondo = crtGananciasMensuales.Parent;
            Control contenedor = lblBalance.Parent.Parent;   // el panel transparente
            Control zona = contenedor.Parent;

            // Achica el gráfico y su panel
            crtGananciasMensuales.Dock = DockStyle.None;
            crtGananciasMensuales.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            crtGananciasMensuales.Width = crtGananciasMensuales.Width * 3 / 4;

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

            //Seccion Clientes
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

            // LLAMADAS A LOS MÉTODOS DE CONFIGURACIÓN
            ConfigurarGraficoClientes();
            ConfigurarGraficoBarras();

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
    }

}
