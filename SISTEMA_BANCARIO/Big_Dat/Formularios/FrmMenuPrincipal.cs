using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.IO;
using Microsoft.Web.WebView2.Core;

namespace SISTEMA_BANCARIO.Big_Dat.Formularios
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();

           

        }


        private void btnClientes_Click(object sender, EventArgs e)
        {

            FrmClientes frm = new FrmClientes();
            frm.ShowDialog();
        }

        private void btnAuditoria_Click(object sender, EventArgs e)
        {
            FrmAuditoria frm = new FrmAuditoria();
            frm.ShowDialog();
        }

        private void btnCuentas_Click(object sender, EventArgs e)
        {
            FrmCuentas frm = new FrmCuentas();
            frm.ShowDialog();
        }

        private void btnPrestamos_Click(object sender, EventArgs e)
        {
            FrmPrestamos frm = new FrmPrestamos();
            frm.ShowDialog();
        }

        private void btnTarjetas_Click(object sender, EventArgs e)
        {
            FrmTarjetas frm = new FrmTarjetas();
            frm.ShowDialog();
        }

        private void btnMovimientos_Click(object sender, EventArgs e)
        {
            FrmMovimientos frm = new FrmMovimientos();
            frm.ShowDialog();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            // RUTA CORREGIDA: Apunta directamente a tus Documentos de OneDrive tal como sale en Power BI
            string rutaDashboard = @"C:\Users\DELL\OneDrive\Documentos\Tarea Final Banco BD.pbix";

            try
            {
                // El programa valida si el archivo existe en tus documentos
                if (File.Exists(rutaDashboard))
                {
                    MessageBox.Show("Abriendo el Módulo de Inteligencia de Negocios...\nPor favor, espere un momento.",
                                    "Carga de Business Intelligence", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ProcessStartInfo informacionProceso = new ProcessStartInfo
                    {
                        FileName = rutaDashboard,
                        UseShellExecute = true // Abre Power BI Desktop de forma nativa sin errores
                    };

                    Process.Start(informacionProceso);
                }
                else
                {
                    // Mensaje de control por si cambia de nombre el archivo
                    MessageBox.Show("No se pudo localizar el archivo analítico del Dashboard.\n" +
                                    "Asegúrese de que el archivo esté en: " + rutaDashboard,
                                    "Ruta No Encontrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al intentar comunicar con Power BI: {ex.Message}",
                                "Fallo de Integración", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
