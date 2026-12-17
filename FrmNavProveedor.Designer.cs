namespace pryTesisVentas
{
    partial class FrmNavProveedor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LblUrlActual = new System.Windows.Forms.Label();
            this.BtnRegistrarComp = new System.Windows.Forms.Button();
            this.pctCerrar = new System.Windows.Forms.PictureBox();
            this.BtnRecargar = new System.Windows.Forms.Button();
            this.BtnAdelante = new System.Windows.Forms.Button();
            this.BtnAtras = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctCerrar)).BeginInit();
            this.SuspendLayout();
            // 
            // webView21
            // 
            this.webView21.AllowExternalDrop = true;
            this.webView21.CreationProperties = null;
            this.webView21.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView21.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webView21.Location = new System.Drawing.Point(0, 64);
            this.webView21.Name = "webView21";
            this.webView21.Size = new System.Drawing.Size(1000, 639);
            this.webView21.TabIndex = 0;
            this.webView21.ZoomFactor = 1D;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.BtnRegistrarComp);
            this.panel1.Controls.Add(this.pctCerrar);
            this.panel1.Controls.Add(this.LblUrlActual);
            this.panel1.Controls.Add(this.BtnRecargar);
            this.panel1.Controls.Add(this.BtnAdelante);
            this.panel1.Controls.Add(this.BtnAtras);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1000, 64);
            this.panel1.TabIndex = 1;
            // 
            // LblUrlActual
            // 
            this.LblUrlActual.BackColor = System.Drawing.Color.White;
            this.LblUrlActual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblUrlActual.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblUrlActual.Location = new System.Drawing.Point(187, 17);
            this.LblUrlActual.Name = "LblUrlActual";
            this.LblUrlActual.Size = new System.Drawing.Size(532, 27);
            this.LblUrlActual.TabIndex = 3;
            // 
            // BtnRegistrarComp
            // 
            this.BtnRegistrarComp.BackColor = System.Drawing.Color.DarkCyan;
            this.BtnRegistrarComp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnRegistrarComp.ForeColor = System.Drawing.Color.White;
            this.BtnRegistrarComp.Location = new System.Drawing.Point(740, 9);
            this.BtnRegistrarComp.Margin = new System.Windows.Forms.Padding(2);
            this.BtnRegistrarComp.Name = "BtnRegistrarComp";
            this.BtnRegistrarComp.Size = new System.Drawing.Size(192, 42);
            this.BtnRegistrarComp.TabIndex = 58;
            this.BtnRegistrarComp.Text = "Registrar comprobante";
            this.BtnRegistrarComp.UseVisualStyleBackColor = false;
            this.BtnRegistrarComp.Click += new System.EventHandler(this.BtnRegistrarComp_Click);
            // 
            // pctCerrar
            // 
            this.pctCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pctCerrar.Image = global::pryTesisVentas.Properties.Resources.cerrar;
            this.pctCerrar.Location = new System.Drawing.Point(952, 17);
            this.pctCerrar.Margin = new System.Windows.Forms.Padding(2);
            this.pctCerrar.Name = "pctCerrar";
            this.pctCerrar.Size = new System.Drawing.Size(28, 22);
            this.pctCerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctCerrar.TabIndex = 57;
            this.pctCerrar.TabStop = false;
            this.pctCerrar.Click += new System.EventHandler(this.pctCerrar_Click);
            // 
            // BtnRecargar
            // 
            this.BtnRecargar.Image = global::pryTesisVentas.Properties.Resources.recargar2;
            this.BtnRecargar.Location = new System.Drawing.Point(122, 12);
            this.BtnRecargar.Name = "BtnRecargar";
            this.BtnRecargar.Size = new System.Drawing.Size(49, 33);
            this.BtnRecargar.TabIndex = 2;
            this.BtnRecargar.UseVisualStyleBackColor = true;
            this.BtnRecargar.Click += new System.EventHandler(this.BtnRecargar_Click);
            // 
            // BtnAdelante
            // 
            this.BtnAdelante.Image = global::pryTesisVentas.Properties.Resources.flecha_adelante2;
            this.BtnAdelante.Location = new System.Drawing.Point(67, 12);
            this.BtnAdelante.Name = "BtnAdelante";
            this.BtnAdelante.Size = new System.Drawing.Size(49, 34);
            this.BtnAdelante.TabIndex = 1;
            this.BtnAdelante.UseVisualStyleBackColor = true;
            this.BtnAdelante.Click += new System.EventHandler(this.BtnAdelante_Click);
            // 
            // BtnAtras
            // 
            this.BtnAtras.Image = global::pryTesisVentas.Properties.Resources.flecha_atras2;
            this.BtnAtras.Location = new System.Drawing.Point(12, 13);
            this.BtnAtras.Name = "BtnAtras";
            this.BtnAtras.Size = new System.Drawing.Size(49, 34);
            this.BtnAtras.TabIndex = 0;
            this.BtnAtras.UseVisualStyleBackColor = true;
            this.BtnAtras.Click += new System.EventHandler(this.BtnAtras_Click);
            // 
            // FrmNavProveedor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 703);
            this.Controls.Add(this.webView21);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FrmNavProveedor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Navegador del proveedor";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmNavProveedor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pctCerrar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtnRecargar;
        private System.Windows.Forms.Button BtnAdelante;
        private System.Windows.Forms.Button BtnAtras;
        private System.Windows.Forms.Label LblUrlActual;
        private System.Windows.Forms.PictureBox pctCerrar;
        private System.Windows.Forms.Button BtnRegistrarComp;
    }
}