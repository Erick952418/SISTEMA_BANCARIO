namespace SISTEMA_BANCARIO.Big_Dat.Formularios
{
    partial class FrmAuditoria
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
            dgvAuditoria = new DataGridView();
            lblUsuario = new Label();
            btnBuscarUsuario = new Button();
            cmbTabla = new ComboBox();
            txtUsuario = new TextBox();
            lblTabla = new Label();
            lblOperacion = new Label();
            cmbOperacion = new ComboBox();
            btnLimpiar = new Button();
            btnRegresar = new Button();
            btnActualizar = new Button();
            btnPorTipo = new Button();
            btnPorUsuario = new Button();
            btnPorTabla = new Button();
            btnTotalHoy = new Button();
            btnTotal = new Button();
            btnHoy = new Button();
            btnBuscarOperacion = new Button();
            btnBuscarTabla = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAuditoria).BeginInit();
            SuspendLayout();
            // 
            // dgvAuditoria
            // 
            dgvAuditoria.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuditoria.Location = new Point(399, 77);
            dgvAuditoria.Name = "dgvAuditoria";
            dgvAuditoria.RowHeadersWidth = 51;
            dgvAuditoria.Size = new Size(790, 334);
            dgvAuditoria.TabIndex = 0;
            dgvAuditoria.CellContentClick += dgvAuditoria_CellContentClick;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(64, 80);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario:";
            // 
            // btnBuscarUsuario
            // 
            btnBuscarUsuario.Location = new Point(74, 491);
            btnBuscarUsuario.Name = "btnBuscarUsuario";
            btnBuscarUsuario.Size = new Size(169, 52);
            btnBuscarUsuario.TabIndex = 2;
            btnBuscarUsuario.Text = "Buscar Usuario";
            btnBuscarUsuario.UseVisualStyleBackColor = true;
            btnBuscarUsuario.Click += btnBuscarUsuario_Click;
            // 
            // cmbTabla
            // 
            cmbTabla.FormattingEnabled = true;
            cmbTabla.Location = new Point(203, 223);
            cmbTabla.Name = "cmbTabla";
            cmbTabla.Size = new Size(163, 28);
            cmbTabla.TabIndex = 4;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(203, 77);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(163, 27);
            txtUsuario.TabIndex = 5;
            // 
            // lblTabla
            // 
            lblTabla.AutoSize = true;
            lblTabla.Location = new Point(74, 226);
            lblTabla.Name = "lblTabla";
            lblTabla.Size = new Size(47, 20);
            lblTabla.TabIndex = 6;
            lblTabla.Text = "Tabla:";
            // 
            // lblOperacion
            // 
            lblOperacion.AutoSize = true;
            lblOperacion.Location = new Point(74, 357);
            lblOperacion.Name = "lblOperacion";
            lblOperacion.Size = new Size(81, 20);
            lblOperacion.TabIndex = 7;
            lblOperacion.Text = "Operacion:";
            // 
            // cmbOperacion
            // 
            cmbOperacion.FormattingEnabled = true;
            cmbOperacion.Location = new Point(203, 354);
            cmbOperacion.Name = "cmbOperacion";
            cmbOperacion.Size = new Size(163, 28);
            cmbOperacion.TabIndex = 8;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(421, 638);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(169, 52);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(634, 638);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(169, 52);
            btnRegresar.TabIndex = 10;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(944, 569);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(169, 52);
            btnActualizar.TabIndex = 11;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnPorTipo
            // 
            btnPorTipo.Location = new Point(723, 569);
            btnPorTipo.Name = "btnPorTipo";
            btnPorTipo.Size = new Size(169, 52);
            btnPorTipo.TabIndex = 12;
            btnPorTipo.Text = "Por Tipo";
            btnPorTipo.UseVisualStyleBackColor = true;
            btnPorTipo.Click += btnPorTipo_Click;
            // 
            // btnPorUsuario
            // 
            btnPorUsuario.Location = new Point(516, 569);
            btnPorUsuario.Name = "btnPorUsuario";
            btnPorUsuario.Size = new Size(169, 52);
            btnPorUsuario.TabIndex = 13;
            btnPorUsuario.Text = "Por Usuario";
            btnPorUsuario.UseVisualStyleBackColor = true;
            btnPorUsuario.Click += btnPorUsuario_Click;
            // 
            // btnPorTabla
            // 
            btnPorTabla.Location = new Point(307, 569);
            btnPorTabla.Name = "btnPorTabla";
            btnPorTabla.Size = new Size(169, 52);
            btnPorTabla.TabIndex = 14;
            btnPorTabla.Text = "Por Tabla";
            btnPorTabla.UseVisualStyleBackColor = true;
            btnPorTabla.Click += btnPorTabla_Click;
            // 
            // btnTotalHoy
            // 
            btnTotalHoy.Location = new Point(74, 569);
            btnTotalHoy.Name = "btnTotalHoy";
            btnTotalHoy.Size = new Size(169, 52);
            btnTotalHoy.TabIndex = 15;
            btnTotalHoy.Text = "Total Hoy";
            btnTotalHoy.UseVisualStyleBackColor = true;
            btnTotalHoy.Click += btnTotalHoy_Click;
            // 
            // btnTotal
            // 
            btnTotal.Location = new Point(944, 491);
            btnTotal.Name = "btnTotal";
            btnTotal.Size = new Size(169, 52);
            btnTotal.TabIndex = 16;
            btnTotal.Text = "Total";
            btnTotal.UseVisualStyleBackColor = true;
            btnTotal.Click += btnTotal_Click;
            // 
            // btnHoy
            // 
            btnHoy.Location = new Point(723, 491);
            btnHoy.Name = "btnHoy";
            btnHoy.Size = new Size(169, 52);
            btnHoy.TabIndex = 17;
            btnHoy.Text = "Hoy";
            btnHoy.UseVisualStyleBackColor = true;
            btnHoy.Click += btnHoy_Click;
            // 
            // btnBuscarOperacion
            // 
            btnBuscarOperacion.Location = new Point(516, 491);
            btnBuscarOperacion.Name = "btnBuscarOperacion";
            btnBuscarOperacion.Size = new Size(169, 52);
            btnBuscarOperacion.TabIndex = 18;
            btnBuscarOperacion.Text = "Buscar Operacion";
            btnBuscarOperacion.UseVisualStyleBackColor = true;
            btnBuscarOperacion.Click += btnBuscarOperacion_Click;
            // 
            // btnBuscarTabla
            // 
            btnBuscarTabla.Location = new Point(307, 491);
            btnBuscarTabla.Name = "btnBuscarTabla";
            btnBuscarTabla.Size = new Size(169, 52);
            btnBuscarTabla.TabIndex = 19;
            btnBuscarTabla.Text = "Buscar Tabla";
            btnBuscarTabla.UseVisualStyleBackColor = true;
            btnBuscarTabla.Click += btnBuscarTabla_Click;
            // 
            // FrmAuditoria
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1201, 702);
            Controls.Add(btnBuscarTabla);
            Controls.Add(btnBuscarOperacion);
            Controls.Add(btnHoy);
            Controls.Add(btnTotal);
            Controls.Add(btnTotalHoy);
            Controls.Add(btnPorTabla);
            Controls.Add(btnPorUsuario);
            Controls.Add(btnPorTipo);
            Controls.Add(btnActualizar);
            Controls.Add(btnRegresar);
            Controls.Add(btnLimpiar);
            Controls.Add(cmbOperacion);
            Controls.Add(lblOperacion);
            Controls.Add(lblTabla);
            Controls.Add(txtUsuario);
            Controls.Add(cmbTabla);
            Controls.Add(btnBuscarUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(dgvAuditoria);
            Name = "FrmAuditoria";
            Text = "FrmAuditoria";
            Load += FrmAuditoria_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAuditoria).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvAuditoria;
        private Label lblUsuario;
        private Button btnBuscarUsuario;
        private ComboBox cmbTabla;
        private TextBox txtUsuario;
        private Label lblTabla;
        private Label lblOperacion;
        private ComboBox cmbOperacion;
        private Button btnLimpiar;
        private Button btnRegresar;
        private Button btnActualizar;
        private Button btnPorTipo;
        private Button btnPorUsuario;
        private Button btnPorTabla;
        private Button btnTotalHoy;
        private Button btnTotal;
        private Button btnHoy;
        private Button btnBuscarOperacion;
        private Button btnBuscarTabla;
    }
}