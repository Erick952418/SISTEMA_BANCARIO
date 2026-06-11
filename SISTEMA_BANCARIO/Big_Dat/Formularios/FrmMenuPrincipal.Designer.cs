namespace SISTEMA_BANCARIO.Big_Dat.Formularios
{
    partial class FrmMenuPrincipal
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
            btnClientes = new Button();
            btnCuentas = new Button();
            btnPrestamos = new Button();
            btnTarjetas = new Button();
            btnMovimientos = new Button();
            btnAuditoria = new Button();
            btnDashboard = new Button();
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(88, 180);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(175, 68);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnCuentas
            // 
            btnCuentas.Location = new Point(569, 171);
            btnCuentas.Name = "btnCuentas";
            btnCuentas.Size = new Size(175, 68);
            btnCuentas.TabIndex = 1;
            btnCuentas.Text = "Cuentas";
            btnCuentas.UseVisualStyleBackColor = true;
            btnCuentas.Click += btnCuentas_Click;
            // 
            // btnPrestamos
            // 
            btnPrestamos.Location = new Point(88, 296);
            btnPrestamos.Name = "btnPrestamos";
            btnPrestamos.Size = new Size(175, 68);
            btnPrestamos.TabIndex = 2;
            btnPrestamos.Text = "Pretamos";
            btnPrestamos.UseVisualStyleBackColor = true;
            btnPrestamos.Click += btnPrestamos_Click;
            // 
            // btnTarjetas
            // 
            btnTarjetas.Location = new Point(321, 296);
            btnTarjetas.Name = "btnTarjetas";
            btnTarjetas.Size = new Size(175, 68);
            btnTarjetas.TabIndex = 3;
            btnTarjetas.Text = "Tarjetas";
            btnTarjetas.UseVisualStyleBackColor = true;
            btnTarjetas.Click += btnTarjetas_Click;
            // 
            // btnMovimientos
            // 
            btnMovimientos.Location = new Point(569, 296);
            btnMovimientos.Name = "btnMovimientos";
            btnMovimientos.Size = new Size(175, 68);
            btnMovimientos.TabIndex = 4;
            btnMovimientos.Text = "Movimientos";
            btnMovimientos.UseVisualStyleBackColor = true;
            btnMovimientos.Click += btnMovimientos_Click;
            // 
            // btnAuditoria
            // 
            btnAuditoria.Location = new Point(321, 171);
            btnAuditoria.Name = "btnAuditoria";
            btnAuditoria.Size = new Size(175, 68);
            btnAuditoria.TabIndex = 5;
            btnAuditoria.Text = "Audituria";
            btnAuditoria.UseVisualStyleBackColor = true;
            btnAuditoria.Click += btnAuditoria_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Location = new Point(321, 383);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(175, 68);
            btnDashboard.TabIndex = 6;
            btnDashboard.Text = "📊 Ver Dashboard BI";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // webView21
            // 
            webView21.AllowExternalDrop = true;
            webView21.CreationProperties = null;
            webView21.DefaultBackgroundColor = Color.White;
            webView21.Location = new Point(592, 424);
            webView21.Name = "webView21";
            webView21.Size = new Size(94, 29);
            webView21.TabIndex = 7;
            webView21.ZoomFactor = 1D;
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(947, 505);
            Controls.Add(webView21);
            Controls.Add(btnDashboard);
            Controls.Add(btnAuditoria);
            Controls.Add(btnMovimientos);
            Controls.Add(btnTarjetas);
            Controls.Add(btnPrestamos);
            Controls.Add(btnCuentas);
            Controls.Add(btnClientes);
            Name = "FrmMenuPrincipal";
            Text = "FrmMenuPrincipal";
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnClientes;
        private Button btnCuentas;
        private Button btnPrestamos;
        private Button btnTarjetas;
        private Button btnMovimientos;
        private Button btnAuditoria;
        private Button btnDashboard;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
    }
}