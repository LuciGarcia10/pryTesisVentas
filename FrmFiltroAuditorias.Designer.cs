namespace pryTesisVentas
{
    partial class FrmFiltroAuditorias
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
            this.lblBuscarTexto = new System.Windows.Forms.Label();
            this.txtTexto = new System.Windows.Forms.TextBox();
            this.lblResetearTexto = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblResetearModulo = new System.Windows.Forms.Label();
            this.LblModulo = new System.Windows.Forms.Label();
            this.cmbModulo = new System.Windows.Forms.ComboBox();
            this.btnResetearTodo = new System.Windows.Forms.Button();
            this.btnAplicarFiltros = new System.Windows.Forms.Button();
            this.btnEstemes = new System.Windows.Forms.Button();
            this.btnEstasemana = new System.Windows.Forms.Button();
            this.btnHoy = new System.Windows.Forms.Button();
            this.lblHasta = new System.Windows.Forms.Label();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblResetearFecha = new System.Windows.Forms.Label();
            this.lblRangoFecha = new System.Windows.Forms.Label();
            this.lblFiltrarPor = new System.Windows.Forms.Label();
            this.pctCerrar = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pctCerrar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBuscarTexto
            // 
            this.lblBuscarTexto.AutoSize = true;
            this.lblBuscarTexto.BackColor = System.Drawing.Color.White;
            this.lblBuscarTexto.Location = new System.Drawing.Point(19, 287);
            this.lblBuscarTexto.Name = "lblBuscarTexto";
            this.lblBuscarTexto.Size = new System.Drawing.Size(295, 28);
            this.lblBuscarTexto.TabIndex = 92;
            this.lblBuscarTexto.Text = "Buscar usuario, acción o detalle...";
            this.lblBuscarTexto.Click += new System.EventHandler(this.lblBuscarTexto_Click);
            // 
            // txtTexto
            // 
            this.txtTexto.Location = new System.Drawing.Point(17, 280);
            this.txtTexto.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTexto.Multiline = true;
            this.txtTexto.Name = "txtTexto";
            this.txtTexto.Size = new System.Drawing.Size(330, 30);
            this.txtTexto.TabIndex = 91;
            this.txtTexto.TextChanged += new System.EventHandler(this.txtTexto_TextChanged);
            // 
            // lblResetearTexto
            // 
            this.lblResetearTexto.AutoSize = true;
            this.lblResetearTexto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResetearTexto.Location = new System.Drawing.Point(263, 249);
            this.lblResetearTexto.Name = "lblResetearTexto";
            this.lblResetearTexto.Size = new System.Drawing.Size(94, 28);
            this.lblResetearTexto.TabIndex = 90;
            this.lblResetearTexto.Text = "Resetear";
            this.lblResetearTexto.Click += new System.EventHandler(this.lblResetearTexto_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(16, 252);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(157, 28);
            this.label5.TabIndex = 89;
            this.label5.Text = "Usuario / Texto";
            // 
            // lblResetearModulo
            // 
            this.lblResetearModulo.AutoSize = true;
            this.lblResetearModulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResetearModulo.Location = new System.Drawing.Point(263, 176);
            this.lblResetearModulo.Name = "lblResetearModulo";
            this.lblResetearModulo.Size = new System.Drawing.Size(94, 28);
            this.lblResetearModulo.TabIndex = 88;
            this.lblResetearModulo.Text = "Resetear";
            this.lblResetearModulo.Click += new System.EventHandler(this.lblResetearModulo_Click);
            // 
            // LblModulo
            // 
            this.LblModulo.AutoSize = true;
            this.LblModulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblModulo.Location = new System.Drawing.Point(13, 179);
            this.LblModulo.Name = "LblModulo";
            this.LblModulo.Size = new System.Drawing.Size(85, 28);
            this.LblModulo.TabIndex = 87;
            this.LblModulo.Text = "Módulo";
            // 
            // cmbModulo
            // 
            this.cmbModulo.FormattingEnabled = true;
            this.cmbModulo.Items.AddRange(new object[] {
            "Todos",
            "Stock",
            "Pedidos",
            "Productos",
            "Proveedores",
            "Usuarios"});
            this.cmbModulo.Location = new System.Drawing.Point(16, 207);
            this.cmbModulo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbModulo.Name = "cmbModulo";
            this.cmbModulo.Size = new System.Drawing.Size(331, 36);
            this.cmbModulo.TabIndex = 86;
            this.cmbModulo.Text = "Elegir módulo...";
            // 
            // btnResetearTodo
            // 
            this.btnResetearTodo.BackColor = System.Drawing.Color.LightCyan;
            this.btnResetearTodo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetearTodo.ForeColor = System.Drawing.Color.Black;
            this.btnResetearTodo.Location = new System.Drawing.Point(182, 319);
            this.btnResetearTodo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnResetearTodo.Name = "btnResetearTodo";
            this.btnResetearTodo.Size = new System.Drawing.Size(140, 44);
            this.btnResetearTodo.TabIndex = 85;
            this.btnResetearTodo.Text = "Resetear todo";
            this.btnResetearTodo.UseVisualStyleBackColor = false;
            this.btnResetearTodo.Click += new System.EventHandler(this.btnResetearTodo_Click);
            // 
            // btnAplicarFiltros
            // 
            this.btnAplicarFiltros.BackColor = System.Drawing.Color.Teal;
            this.btnAplicarFiltros.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAplicarFiltros.ForeColor = System.Drawing.Color.White;
            this.btnAplicarFiltros.Location = new System.Drawing.Point(22, 319);
            this.btnAplicarFiltros.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAplicarFiltros.Name = "btnAplicarFiltros";
            this.btnAplicarFiltros.Size = new System.Drawing.Size(139, 44);
            this.btnAplicarFiltros.TabIndex = 84;
            this.btnAplicarFiltros.Text = "Aplicar Filtros";
            this.btnAplicarFiltros.UseVisualStyleBackColor = false;
            this.btnAplicarFiltros.Click += new System.EventHandler(this.btnAplicarFiltros_Click);
            // 
            // btnEstemes
            // 
            this.btnEstemes.Location = new System.Drawing.Point(238, 125);
            this.btnEstemes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEstemes.Name = "btnEstemes";
            this.btnEstemes.Size = new System.Drawing.Size(96, 41);
            this.btnEstemes.TabIndex = 83;
            this.btnEstemes.Text = "Este mes";
            this.btnEstemes.UseVisualStyleBackColor = true;
            this.btnEstemes.Click += new System.EventHandler(this.btnEstemes_Click);
            // 
            // btnEstasemana
            // 
            this.btnEstasemana.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEstasemana.Location = new System.Drawing.Point(126, 125);
            this.btnEstasemana.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEstasemana.Name = "btnEstasemana";
            this.btnEstasemana.Size = new System.Drawing.Size(107, 41);
            this.btnEstasemana.TabIndex = 82;
            this.btnEstasemana.Text = "Esta semana";
            this.btnEstasemana.UseVisualStyleBackColor = true;
            this.btnEstasemana.Click += new System.EventHandler(this.btnEstasemana_Click);
            // 
            // btnHoy
            // 
            this.btnHoy.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHoy.Location = new System.Drawing.Point(16, 125);
            this.btnHoy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHoy.Name = "btnHoy";
            this.btnHoy.Size = new System.Drawing.Size(96, 41);
            this.btnHoy.TabIndex = 81;
            this.btnHoy.Text = "Hoy";
            this.btnHoy.UseVisualStyleBackColor = true;
            this.btnHoy.Click += new System.EventHandler(this.btnHoy_Click);
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Location = new System.Drawing.Point(196, 70);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(61, 28);
            this.lblHasta.TabIndex = 80;
            this.lblHasta.Text = "Hasta";
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.Location = new System.Drawing.Point(13, 71);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(66, 28);
            this.lblDesde.TabIndex = 79;
            this.lblDesde.Text = "Desde";
            // 
            // dtpHasta
            // 
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(182, 89);
            this.dtpHasta.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(166, 33);
            this.dtpHasta.TabIndex = 78;
            // 
            // dtpDesde
            // 
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(16, 89);
            this.dtpDesde.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(156, 33);
            this.dtpDesde.TabIndex = 77;
            // 
            // lblResetearFecha
            // 
            this.lblResetearFecha.AutoSize = true;
            this.lblResetearFecha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResetearFecha.ForeColor = System.Drawing.Color.Teal;
            this.lblResetearFecha.Location = new System.Drawing.Point(263, 44);
            this.lblResetearFecha.Name = "lblResetearFecha";
            this.lblResetearFecha.Size = new System.Drawing.Size(94, 28);
            this.lblResetearFecha.TabIndex = 76;
            this.lblResetearFecha.Text = "Resetear";
            this.lblResetearFecha.Click += new System.EventHandler(this.lblResetearFecha_Click);
            // 
            // lblRangoFecha
            // 
            this.lblRangoFecha.AutoSize = true;
            this.lblRangoFecha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRangoFecha.Location = new System.Drawing.Point(12, 44);
            this.lblRangoFecha.Name = "lblRangoFecha";
            this.lblRangoFecha.Size = new System.Drawing.Size(161, 28);
            this.lblRangoFecha.TabIndex = 75;
            this.lblRangoFecha.Text = "Rango de Fecha";
            // 
            // lblFiltrarPor
            // 
            this.lblFiltrarPor.AutoSize = true;
            this.lblFiltrarPor.Location = new System.Drawing.Point(13, 12);
            this.lblFiltrarPor.Name = "lblFiltrarPor";
            this.lblFiltrarPor.Size = new System.Drawing.Size(103, 28);
            this.lblFiltrarPor.TabIndex = 74;
            this.lblFiltrarPor.Text = "Filtrar por:";
            // 
            // pctCerrar
            // 
            this.pctCerrar.Image = global::pryTesisVentas.Properties.Resources.cerrar;
            this.pctCerrar.Location = new System.Drawing.Point(321, 7);
            this.pctCerrar.Margin = new System.Windows.Forms.Padding(2);
            this.pctCerrar.Name = "pctCerrar";
            this.pctCerrar.Size = new System.Drawing.Size(28, 22);
            this.pctCerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctCerrar.TabIndex = 93;
            this.pctCerrar.TabStop = false;
            this.pctCerrar.Click += new System.EventHandler(this.pctCerrar_Click);
            // 
            // FrmFiltroAuditorias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 386);
            this.Controls.Add(this.pctCerrar);
            this.Controls.Add(this.lblBuscarTexto);
            this.Controls.Add(this.txtTexto);
            this.Controls.Add(this.lblResetearTexto);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblResetearModulo);
            this.Controls.Add(this.LblModulo);
            this.Controls.Add(this.cmbModulo);
            this.Controls.Add(this.btnResetearTodo);
            this.Controls.Add(this.btnAplicarFiltros);
            this.Controls.Add(this.btnEstemes);
            this.Controls.Add(this.btnEstasemana);
            this.Controls.Add(this.btnHoy);
            this.Controls.Add(this.lblHasta);
            this.Controls.Add(this.lblDesde);
            this.Controls.Add(this.dtpHasta);
            this.Controls.Add(this.dtpDesde);
            this.Controls.Add(this.lblResetearFecha);
            this.Controls.Add(this.lblRangoFecha);
            this.Controls.Add(this.lblFiltrarPor);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmFiltroAuditorias";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmFiltroAuditorias";
            this.Load += new System.EventHandler(this.FrmFiltroAuditorias_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pctCerrar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pctCerrar;
        private System.Windows.Forms.Label lblBuscarTexto;
        private System.Windows.Forms.TextBox txtTexto;
        private System.Windows.Forms.Label lblResetearTexto;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblResetearModulo;
        private System.Windows.Forms.Label LblModulo;
        private System.Windows.Forms.ComboBox cmbModulo;
        private System.Windows.Forms.Button btnResetearTodo;
        private System.Windows.Forms.Button btnAplicarFiltros;
        private System.Windows.Forms.Button btnEstemes;
        private System.Windows.Forms.Button btnEstasemana;
        private System.Windows.Forms.Button btnHoy;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblResetearFecha;
        private System.Windows.Forms.Label lblRangoFecha;
        private System.Windows.Forms.Label lblFiltrarPor;
    }
}