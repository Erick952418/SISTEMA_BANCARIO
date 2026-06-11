namespace SISTEMA_BANCARIO.Big_Dat.Formularios
{
    partial class FrmMovimientos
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
            lblCuenta = new Label();
            txtCuenta = new TextBox();
            btnBuscarCuenta = new Button();
            dgvMovimientos = new DataGridView();
            dtpFecha = new DateTimePicker();
            txtCantidad = new TextBox();
            lblCantidad = new Label();
            lblFecha = new Label();
            btnRegresar = new Button();
            btnLimpiar = new Button();
            btnActualizar = new Button();
            btnTotalMovimientos = new Button();
            btnPromedio = new Button();
            btnMinimo = new Button();
            btnMaximo = new Button();
            btnCantidadHoy = new Button();
            btnTotalHoy = new Button();
            btnUltimos = new Button();
            btnBuscarFecha = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            SuspendLayout();
            // 
            // lblCuenta
            // 
            lblCuenta.AutoSize = true;
            lblCuenta.Location = new Point(65, 91);
            lblCuenta.Name = "lblCuenta";
            lblCuenta.Size = new Size(58, 20);
            lblCuenta.TabIndex = 0;
            lblCuenta.Text = "Cuenta:";
            // 
            // txtCuenta
            // 
            txtCuenta.Location = new Point(189, 91);
            txtCuenta.Name = "txtCuenta";
            txtCuenta.Size = new Size(150, 27);
            txtCuenta.TabIndex = 2;
            // 
            // btnBuscarCuenta
            // 
            btnBuscarCuenta.Location = new Point(65, 526);
            btnBuscarCuenta.Name = "btnBuscarCuenta";
            btnBuscarCuenta.Size = new Size(146, 50);
            btnBuscarCuenta.TabIndex = 3;
            btnBuscarCuenta.Text = "Buscar Cuenta";
            btnBuscarCuenta.UseVisualStyleBackColor = true;
            btnBuscarCuenta.Click += btnBuscarCuenta_Click;
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovimientos.Location = new Point(368, 91);
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.RowHeadersWidth = 51;
            dgvMovimientos.Size = new Size(800, 354);
            dgvMovimientos.TabIndex = 4;
            // 
            // dtpFecha
            // 
            dtpFecha.CausesValidation = false;
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(189, 244);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(150, 27);
            dtpFecha.TabIndex = 5;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(189, 157);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(150, 27);
            txtCantidad.TabIndex = 7;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(65, 157);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(72, 20);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(65, 249);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 8;
            lblFecha.Text = "Fecha:";
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(1022, 604);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(146, 50);
            btnRegresar.TabIndex = 9;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(835, 604);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(146, 50);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(645, 604);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(146, 50);
            btnActualizar.TabIndex = 11;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnTotalMovimientos
            // 
            btnTotalMovimientos.Location = new Point(456, 604);
            btnTotalMovimientos.Name = "btnTotalMovimientos";
            btnTotalMovimientos.Size = new Size(146, 50);
            btnTotalMovimientos.TabIndex = 12;
            btnTotalMovimientos.Text = "Total Movimientos";
            btnTotalMovimientos.UseVisualStyleBackColor = true;
            btnTotalMovimientos.Click += btnTotalMovimientos_Click;
            // 
            // btnPromedio
            // 
            btnPromedio.Location = new Point(264, 604);
            btnPromedio.Name = "btnPromedio";
            btnPromedio.Size = new Size(146, 50);
            btnPromedio.TabIndex = 13;
            btnPromedio.Text = "Promedio";
            btnPromedio.UseVisualStyleBackColor = true;
            btnPromedio.Click += btnPromedio_Click;
            // 
            // btnMinimo
            // 
            btnMinimo.Location = new Point(65, 604);
            btnMinimo.Name = "btnMinimo";
            btnMinimo.Size = new Size(146, 50);
            btnMinimo.TabIndex = 14;
            btnMinimo.Text = "Minimo";
            btnMinimo.UseVisualStyleBackColor = true;
            btnMinimo.Click += btnMinimo_Click;
            // 
            // btnMaximo
            // 
            btnMaximo.Location = new Point(1022, 526);
            btnMaximo.Name = "btnMaximo";
            btnMaximo.Size = new Size(146, 50);
            btnMaximo.TabIndex = 15;
            btnMaximo.Text = "Maximo";
            btnMaximo.UseVisualStyleBackColor = true;
            btnMaximo.Click += btnMaximo_Click;
            // 
            // btnCantidadHoy
            // 
            btnCantidadHoy.Location = new Point(835, 526);
            btnCantidadHoy.Name = "btnCantidadHoy";
            btnCantidadHoy.Size = new Size(146, 50);
            btnCantidadHoy.TabIndex = 16;
            btnCantidadHoy.Text = "Cantidad Hoy";
            btnCantidadHoy.UseVisualStyleBackColor = true;
            btnCantidadHoy.Click += btnCantidadHoy_Click;
            // 
            // btnTotalHoy
            // 
            btnTotalHoy.Location = new Point(645, 526);
            btnTotalHoy.Name = "btnTotalHoy";
            btnTotalHoy.Size = new Size(146, 50);
            btnTotalHoy.TabIndex = 17;
            btnTotalHoy.Text = "Total Hoy";
            btnTotalHoy.UseVisualStyleBackColor = true;
            btnTotalHoy.Click += btnTotalHoy_Click;
            // 
            // btnUltimos
            // 
            btnUltimos.Location = new Point(456, 526);
            btnUltimos.Name = "btnUltimos";
            btnUltimos.Size = new Size(146, 50);
            btnUltimos.TabIndex = 18;
            btnUltimos.Text = "Ultimos Movimientos";
            btnUltimos.UseVisualStyleBackColor = true;
            btnUltimos.Click += btnUltimos_Click;
            // 
            // btnBuscarFecha
            // 
            btnBuscarFecha.Location = new Point(264, 526);
            btnBuscarFecha.Name = "btnBuscarFecha";
            btnBuscarFecha.Size = new Size(146, 50);
            btnBuscarFecha.TabIndex = 19;
            btnBuscarFecha.Text = "Buscar Fecha";
            btnBuscarFecha.UseVisualStyleBackColor = true;
            btnBuscarFecha.Click += btnBuscarFecha_Click;
            // 
            // FrmMovimientos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1195, 707);
            Controls.Add(btnBuscarFecha);
            Controls.Add(btnUltimos);
            Controls.Add(btnTotalHoy);
            Controls.Add(btnCantidadHoy);
            Controls.Add(btnMaximo);
            Controls.Add(btnMinimo);
            Controls.Add(btnPromedio);
            Controls.Add(btnTotalMovimientos);
            Controls.Add(btnActualizar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegresar);
            Controls.Add(lblFecha);
            Controls.Add(txtCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(dtpFecha);
            Controls.Add(dgvMovimientos);
            Controls.Add(btnBuscarCuenta);
            Controls.Add(txtCuenta);
            Controls.Add(lblCuenta);
            Name = "FrmMovimientos";
            Text = "FrmMovimientos";
            Load += FrmMovimientos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCuenta;
        private TextBox txtCuenta;
        private Button btnBuscarCuenta;
        private DataGridView dgvMovimientos;
        private DateTimePicker dtpFecha;
        private TextBox txtCantidad;
        private Label lblCantidad;
        private Label lblFecha;
        private Button btnRegresar;
        private Button btnLimpiar;
        private Button btnActualizar;
        private Button btnTotalMovimientos;
        private Button btnPromedio;
        private Button btnMinimo;
        private Button btnMaximo;
        private Button btnCantidadHoy;
        private Button btnTotalHoy;
        private Button btnUltimos;
        private Button btnBuscarFecha;
    }
}