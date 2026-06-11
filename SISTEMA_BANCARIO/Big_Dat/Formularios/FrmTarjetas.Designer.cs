namespace SISTEMA_BANCARIO.Big_Dat.Formularios
{
    partial class FrmTarjetas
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
            lblTipoTarjeta = new Label();
            lblSaldoUtilizado = new Label();
            lblLimite = new Label();
            lblNumeroTarjeta = new Label();
            lblEstado = new Label();
            lblClientes = new Label();
            cmbClientes = new ComboBox();
            cmbEstado = new ComboBox();
            cmbTipoTarjeta = new ComboBox();
            txtNumeroTarjeta = new TextBox();
            txtSaldoUtilizado = new TextBox();
            txtLimite = new TextBox();
            dgvTarjetas = new DataGridView();
            btnGuardar = new Button();
            btnRegresar = new Button();
            btnLimpiar = new Button();
            btnTotlaCredito = new Button();
            btnTotalTarjetas = new Button();
            btnPorcentajeUso = new Button();
            btnCreditoDisponible = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTarjetas).BeginInit();
            SuspendLayout();
            // 
            // lblTipoTarjeta
            // 
            lblTipoTarjeta.AutoSize = true;
            lblTipoTarjeta.Location = new Point(23, 124);
            lblTipoTarjeta.Name = "lblTipoTarjeta";
            lblTipoTarjeta.Size = new Size(90, 20);
            lblTipoTarjeta.TabIndex = 0;
            lblTipoTarjeta.Text = "Tipo Tarjeta:";
            // 
            // lblSaldoUtilizado
            // 
            lblSaldoUtilizado.AutoSize = true;
            lblSaldoUtilizado.Location = new Point(10, 382);
            lblSaldoUtilizado.Name = "lblSaldoUtilizado";
            lblSaldoUtilizado.Size = new Size(114, 20);
            lblSaldoUtilizado.TabIndex = 1;
            lblSaldoUtilizado.Text = "Saldo Utilizado:";
            // 
            // lblLimite
            // 
            lblLimite.AutoSize = true;
            lblLimite.Location = new Point(35, 317);
            lblLimite.Name = "lblLimite";
            lblLimite.Size = new Size(53, 20);
            lblLimite.TabIndex = 2;
            lblLimite.Text = "Limite:";
            // 
            // lblNumeroTarjeta
            // 
            lblNumeroTarjeta.AutoSize = true;
            lblNumeroTarjeta.Location = new Point(10, 258);
            lblNumeroTarjeta.Name = "lblNumeroTarjeta";
            lblNumeroTarjeta.Size = new Size(114, 20);
            lblNumeroTarjeta.TabIndex = 3;
            lblNumeroTarjeta.Text = "Numero Tarjeta:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(35, 190);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 4;
            lblEstado.Text = "Estado:";
            // 
            // lblClientes
            // 
            lblClientes.AutoSize = true;
            lblClientes.Location = new Point(35, 63);
            lblClientes.Name = "lblClientes";
            lblClientes.Size = new Size(58, 20);
            lblClientes.TabIndex = 5;
            lblClientes.Text = "Cliente:";
            // 
            // cmbClientes
            // 
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(130, 63);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(177, 28);
            cmbClientes.TabIndex = 6;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(130, 182);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(177, 28);
            cmbEstado.TabIndex = 7;
            // 
            // cmbTipoTarjeta
            // 
            cmbTipoTarjeta.FormattingEnabled = true;
            cmbTipoTarjeta.Location = new Point(130, 121);
            cmbTipoTarjeta.Name = "cmbTipoTarjeta";
            cmbTipoTarjeta.Size = new Size(177, 28);
            cmbTipoTarjeta.TabIndex = 8;
            // 
            // txtNumeroTarjeta
            // 
            txtNumeroTarjeta.Location = new Point(130, 251);
            txtNumeroTarjeta.Name = "txtNumeroTarjeta";
            txtNumeroTarjeta.Size = new Size(177, 27);
            txtNumeroTarjeta.TabIndex = 9;
            // 
            // txtSaldoUtilizado
            // 
            txtSaldoUtilizado.Location = new Point(130, 375);
            txtSaldoUtilizado.Name = "txtSaldoUtilizado";
            txtSaldoUtilizado.Size = new Size(177, 27);
            txtSaldoUtilizado.TabIndex = 10;
            // 
            // txtLimite
            // 
            txtLimite.Location = new Point(130, 314);
            txtLimite.Name = "txtLimite";
            txtLimite.Size = new Size(177, 27);
            txtLimite.TabIndex = 11;
            // 
            // dgvTarjetas
            // 
            dgvTarjetas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTarjetas.Location = new Point(331, 63);
            dgvTarjetas.Name = "dgvTarjetas";
            dgvTarjetas.RowHeadersWidth = 51;
            dgvTarjetas.Size = new Size(858, 339);
            dgvTarjetas.TabIndex = 12;
            dgvTarjetas.CellContentClick += dgvTarjetas_CellContentClick;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(74, 463);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(153, 57);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(882, 555);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(153, 57);
            btnRegresar.TabIndex = 14;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(667, 555);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(153, 57);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnTotlaCredito
            // 
            btnTotlaCredito.Location = new Point(426, 555);
            btnTotlaCredito.Name = "btnTotlaCredito";
            btnTotlaCredito.Size = new Size(153, 57);
            btnTotlaCredito.TabIndex = 16;
            btnTotlaCredito.Text = "Total Credito";
            btnTotlaCredito.UseVisualStyleBackColor = true;
            btnTotlaCredito.Click += btnTotlaCredito_Click;
            // 
            // btnTotalTarjetas
            // 
            btnTotalTarjetas.Location = new Point(176, 555);
            btnTotalTarjetas.Name = "btnTotalTarjetas";
            btnTotalTarjetas.Size = new Size(153, 57);
            btnTotalTarjetas.TabIndex = 17;
            btnTotalTarjetas.Text = "Total Tarjetas";
            btnTotalTarjetas.UseVisualStyleBackColor = true;
            btnTotalTarjetas.Click += btnTotalTarjetas_Click;
            // 
            // btnPorcentajeUso
            // 
            btnPorcentajeUso.Location = new Point(978, 463);
            btnPorcentajeUso.Name = "btnPorcentajeUso";
            btnPorcentajeUso.Size = new Size(153, 57);
            btnPorcentajeUso.TabIndex = 18;
            btnPorcentajeUso.Text = "Porcentaje Uso";
            btnPorcentajeUso.UseVisualStyleBackColor = true;
            btnPorcentajeUso.Click += btnPorcentajeUso_Click;
            // 
            // btnCreditoDisponible
            // 
            btnCreditoDisponible.Location = new Point(754, 463);
            btnCreditoDisponible.Name = "btnCreditoDisponible";
            btnCreditoDisponible.Size = new Size(153, 57);
            btnCreditoDisponible.TabIndex = 19;
            btnCreditoDisponible.Text = "Credito Disponible";
            btnCreditoDisponible.UseVisualStyleBackColor = true;
            btnCreditoDisponible.Click += btnCreditoDisponible_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(532, 463);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(153, 57);
            btnEliminar.TabIndex = 20;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(299, 463);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(153, 57);
            btnEditar.TabIndex = 21;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // FrmTarjetas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1201, 698);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnCreditoDisponible);
            Controls.Add(btnPorcentajeUso);
            Controls.Add(btnTotalTarjetas);
            Controls.Add(btnTotlaCredito);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegresar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvTarjetas);
            Controls.Add(txtLimite);
            Controls.Add(txtSaldoUtilizado);
            Controls.Add(txtNumeroTarjeta);
            Controls.Add(cmbTipoTarjeta);
            Controls.Add(cmbEstado);
            Controls.Add(cmbClientes);
            Controls.Add(lblClientes);
            Controls.Add(lblEstado);
            Controls.Add(lblNumeroTarjeta);
            Controls.Add(lblLimite);
            Controls.Add(lblSaldoUtilizado);
            Controls.Add(lblTipoTarjeta);
            Name = "FrmTarjetas";
            Text = "FrmTarjetas";
            ((System.ComponentModel.ISupportInitialize)dgvTarjetas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTipoTarjeta;
        private Label lblSaldoUtilizado;
        private Label lblLimite;
        private Label lblNumeroTarjeta;
        private Label lblEstado;
        private Label lblClientes;
        private ComboBox cmbClientes;
        private ComboBox cmbEstado;
        private ComboBox cmbTipoTarjeta;
        private TextBox txtNumeroTarjeta;
        private TextBox txtSaldoUtilizado;
        private TextBox txtLimite;
        private DataGridView dgvTarjetas;
        private Button btnGuardar;
        private Button btnRegresar;
        private Button btnLimpiar;
        private Button btnTotlaCredito;
        private Button btnTotalTarjetas;
        private Button btnPorcentajeUso;
        private Button btnCreditoDisponible;
        private Button btnEliminar;
        private Button btnEditar;
    }
}