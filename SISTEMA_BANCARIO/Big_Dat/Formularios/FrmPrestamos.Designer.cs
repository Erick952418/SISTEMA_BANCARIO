namespace SISTEMA_BANCARIO.Big_Dat.Formularios
{
    partial class FrmPrestamos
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
            txtMonto = new TextBox();
            txtCuota = new TextBox();
            txtPlazo = new TextBox();
            txtTasa = new TextBox();
            cmbClientes = new ComboBox();
            lblClinetes = new Label();
            lblPlazo = new Label();
            lblTasa = new Label();
            lblMonto = new Label();
            lblCuota = new Label();
            dgvPrestamos = new DataGridView();
            btnGuardar = new Button();
            brnRegresar = new Button();
            btnLimpiar = new Button();
            btnCantidad = new Button();
            btnTotalPrestamo = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).BeginInit();
            SuspendLayout();
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(181, 103);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(175, 27);
            txtMonto.TabIndex = 0;
            // 
            // txtCuota
            // 
            txtCuota.Location = new Point(181, 355);
            txtCuota.Name = "txtCuota";
            txtCuota.Size = new Size(175, 27);
            txtCuota.TabIndex = 1;
            // 
            // txtPlazo
            // 
            txtPlazo.Location = new Point(181, 258);
            txtPlazo.Name = "txtPlazo";
            txtPlazo.Size = new Size(175, 27);
            txtPlazo.TabIndex = 2;
            // 
            // txtTasa
            // 
            txtTasa.Location = new Point(181, 172);
            txtTasa.Name = "txtTasa";
            txtTasa.Size = new Size(175, 27);
            txtTasa.TabIndex = 3;
            // 
            // cmbClientes
            // 
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(181, 37);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(175, 28);
            cmbClientes.TabIndex = 4;
            // 
            // lblClinetes
            // 
            lblClinetes.AutoSize = true;
            lblClinetes.Location = new Point(23, 40);
            lblClinetes.Name = "lblClinetes";
            lblClinetes.Size = new Size(64, 20);
            lblClinetes.TabIndex = 5;
            lblClinetes.Text = "Clientes:";
            // 
            // lblPlazo
            // 
            lblPlazo.AutoSize = true;
            lblPlazo.Location = new Point(23, 265);
            lblPlazo.Name = "lblPlazo";
            lblPlazo.Size = new Size(48, 20);
            lblPlazo.TabIndex = 6;
            lblPlazo.Text = "Plazo:";
            // 
            // lblTasa
            // 
            lblTasa.AutoSize = true;
            lblTasa.Location = new Point(23, 175);
            lblTasa.Name = "lblTasa";
            lblTasa.Size = new Size(40, 20);
            lblTasa.TabIndex = 7;
            lblTasa.Text = "Tasa:";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(23, 103);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(56, 20);
            lblMonto.TabIndex = 8;
            lblMonto.Text = "Monto:";
            // 
            // lblCuota
            // 
            lblCuota.AutoSize = true;
            lblCuota.Location = new Point(40, 362);
            lblCuota.Name = "lblCuota";
            lblCuota.Size = new Size(48, 20);
            lblCuota.TabIndex = 9;
            lblCuota.Text = "Cuota";
            // 
            // dgvPrestamos
            // 
            dgvPrestamos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrestamos.Location = new Point(382, 37);
            dgvPrestamos.Name = "dgvPrestamos";
            dgvPrestamos.RowHeadersWidth = 51;
            dgvPrestamos.Size = new Size(795, 345);
            dgvPrestamos.TabIndex = 10;
            dgvPrestamos.CellContentClick += dgvPrestamos_CellContentClick;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(61, 466);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(151, 47);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // brnRegresar
            // 
            brnRegresar.Location = new Point(645, 548);
            brnRegresar.Name = "brnRegresar";
            brnRegresar.Size = new Size(151, 47);
            brnRegresar.TabIndex = 12;
            brnRegresar.Text = "Regresar";
            brnRegresar.UseVisualStyleBackColor = true;
            brnRegresar.Click += brnRegresar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(382, 548);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(151, 47);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCantidad
            // 
            btnCantidad.Location = new Point(949, 466);
            btnCantidad.Name = "btnCantidad";
            btnCantidad.Size = new Size(151, 47);
            btnCantidad.TabIndex = 14;
            btnCantidad.Text = "Cantidad";
            btnCantidad.UseVisualStyleBackColor = true;
            btnCantidad.Click += btnCantidad_Click;
            // 
            // btnTotalPrestamo
            // 
            btnTotalPrestamo.Location = new Point(712, 466);
            btnTotalPrestamo.Name = "btnTotalPrestamo";
            btnTotalPrestamo.Size = new Size(151, 47);
            btnTotalPrestamo.TabIndex = 15;
            btnTotalPrestamo.Text = "Total Prestamo";
            btnTotalPrestamo.UseVisualStyleBackColor = true;
            btnTotalPrestamo.Click += btnTotalPrestamo_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(502, 466);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(151, 47);
            btnEliminar.TabIndex = 16;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(281, 466);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(151, 47);
            btnEditar.TabIndex = 17;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // FrmPrestamos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1189, 656);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnTotalPrestamo);
            Controls.Add(btnCantidad);
            Controls.Add(btnLimpiar);
            Controls.Add(brnRegresar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvPrestamos);
            Controls.Add(lblCuota);
            Controls.Add(lblMonto);
            Controls.Add(lblTasa);
            Controls.Add(lblPlazo);
            Controls.Add(lblClinetes);
            Controls.Add(cmbClientes);
            Controls.Add(txtTasa);
            Controls.Add(txtPlazo);
            Controls.Add(txtCuota);
            Controls.Add(txtMonto);
            Name = "FrmPrestamos";
            Text = "FrmPrestamos";
            Load += FrmPrestamos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMonto;
        private TextBox txtCuota;
        private TextBox txtPlazo;
        private TextBox txtTasa;
        private ComboBox cmbClientes;
        private Label lblClinetes;
        private Label lblPlazo;
        private Label lblTasa;
        private Label lblMonto;
        private Label lblCuota;
        private DataGridView dgvPrestamos;
        private Button btnGuardar;
        private Button brnRegresar;
        private Button btnLimpiar;
        private Button btnCantidad;
        private Button btnTotalPrestamo;
        private Button btnEliminar;
        private Button btnEditar;
    }
}