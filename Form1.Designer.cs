namespace MongoDBApp
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgClientes = new System.Windows.Forms.DataGridView();
            this.txtClienteNombre = new System.Windows.Forms.TextBox();
            this.txtCRFC = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.btnClienteLimpiar = new System.Windows.Forms.Button();
            this.btnClienteEliminar = new System.Windows.Forms.Button();
            this.btnClienteActualizar = new System.Windows.Forms.Button();
            this.btnClienteGuardar = new System.Windows.Forms.Button();
            this.grpDatosCliente = new System.Windows.Forms.GroupBox();
            this.lblRFC = new System.Windows.Forms.Label();
            this.lblNombreC = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnActualizarProducto = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.btnProductoLimpiar = new System.Windows.Forms.Button();
            this.btnProductoEliminar = new System.Windows.Forms.Button();
            this.btnProductoGuardar = new System.Windows.Forms.Button();
            this.dgProductos = new System.Windows.Forms.DataGridView();
            this.grpDatosProducto = new System.Windows.Forms.GroupBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.numCantidadStock = new System.Windows.Forms.NumericUpDown();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtNombreProducto = new System.Windows.Forms.TextBox();
            this.lblNombreProducto = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.grpFacturacion = new System.Windows.Forms.GroupBox();
            this.btnCancelarFactura = new System.Windows.Forms.Button();
            this.btnEliminarProductoFactura = new System.Windows.Forms.Button();
            this.btnCrearFactura = new System.Windows.Forms.Button();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.txtIVA = new System.Windows.Forms.TextBox();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvFacturas = new System.Windows.Forms.DataGridView();
            this.dgvDetalleFactura = new System.Windows.Forms.DataGridView();
            this.grpAgregarProdFact = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAgregarProducto = new System.Windows.Forms.Button();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.cmbClientes = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgProductosDisponibles = new System.Windows.Forms.DataGridView();
            this.numericProductoPrecio = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.dgClientes)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.grpDatosCliente.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductos)).BeginInit();
            this.grpDatosProducto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidadStock)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.grpFacturacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacturas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleFactura)).BeginInit();
            this.grpAgregarProdFact.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductosDisponibles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericProductoPrecio)).BeginInit();
            this.SuspendLayout();
            // 
            // dgClientes
            // 
            this.dgClientes.AllowUserToAddRows = false;
            this.dgClientes.AllowUserToDeleteRows = false;
            this.dgClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgClientes.Location = new System.Drawing.Point(197, 32);
            this.dgClientes.Name = "dgClientes";
            this.dgClientes.ReadOnly = true;
            this.dgClientes.RowHeadersWidth = 51;
            this.dgClientes.RowTemplate.Height = 24;
            this.dgClientes.Size = new System.Drawing.Size(618, 328);
            this.dgClientes.TabIndex = 0;
            this.dgClientes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgClientes_CellClick);
            // 
            // txtClienteNombre
            // 
            this.txtClienteNombre.Location = new System.Drawing.Point(6, 45);
            this.txtClienteNombre.Name = "txtClienteNombre";
            this.txtClienteNombre.Size = new System.Drawing.Size(173, 22);
            this.txtClienteNombre.TabIndex = 1;
            // 
            // txtCRFC
            // 
            this.txtCRFC.Location = new System.Drawing.Point(6, 93);
            this.txtCRFC.Name = "txtCRFC";
            this.txtCRFC.Size = new System.Drawing.Size(173, 22);
            this.txtCRFC.TabIndex = 2;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(840, 406);
            this.tabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.btnClienteLimpiar);
            this.tabPage1.Controls.Add(this.btnClienteEliminar);
            this.tabPage1.Controls.Add(this.btnClienteActualizar);
            this.tabPage1.Controls.Add(this.btnClienteGuardar);
            this.tabPage1.Controls.Add(this.grpDatosCliente);
            this.tabPage1.Controls.Add(this.dgClientes);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(832, 377);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Clientes";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(197, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 16);
            this.label6.TabIndex = 11;
            this.label6.Text = "Clientes";
            // 
            // btnClienteLimpiar
            // 
            this.btnClienteLimpiar.Location = new System.Drawing.Point(6, 337);
            this.btnClienteLimpiar.Name = "btnClienteLimpiar";
            this.btnClienteLimpiar.Size = new System.Drawing.Size(185, 23);
            this.btnClienteLimpiar.TabIndex = 10;
            this.btnClienteLimpiar.Text = "Limpiar cliente";
            this.btnClienteLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnClienteEliminar
            // 
            this.btnClienteEliminar.Location = new System.Drawing.Point(6, 308);
            this.btnClienteEliminar.Name = "btnClienteEliminar";
            this.btnClienteEliminar.Size = new System.Drawing.Size(185, 23);
            this.btnClienteEliminar.TabIndex = 9;
            this.btnClienteEliminar.Text = "Eliminar cliente";
            this.btnClienteEliminar.UseVisualStyleBackColor = true;
            this.btnClienteEliminar.Click += new System.EventHandler(this.btnClienteEliminar_Click);
            // 
            // btnClienteActualizar
            // 
            this.btnClienteActualizar.Location = new System.Drawing.Point(6, 279);
            this.btnClienteActualizar.Name = "btnClienteActualizar";
            this.btnClienteActualizar.Size = new System.Drawing.Size(185, 23);
            this.btnClienteActualizar.TabIndex = 8;
            this.btnClienteActualizar.Text = "Actualizar cliente";
            this.btnClienteActualizar.UseVisualStyleBackColor = true;
            this.btnClienteActualizar.Click += new System.EventHandler(this.btnClienteActualizar_Click);
            // 
            // btnClienteGuardar
            // 
            this.btnClienteGuardar.Location = new System.Drawing.Point(6, 250);
            this.btnClienteGuardar.Name = "btnClienteGuardar";
            this.btnClienteGuardar.Size = new System.Drawing.Size(185, 23);
            this.btnClienteGuardar.TabIndex = 7;
            this.btnClienteGuardar.Text = "Guardar cliente";
            this.btnClienteGuardar.UseVisualStyleBackColor = true;
            this.btnClienteGuardar.Click += new System.EventHandler(this.btnClienteGuardar_Click);
            // 
            // grpDatosCliente
            // 
            this.grpDatosCliente.Controls.Add(this.txtClienteNombre);
            this.grpDatosCliente.Controls.Add(this.lblRFC);
            this.grpDatosCliente.Controls.Add(this.lblNombreC);
            this.grpDatosCliente.Controls.Add(this.txtCRFC);
            this.grpDatosCliente.Location = new System.Drawing.Point(6, 6);
            this.grpDatosCliente.Name = "grpDatosCliente";
            this.grpDatosCliente.Size = new System.Drawing.Size(185, 136);
            this.grpDatosCliente.TabIndex = 6;
            this.grpDatosCliente.TabStop = false;
            this.grpDatosCliente.Text = "Datos del cliente";
            // 
            // lblRFC
            // 
            this.lblRFC.AutoSize = true;
            this.lblRFC.Location = new System.Drawing.Point(6, 74);
            this.lblRFC.Name = "lblRFC";
            this.lblRFC.Size = new System.Drawing.Size(34, 16);
            this.lblRFC.TabIndex = 5;
            this.lblRFC.Text = "RFC";
            // 
            // lblNombreC
            // 
            this.lblNombreC.AutoSize = true;
            this.lblNombreC.Location = new System.Drawing.Point(6, 26);
            this.lblNombreC.Name = "lblNombreC";
            this.lblNombreC.Size = new System.Drawing.Size(56, 16);
            this.lblNombreC.TabIndex = 4;
            this.lblNombreC.Text = "Nombre";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnActualizarProducto);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.btnProductoLimpiar);
            this.tabPage2.Controls.Add(this.btnProductoEliminar);
            this.tabPage2.Controls.Add(this.btnProductoGuardar);
            this.tabPage2.Controls.Add(this.dgProductos);
            this.tabPage2.Controls.Add(this.grpDatosProducto);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(832, 377);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Productos";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnActualizarProducto
            // 
            this.btnActualizarProducto.Location = new System.Drawing.Point(6, 285);
            this.btnActualizarProducto.Name = "btnActualizarProducto";
            this.btnActualizarProducto.Size = new System.Drawing.Size(200, 23);
            this.btnActualizarProducto.TabIndex = 13;
            this.btnActualizarProducto.Text = "Actualizar producto";
            this.btnActualizarProducto.UseVisualStyleBackColor = true;
            this.btnActualizarProducto.Click += new System.EventHandler(this.btnActualizarProducto_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(212, 16);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 16);
            this.label7.TabIndex = 12;
            this.label7.Text = "Productos";
            // 
            // btnProductoLimpiar
            // 
            this.btnProductoLimpiar.Location = new System.Drawing.Point(6, 343);
            this.btnProductoLimpiar.Name = "btnProductoLimpiar";
            this.btnProductoLimpiar.Size = new System.Drawing.Size(200, 23);
            this.btnProductoLimpiar.TabIndex = 4;
            this.btnProductoLimpiar.Text = "Limpiar producto";
            this.btnProductoLimpiar.UseVisualStyleBackColor = true;
            this.btnProductoLimpiar.Click += new System.EventHandler(this.btnProductoLimpiar_Click);
            // 
            // btnProductoEliminar
            // 
            this.btnProductoEliminar.Location = new System.Drawing.Point(6, 314);
            this.btnProductoEliminar.Name = "btnProductoEliminar";
            this.btnProductoEliminar.Size = new System.Drawing.Size(200, 23);
            this.btnProductoEliminar.TabIndex = 3;
            this.btnProductoEliminar.Text = "Eliminar producto";
            this.btnProductoEliminar.UseVisualStyleBackColor = true;
            this.btnProductoEliminar.Click += new System.EventHandler(this.btnProductoEliminar_Click);
            // 
            // btnProductoGuardar
            // 
            this.btnProductoGuardar.Location = new System.Drawing.Point(6, 256);
            this.btnProductoGuardar.Name = "btnProductoGuardar";
            this.btnProductoGuardar.Size = new System.Drawing.Size(200, 23);
            this.btnProductoGuardar.TabIndex = 2;
            this.btnProductoGuardar.Text = "Guardar producto";
            this.btnProductoGuardar.UseVisualStyleBackColor = true;
            this.btnProductoGuardar.Click += new System.EventHandler(this.btnProductoGuardar_Click);
            // 
            // dgProductos
            // 
            this.dgProductos.AllowUserToAddRows = false;
            this.dgProductos.AllowUserToDeleteRows = false;
            this.dgProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProductos.Location = new System.Drawing.Point(212, 35);
            this.dgProductos.Name = "dgProductos";
            this.dgProductos.ReadOnly = true;
            this.dgProductos.RowHeadersWidth = 51;
            this.dgProductos.RowTemplate.Height = 24;
            this.dgProductos.Size = new System.Drawing.Size(614, 336);
            this.dgProductos.TabIndex = 1;
            this.dgProductos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProductos_CellClick);
            // 
            // grpDatosProducto
            // 
            this.grpDatosProducto.Controls.Add(this.numericProductoPrecio);
            this.grpDatosProducto.Controls.Add(this.lblStock);
            this.grpDatosProducto.Controls.Add(this.numCantidadStock);
            this.grpDatosProducto.Controls.Add(this.lblPrecio);
            this.grpDatosProducto.Controls.Add(this.txtNombreProducto);
            this.grpDatosProducto.Controls.Add(this.lblNombreProducto);
            this.grpDatosProducto.Location = new System.Drawing.Point(6, 6);
            this.grpDatosProducto.Name = "grpDatosProducto";
            this.grpDatosProducto.Size = new System.Drawing.Size(200, 193);
            this.grpDatosProducto.TabIndex = 0;
            this.grpDatosProducto.TabStop = false;
            this.grpDatosProducto.Text = "Datos del producto";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(9, 136);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(41, 16);
            this.lblStock.TabIndex = 5;
            this.lblStock.Text = "Stock";
            // 
            // numCantidadStock
            // 
            this.numCantidadStock.Location = new System.Drawing.Point(12, 155);
            this.numCantidadStock.Name = "numCantidadStock";
            this.numCantidadStock.Size = new System.Drawing.Size(70, 22);
            this.numCantidadStock.TabIndex = 4;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(6, 84);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(46, 16);
            this.lblPrecio.TabIndex = 2;
            this.lblPrecio.Text = "Precio";
            // 
            // txtNombreProducto
            // 
            this.txtNombreProducto.Location = new System.Drawing.Point(9, 48);
            this.txtNombreProducto.Name = "txtNombreProducto";
            this.txtNombreProducto.Size = new System.Drawing.Size(173, 22);
            this.txtNombreProducto.TabIndex = 1;
            // 
            // lblNombreProducto
            // 
            this.lblNombreProducto.AutoSize = true;
            this.lblNombreProducto.Location = new System.Drawing.Point(6, 29);
            this.lblNombreProducto.Name = "lblNombreProducto";
            this.lblNombreProducto.Size = new System.Drawing.Size(134, 16);
            this.lblNombreProducto.TabIndex = 0;
            this.lblNombreProducto.Text = "Nombre del producto";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label10);
            this.tabPage3.Controls.Add(this.label9);
            this.tabPage3.Controls.Add(this.label8);
            this.tabPage3.Controls.Add(this.grpFacturacion);
            this.tabPage3.Controls.Add(this.dgvFacturas);
            this.tabPage3.Controls.Add(this.dgvDetalleFactura);
            this.tabPage3.Controls.Add(this.grpAgregarProdFact);
            this.tabPage3.Controls.Add(this.dgProductosDisponibles);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(832, 377);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Facturación";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(231, 257);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 16);
            this.label10.TabIndex = 9;
            this.label10.Text = "Facturas";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(231, 135);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(133, 16);
            this.label9.TabIndex = 8;
            this.label9.Text = "Detalles de la factura";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(231, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(141, 16);
            this.label8.TabIndex = 7;
            this.label8.Text = "Productos disponibles";
            // 
            // grpFacturacion
            // 
            this.grpFacturacion.Controls.Add(this.btnCancelarFactura);
            this.grpFacturacion.Controls.Add(this.btnEliminarProductoFactura);
            this.grpFacturacion.Controls.Add(this.btnCrearFactura);
            this.grpFacturacion.Controls.Add(this.txtTotal);
            this.grpFacturacion.Controls.Add(this.txtIVA);
            this.grpFacturacion.Controls.Add(this.txtSubtotal);
            this.grpFacturacion.Controls.Add(this.label5);
            this.grpFacturacion.Controls.Add(this.label4);
            this.grpFacturacion.Controls.Add(this.label3);
            this.grpFacturacion.Location = new System.Drawing.Point(6, 176);
            this.grpFacturacion.Name = "grpFacturacion";
            this.grpFacturacion.Size = new System.Drawing.Size(219, 195);
            this.grpFacturacion.TabIndex = 6;
            this.grpFacturacion.TabStop = false;
            this.grpFacturacion.Text = "Facturación";
            // 
            // btnCancelarFactura
            // 
            this.btnCancelarFactura.Location = new System.Drawing.Point(9, 164);
            this.btnCancelarFactura.Name = "btnCancelarFactura";
            this.btnCancelarFactura.Size = new System.Drawing.Size(200, 23);
            this.btnCancelarFactura.TabIndex = 8;
            this.btnCancelarFactura.Text = "Cancelar factura";
            this.btnCancelarFactura.UseVisualStyleBackColor = true;
            this.btnCancelarFactura.Click += new System.EventHandler(this.btnCancelarFactura_Click);
            // 
            // btnEliminarProductoFactura
            // 
            this.btnEliminarProductoFactura.Location = new System.Drawing.Point(9, 106);
            this.btnEliminarProductoFactura.Name = "btnEliminarProductoFactura";
            this.btnEliminarProductoFactura.Size = new System.Drawing.Size(200, 23);
            this.btnEliminarProductoFactura.TabIndex = 7;
            this.btnEliminarProductoFactura.Text = "Eliminar producto en la factura";
            this.btnEliminarProductoFactura.UseVisualStyleBackColor = true;
            this.btnEliminarProductoFactura.Click += new System.EventHandler(this.btnEliminarProductoFactura_Click);
            // 
            // btnCrearFactura
            // 
            this.btnCrearFactura.Location = new System.Drawing.Point(9, 135);
            this.btnCrearFactura.Name = "btnCrearFactura";
            this.btnCrearFactura.Size = new System.Drawing.Size(200, 23);
            this.btnCrearFactura.TabIndex = 6;
            this.btnCrearFactura.Text = "Crear Factura";
            this.btnCrearFactura.UseVisualStyleBackColor = true;
            this.btnCrearFactura.Click += new System.EventHandler(this.btnCrearFactura_Click);
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(105, 78);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(100, 22);
            this.txtTotal.TabIndex = 5;
            // 
            // txtIVA
            // 
            this.txtIVA.Location = new System.Drawing.Point(105, 51);
            this.txtIVA.Name = "txtIVA";
            this.txtIVA.ReadOnly = true;
            this.txtIVA.Size = new System.Drawing.Size(100, 22);
            this.txtIVA.TabIndex = 4;
            // 
            // txtSubtotal
            // 
            this.txtSubtotal.Location = new System.Drawing.Point(105, 22);
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.Size = new System.Drawing.Size(100, 22);
            this.txtSubtotal.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 81);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 16);
            this.label5.TabIndex = 2;
            this.label5.Text = "Total       ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "IVA (16%)    ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Subtotal    ";
            // 
            // dgvFacturas
            // 
            this.dgvFacturas.AllowUserToAddRows = false;
            this.dgvFacturas.AllowUserToDeleteRows = false;
            this.dgvFacturas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFacturas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFacturas.Location = new System.Drawing.Point(231, 276);
            this.dgvFacturas.Name = "dgvFacturas";
            this.dgvFacturas.ReadOnly = true;
            this.dgvFacturas.RowHeadersWidth = 51;
            this.dgvFacturas.RowTemplate.Height = 24;
            this.dgvFacturas.Size = new System.Drawing.Size(595, 95);
            this.dgvFacturas.TabIndex = 5;
            // 
            // dgvDetalleFactura
            // 
            this.dgvDetalleFactura.AllowUserToAddRows = false;
            this.dgvDetalleFactura.AllowUserToDeleteRows = false;
            this.dgvDetalleFactura.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalleFactura.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalleFactura.Location = new System.Drawing.Point(231, 154);
            this.dgvDetalleFactura.Name = "dgvDetalleFactura";
            this.dgvDetalleFactura.ReadOnly = true;
            this.dgvDetalleFactura.RowHeadersWidth = 51;
            this.dgvDetalleFactura.RowTemplate.Height = 24;
            this.dgvDetalleFactura.Size = new System.Drawing.Size(595, 92);
            this.dgvDetalleFactura.TabIndex = 4;
            // 
            // grpAgregarProdFact
            // 
            this.grpAgregarProdFact.Controls.Add(this.label2);
            this.grpAgregarProdFact.Controls.Add(this.btnAgregarProducto);
            this.grpAgregarProdFact.Controls.Add(this.numCantidad);
            this.grpAgregarProdFact.Controls.Add(this.cmbClientes);
            this.grpAgregarProdFact.Controls.Add(this.label1);
            this.grpAgregarProdFact.Location = new System.Drawing.Point(6, 6);
            this.grpAgregarProdFact.Name = "grpAgregarProdFact";
            this.grpAgregarProdFact.Size = new System.Drawing.Size(219, 164);
            this.grpAgregarProdFact.TabIndex = 3;
            this.grpAgregarProdFact.TabStop = false;
            this.grpAgregarProdFact.Text = "Agregar producto a factura";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(199, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Número de productos a agregar";
            // 
            // btnAgregarProducto
            // 
            this.btnAgregarProducto.Location = new System.Drawing.Point(7, 126);
            this.btnAgregarProducto.Name = "btnAgregarProducto";
            this.btnAgregarProducto.Size = new System.Drawing.Size(198, 27);
            this.btnAgregarProducto.TabIndex = 3;
            this.btnAgregarProducto.Text = "Agregar producto";
            this.btnAgregarProducto.UseVisualStyleBackColor = true;
            this.btnAgregarProducto.Click += new System.EventHandler(this.btnAgregarProducto_Click);
            // 
            // numCantidad
            // 
            this.numCantidad.Location = new System.Drawing.Point(9, 98);
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(120, 22);
            this.numCantidad.TabIndex = 2;
            // 
            // cmbClientes
            // 
            this.cmbClientes.FormattingEnabled = true;
            this.cmbClientes.Location = new System.Drawing.Point(9, 44);
            this.cmbClientes.Name = "cmbClientes";
            this.cmbClientes.Size = new System.Drawing.Size(121, 24);
            this.cmbClientes.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Seleccionar cliente";
            // 
            // dgProductosDisponibles
            // 
            this.dgProductosDisponibles.AllowUserToAddRows = false;
            this.dgProductosDisponibles.AllowUserToDeleteRows = false;
            this.dgProductosDisponibles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgProductosDisponibles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProductosDisponibles.Location = new System.Drawing.Point(231, 31);
            this.dgProductosDisponibles.Name = "dgProductosDisponibles";
            this.dgProductosDisponibles.ReadOnly = true;
            this.dgProductosDisponibles.RowHeadersWidth = 51;
            this.dgProductosDisponibles.RowTemplate.Height = 24;
            this.dgProductosDisponibles.Size = new System.Drawing.Size(595, 95);
            this.dgProductosDisponibles.TabIndex = 2;
            // 
            // numericProductoPrecio
            // 
            this.numericProductoPrecio.DecimalPlaces = 2;
            this.numericProductoPrecio.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numericProductoPrecio.Location = new System.Drawing.Point(9, 103);
            this.numericProductoPrecio.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericProductoPrecio.Name = "numericProductoPrecio";
            this.numericProductoPrecio.Size = new System.Drawing.Size(173, 22);
            this.numericProductoPrecio.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(864, 430);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "CRUD MongoDB";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgClientes)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.grpDatosCliente.ResumeLayout(false);
            this.grpDatosCliente.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductos)).EndInit();
            this.grpDatosProducto.ResumeLayout(false);
            this.grpDatosProducto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidadStock)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.grpFacturacion.ResumeLayout(false);
            this.grpFacturacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacturas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleFactura)).EndInit();
            this.grpAgregarProdFact.ResumeLayout(false);
            this.grpAgregarProdFact.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductosDisponibles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericProductoPrecio)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgClientes;
        private System.Windows.Forms.TextBox txtClienteNombre;
        private System.Windows.Forms.TextBox txtCRFC;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.GroupBox grpDatosCliente;
        private System.Windows.Forms.Label lblRFC;
        private System.Windows.Forms.Label lblNombreC;
        private System.Windows.Forms.Button btnClienteLimpiar;
        private System.Windows.Forms.Button btnClienteEliminar;
        private System.Windows.Forms.Button btnClienteActualizar;
        private System.Windows.Forms.Button btnClienteGuardar;
        private System.Windows.Forms.GroupBox grpDatosProducto;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox txtNombreProducto;
        private System.Windows.Forms.Label lblNombreProducto;
        private System.Windows.Forms.DataGridView dgProductos;
        private System.Windows.Forms.Button btnProductoLimpiar;
        private System.Windows.Forms.Button btnProductoEliminar;
        private System.Windows.Forms.Button btnProductoGuardar;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown numCantidadStock;
        private System.Windows.Forms.DataGridView dgProductosDisponibles;
        private System.Windows.Forms.ComboBox cmbClientes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvFacturas;
        private System.Windows.Forms.DataGridView dgvDetalleFactura;
        private System.Windows.Forms.GroupBox grpAgregarProdFact;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAgregarProducto;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.GroupBox grpFacturacion;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.TextBox txtIVA;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnCancelarFactura;
        private System.Windows.Forms.Button btnEliminarProductoFactura;
        private System.Windows.Forms.Button btnCrearFactura;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnActualizarProducto;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numericProductoPrecio;
    }
}

