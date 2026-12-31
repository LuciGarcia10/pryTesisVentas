namespace pryTesisVentas
{
    partial class frmAñadirVenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAñadirVenta));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblProducto = new System.Windows.Forms.Label();
            this.lblVentas = new System.Windows.Forms.Label();
            this.pnlBuscar = new System.Windows.Forms.Panel();
            this.lblBuscarArriba = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.pctBuscar = new System.Windows.Forms.PictureBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnAñadiraVentas = new System.Windows.Forms.Button();
            this.pnlVentasdeProductos = new System.Windows.Forms.Panel();
            this.txtPrecioTotal = new System.Windows.Forms.TextBox();
            this.lblPrecioTotal = new System.Windows.Forms.Label();
            this.dgvCompras = new System.Windows.Forms.DataGridView();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnCobrar = new System.Windows.Forms.Button();
            this.pctCerrar = new System.Windows.Forms.PictureBox();
            this.lblNombreCliente = new System.Windows.Forms.Label();
            this.pnlNombreCliente = new System.Windows.Forms.Panel();
            this.lblCliente = new System.Windows.Forms.Label();
            this.txtNomClie = new System.Windows.Forms.TextBox();
            this.pctBuscarCliente = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlBuscar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctBuscar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.pnlVentasdeProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompras)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCerrar)).BeginInit();
            this.pnlNombreCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctBuscarCliente)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(5, 7);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(28, 27);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(37, 10);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(109, 21);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Añadir Venta";
            // 
            // lblProducto
            // 
            this.lblProducto.AutoSize = true;
            this.lblProducto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProducto.Location = new System.Drawing.Point(25, 140);
            this.lblProducto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(64, 17);
            this.lblProducto.TabIndex = 2;
            this.lblProducto.Text = "Producto";
            // 
            // lblVentas
            // 
            this.lblVentas.AutoSize = true;
            this.lblVentas.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVentas.Location = new System.Drawing.Point(254, 65);
            this.lblVentas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVentas.Name = "lblVentas";
            this.lblVentas.Size = new System.Drawing.Size(43, 17);
            this.lblVentas.TabIndex = 3;
            this.lblVentas.Text = "Venta";
            // 
            // pnlBuscar
            // 
            this.pnlBuscar.BackColor = System.Drawing.SystemColors.HighlightText;
            this.pnlBuscar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pnlBuscar.Controls.Add(this.lblBuscarArriba);
            this.pnlBuscar.Controls.Add(this.txtBuscar);
            this.pnlBuscar.Controls.Add(this.pctBuscar);
            this.pnlBuscar.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlBuscar.Location = new System.Drawing.Point(26, 164);
            this.pnlBuscar.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlBuscar.Name = "pnlBuscar";
            this.pnlBuscar.Size = new System.Drawing.Size(211, 25);
            this.pnlBuscar.TabIndex = 15;
            // 
            // lblBuscarArriba
            // 
            this.lblBuscarArriba.AutoSize = true;
            this.lblBuscarArriba.BackColor = System.Drawing.Color.Transparent;
            this.lblBuscarArriba.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lblBuscarArriba.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.lblBuscarArriba.Location = new System.Drawing.Point(2, 5);
            this.lblBuscarArriba.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBuscarArriba.Name = "lblBuscarArriba";
            this.lblBuscarArriba.Size = new System.Drawing.Size(41, 13);
            this.lblBuscarArriba.TabIndex = 18;
            this.lblBuscarArriba.Text = "Buscar";
            // 
            // txtBuscar
            // 
            this.txtBuscar.BackColor = System.Drawing.Color.White;
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscar.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.txtBuscar.Location = new System.Drawing.Point(0, 4);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(130, 15);
            this.txtBuscar.TabIndex = 9;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            this.txtBuscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBuscar_KeyDown);
            // 
            // pctBuscar
            // 
            this.pctBuscar.Image = ((System.Drawing.Image)(resources.GetObject("pctBuscar.Image")));
            this.pctBuscar.Location = new System.Drawing.Point(187, 0);
            this.pctBuscar.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pctBuscar.Name = "pctBuscar";
            this.pctBuscar.Size = new System.Drawing.Size(24, 26);
            this.pctBuscar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctBuscar.TabIndex = 11;
            this.pctBuscar.TabStop = false;
            this.pctBuscar.Click += new System.EventHandler(this.pctBuscar_Click);
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(27, 214);
            this.lblCantidad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(63, 17);
            this.lblCantidad.TabIndex = 16;
            this.lblCantidad.Text = "Cantidad";
            // 
            // numCantidad
            // 
            this.numCantidad.Location = new System.Drawing.Point(94, 212);
            this.numCantidad.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(93, 25);
            this.numCantidad.TabIndex = 18;
            // 
            // btnAñadiraVentas
            // 
            this.btnAñadiraVentas.BackColor = System.Drawing.Color.Teal;
            this.btnAñadiraVentas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAñadiraVentas.ForeColor = System.Drawing.Color.White;
            this.btnAñadiraVentas.Location = new System.Drawing.Point(23, 256);
            this.btnAñadiraVentas.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnAñadiraVentas.Name = "btnAñadiraVentas";
            this.btnAñadiraVentas.Size = new System.Drawing.Size(214, 41);
            this.btnAñadiraVentas.TabIndex = 65;
            this.btnAñadiraVentas.Text = "Añadir a venta()";
            this.btnAñadiraVentas.UseVisualStyleBackColor = false;
            this.btnAñadiraVentas.Click += new System.EventHandler(this.btnAñadiraVentas_Click);
            // 
            // pnlVentasdeProductos
            // 
            this.pnlVentasdeProductos.BackColor = System.Drawing.SystemColors.HighlightText;
            this.pnlVentasdeProductos.Controls.Add(this.txtPrecioTotal);
            this.pnlVentasdeProductos.Controls.Add(this.lblPrecioTotal);
            this.pnlVentasdeProductos.Controls.Add(this.dgvCompras);
            this.pnlVentasdeProductos.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlVentasdeProductos.Location = new System.Drawing.Point(250, 89);
            this.pnlVentasdeProductos.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlVentasdeProductos.Name = "pnlVentasdeProductos";
            this.pnlVentasdeProductos.Size = new System.Drawing.Size(457, 313);
            this.pnlVentasdeProductos.TabIndex = 67;
            // 
            // txtPrecioTotal
            // 
            this.txtPrecioTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrecioTotal.Location = new System.Drawing.Point(330, 276);
            this.txtPrecioTotal.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtPrecioTotal.Name = "txtPrecioTotal";
            this.txtPrecioTotal.Size = new System.Drawing.Size(90, 23);
            this.txtPrecioTotal.TabIndex = 13;
            // 
            // lblPrecioTotal
            // 
            this.lblPrecioTotal.AutoSize = true;
            this.lblPrecioTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioTotal.Location = new System.Drawing.Point(257, 279);
            this.lblPrecioTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrecioTotal.Name = "lblPrecioTotal";
            this.lblPrecioTotal.Size = new System.Drawing.Size(69, 15);
            this.lblPrecioTotal.TabIndex = 12;
            this.lblPrecioTotal.Text = "Precio Total";
            // 
            // dgvCompras
            // 
            this.dgvCompras.AllowUserToOrderColumns = true;
            this.dgvCompras.BackgroundColor = System.Drawing.Color.White;
            this.dgvCompras.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCompras.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCompras.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCompras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompras.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cantidad,
            this.Producto,
            this.Precio});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCompras.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvCompras.EnableHeadersVisualStyles = false;
            this.dgvCompras.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvCompras.Location = new System.Drawing.Point(23, 17);
            this.dgvCompras.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dgvCompras.Name = "dgvCompras";
            this.dgvCompras.RowHeadersVisible = false;
            this.dgvCompras.RowHeadersWidth = 62;
            this.dgvCompras.RowTemplate.Height = 70;
            this.dgvCompras.Size = new System.Drawing.Size(397, 253);
            this.dgvCompras.TabIndex = 11;
            this.dgvCompras.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCompras_CellClick);
            this.dgvCompras.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvCompras_CellMouseMove);
            this.dgvCompras.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvCompras_CellPainting);
            // 
            // Cantidad
            // 
            this.Cantidad.DataPropertyName = "Cantidad";
            this.Cantidad.HeaderText = "Cantidad";
            this.Cantidad.MinimumWidth = 8;
            this.Cantidad.Name = "Cantidad";
            this.Cantidad.Width = 150;
            // 
            // Producto
            // 
            this.Producto.DataPropertyName = "Producto";
            this.Producto.HeaderText = "Producto";
            this.Producto.MinimumWidth = 8;
            this.Producto.Name = "Producto";
            this.Producto.Width = 150;
            // 
            // Precio
            // 
            this.Precio.DataPropertyName = "PrecioTotal";
            this.Precio.HeaderText = "Precio";
            this.Precio.MinimumWidth = 8;
            this.Precio.Name = "Precio";
            this.Precio.Width = 150;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.LightCyan;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.Black;
            this.btnCancelar.Location = new System.Drawing.Point(401, 422);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(119, 33);
            this.btnCancelar.TabIndex = 68;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnCobrar
            // 
            this.btnCobrar.BackColor = System.Drawing.Color.Teal;
            this.btnCobrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCobrar.ForeColor = System.Drawing.Color.White;
            this.btnCobrar.Location = new System.Drawing.Point(524, 420);
            this.btnCobrar.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnCobrar.Name = "btnCobrar";
            this.btnCobrar.Size = new System.Drawing.Size(183, 35);
            this.btnCobrar.TabIndex = 69;
            this.btnCobrar.Text = "Cobrar";
            this.btnCobrar.UseVisualStyleBackColor = false;
            this.btnCobrar.Click += new System.EventHandler(this.btnCobrar_Click);
            // 
            // pctCerrar
            // 
            this.pctCerrar.Image = global::pryTesisVentas.Properties.Resources.cerrar;
            this.pctCerrar.Location = new System.Drawing.Point(694, 10);
            this.pctCerrar.Margin = new System.Windows.Forms.Padding(1);
            this.pctCerrar.Name = "pctCerrar";
            this.pctCerrar.Size = new System.Drawing.Size(24, 24);
            this.pctCerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctCerrar.TabIndex = 71;
            this.pctCerrar.TabStop = false;
            this.pctCerrar.Click += new System.EventHandler(this.pctCerrar_Click);
            // 
            // lblNombreCliente
            // 
            this.lblNombreCliente.AutoSize = true;
            this.lblNombreCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCliente.Location = new System.Drawing.Point(22, 68);
            this.lblNombreCliente.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNombreCliente.Name = "lblNombreCliente";
            this.lblNombreCliente.Size = new System.Drawing.Size(105, 17);
            this.lblNombreCliente.TabIndex = 72;
            this.lblNombreCliente.Text = "Nombre Cliente";
            // 
            // pnlNombreCliente
            // 
            this.pnlNombreCliente.BackColor = System.Drawing.SystemColors.HighlightText;
            this.pnlNombreCliente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pnlNombreCliente.Controls.Add(this.lblCliente);
            this.pnlNombreCliente.Controls.Add(this.txtNomClie);
            this.pnlNombreCliente.Controls.Add(this.pctBuscarCliente);
            this.pnlNombreCliente.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlNombreCliente.Location = new System.Drawing.Point(25, 98);
            this.pnlNombreCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlNombreCliente.Name = "pnlNombreCliente";
            this.pnlNombreCliente.Size = new System.Drawing.Size(212, 27);
            this.pnlNombreCliente.TabIndex = 73;
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.BackColor = System.Drawing.Color.Transparent;
            this.lblCliente.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lblCliente.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.lblCliente.Location = new System.Drawing.Point(2, 5);
            this.lblCliente.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(41, 13);
            this.lblCliente.TabIndex = 18;
            this.lblCliente.Text = "Buscar";
            this.lblCliente.Click += new System.EventHandler(this.lblCliente_Click);
            // 
            // txtNomClie
            // 
            this.txtNomClie.BackColor = System.Drawing.Color.White;
            this.txtNomClie.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNomClie.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomClie.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.txtNomClie.Location = new System.Drawing.Point(0, 4);
            this.txtNomClie.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtNomClie.Name = "txtNomClie";
            this.txtNomClie.Size = new System.Drawing.Size(130, 15);
            this.txtNomClie.TabIndex = 9;
            this.txtNomClie.TextChanged += new System.EventHandler(this.txtNomClie_TextChanged);
            this.txtNomClie.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNomClie_KeyDown);
            // 
            // pctBuscarCliente
            // 
            this.pctBuscarCliente.Image = ((System.Drawing.Image)(resources.GetObject("pctBuscarCliente.Image")));
            this.pctBuscarCliente.Location = new System.Drawing.Point(188, 1);
            this.pctBuscarCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pctBuscarCliente.Name = "pctBuscarCliente";
            this.pctBuscarCliente.Size = new System.Drawing.Size(24, 26);
            this.pctBuscarCliente.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctBuscarCliente.TabIndex = 11;
            this.pctBuscarCliente.TabStop = false;
            this.pctBuscarCliente.Click += new System.EventHandler(this.pctBuscarCliente_Click);
            // 
            // frmAñadirVenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(728, 485);
            this.Controls.Add(this.pnlNombreCliente);
            this.Controls.Add(this.lblNombreCliente);
            this.Controls.Add(this.pctCerrar);
            this.Controls.Add(this.btnCobrar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.pnlVentasdeProductos);
            this.Controls.Add(this.btnAñadiraVentas);
            this.Controls.Add(this.numCantidad);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.pnlBuscar);
            this.Controls.Add(this.lblVentas);
            this.Controls.Add(this.lblProducto);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "frmAñadirVenta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmAñadirVenta";
            this.Load += new System.EventHandler(this.frmAñadirVenta_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlBuscar.ResumeLayout(false);
            this.pnlBuscar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctBuscar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.pnlVentasdeProductos.ResumeLayout(false);
            this.pnlVentasdeProductos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompras)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCerrar)).EndInit();
            this.pnlNombreCliente.ResumeLayout(false);
            this.pnlNombreCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctBuscarCliente)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.Label lblVentas;
        private System.Windows.Forms.Panel pnlBuscar;
        private System.Windows.Forms.Label lblBuscarArriba;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.PictureBox pctBuscar;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Button btnAñadiraVentas;
        private System.Windows.Forms.Panel pnlVentasdeProductos;
        private System.Windows.Forms.DataGridView dgvCompras;
        private System.Windows.Forms.TextBox txtPrecioTotal;
        private System.Windows.Forms.Label lblPrecioTotal;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.PictureBox pctCerrar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.Label lblNombreCliente;
        private System.Windows.Forms.Panel pnlNombreCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtNomClie;
        private System.Windows.Forms.PictureBox pctBuscarCliente;
    }
}