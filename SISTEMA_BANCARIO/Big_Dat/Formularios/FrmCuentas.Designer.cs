namespace SISTEMA_BANCARIO.Big_Dat.Formularios
{
    partial class FrmCuentas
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
            lblNumeroCuenta = new Label();
            txtNumeroCuenta = new TextBox();
            btnGuardar = new Button();
            cmbClientes = new ComboBox();
            dgvCuentas = new DataGridView();
            label2 = new Label();
            lblCliente = new Label();
            cmbTipoCuenta = new ComboBox();
            label1 = new Label();
            lblMonto = new Label();
            cmbCuentaDestino = new ComboBox();
            txtMonto = new TextBox();
            btnRegresar = new Button();
            btnLimpiar = new Button();
            btnMovimientos = new Button();
            btnDesactivar = new Button();
            btnConsultar = new Button();
            btnTransferir = new Button();
            btnRetirar = new Button();
            btnDepositar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).BeginInit();
            SuspendLayout();
            // 
            // lblNumeroCuenta
            // 
            lblNumeroCuenta.AutoSize = true;
            lblNumeroCuenta.Location = new Point(12, 74);
            lblNumeroCuenta.Name = "lblNumeroCuenta";
            lblNumeroCuenta.Size = new Size(137, 20);
            lblNumeroCuenta.TabIndex = 0;
            lblNumeroCuenta.Text = "Numero de Cuenta:";
            // 
            // txtNumeroCuenta
            // 
            txtNumeroCuenta.Location = new Point(185, 74);
            txtNumeroCuenta.Name = "txtNumeroCuenta";
            txtNumeroCuenta.Size = new Size(182, 27);
            txtNumeroCuenta.TabIndex = 1;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(185, 468);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(163, 47);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar Cuenta";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // cmbClientes
            // 
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(185, 263);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(182, 28);
            cmbClientes.TabIndex = 3;
            // 
            // dgvCuentas
            // 
            dgvCuentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCuentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCuentas.Location = new Point(422, 74);
            dgvCuentas.MultiSelect = false;
            dgvCuentas.Name = "dgvCuentas";
            dgvCuentas.ReadOnly = true;
            dgvCuentas.RowHeadersWidth = 51;
            dgvCuentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCuentas.Size = new Size(770, 345);
            dgvCuentas.TabIndex = 4;
            dgvCuentas.CellContentClick += dgvCuentas_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 175);
            label2.Name = "label2";
            label2.Size = new Size(113, 20);
            label2.TabIndex = 5;
            label2.Text = "Tipo de Cuenta:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(26, 266);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(58, 20);
            lblCliente.TabIndex = 6;
            lblCliente.Text = "Cliente:";
            // 
            // cmbTipoCuenta
            // 
            cmbTipoCuenta.FormattingEnabled = true;
            cmbTipoCuenta.Location = new Point(185, 175);
            cmbTipoCuenta.Name = "cmbTipoCuenta";
            cmbTipoCuenta.Size = new Size(182, 28);
            cmbTipoCuenta.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 399);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 8;
            label1.Text = "Ceunta destino:";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(26, 343);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(56, 20);
            lblMonto.TabIndex = 9;
            lblMonto.Text = "Monto:";
            // 
            // cmbCuentaDestino
            // 
            cmbCuentaDestino.FormattingEnabled = true;
            cmbCuentaDestino.Location = new Point(185, 391);
            cmbCuentaDestino.Name = "cmbCuentaDestino";
            cmbCuentaDestino.Size = new Size(182, 28);
            cmbCuentaDestino.TabIndex = 10;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(185, 336);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(182, 27);
            txtMonto.TabIndex = 11;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(805, 541);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(163, 47);
            btnRegresar.TabIndex = 12;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(595, 541);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(163, 47);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnMovimientos
            // 
            btnMovimientos.Location = new Point(398, 541);
            btnMovimientos.Name = "btnMovimientos";
            btnMovimientos.Size = new Size(163, 47);
            btnMovimientos.TabIndex = 14;
            btnMovimientos.Text = "Movimientos";
            btnMovimientos.UseVisualStyleBackColor = true;
            btnMovimientos.Click += btnMovimientos_Click;
            // 
            // btnDesactivar
            // 
            btnDesactivar.Location = new Point(185, 541);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(163, 47);
            btnDesactivar.TabIndex = 15;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = true;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(987, 468);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(163, 47);
            btnConsultar.TabIndex = 16;
            btnConsultar.Text = "Consultar Saldo";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnTransferir
            // 
            btnTransferir.Location = new Point(805, 468);
            btnTransferir.Name = "btnTransferir";
            btnTransferir.Size = new Size(163, 47);
            btnTransferir.TabIndex = 17;
            btnTransferir.Text = "Transferir";
            btnTransferir.UseVisualStyleBackColor = true;
            btnTransferir.Click += btnTransferir_Click;
            // 
            // btnRetirar
            // 
            btnRetirar.Location = new Point(595, 468);
            btnRetirar.Name = "btnRetirar";
            btnRetirar.Size = new Size(163, 47);
            btnRetirar.TabIndex = 18;
            btnRetirar.Text = "Retirar";
            btnRetirar.UseVisualStyleBackColor = true;
            btnRetirar.Click += btnRetirar_Click;
            // 
            // btnDepositar
            // 
            btnDepositar.Location = new Point(398, 468);
            btnDepositar.Name = "btnDepositar";
            btnDepositar.Size = new Size(163, 47);
            btnDepositar.TabIndex = 19;
            btnDepositar.Text = "Depositar";
            btnDepositar.UseVisualStyleBackColor = true;
            btnDepositar.Click += btnDepositar_Click;
            // 
            // FrmCuentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 629);
            Controls.Add(btnDepositar);
            Controls.Add(btnRetirar);
            Controls.Add(btnTransferir);
            Controls.Add(btnConsultar);
            Controls.Add(btnDesactivar);
            Controls.Add(btnMovimientos);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegresar);
            Controls.Add(txtMonto);
            Controls.Add(cmbCuentaDestino);
            Controls.Add(lblMonto);
            Controls.Add(label1);
            Controls.Add(cmbTipoCuenta);
            Controls.Add(lblCliente);
            Controls.Add(label2);
            Controls.Add(dgvCuentas);
            Controls.Add(cmbClientes);
            Controls.Add(btnGuardar);
            Controls.Add(txtNumeroCuenta);
            Controls.Add(lblNumeroCuenta);
            Name = "FrmCuentas";
            Text = "FrmCuentas";
            Load += FrmCuentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumeroCuenta;
        private TextBox txtNumeroCuenta;
        private Button btnGuardar;
        private ComboBox cmbClientes;
        private DataGridView dgvCuentas;
        private Label label2;
        private Label lblCliente;
        private ComboBox cmbTipoCuenta;
        private Label label1;
        private Label lblMonto;
        private ComboBox cmbCuentaDestino;
        private TextBox txtMonto;
        private Button btnRegresar;
        private Button btnLimpiar;
        private Button btnMovimientos;
        private Button btnDesactivar;
        private Button btnConsultar;
        private Button btnTransferir;
        private Button btnRetirar;
        private Button btnDepositar;
    }
}