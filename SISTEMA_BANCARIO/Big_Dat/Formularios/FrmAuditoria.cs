using SISTEMA_BANCARIO.Big_Dat.Entidades;
using SISTEMA_BANCARIO.Big_Dat.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SISTEMA_BANCARIO.Big_Dat.Formularios
{
    public partial class FrmAuditoria : Form
    {
        // CORECCIÓN: Inyectamos los servicios sugeridos para el correcto funcionamiento
        private readonly AuditoriaService _auditoriaService;
        private readonly ClienteService _clienteService;
        private readonly CuentaService _cuentaService;

        public FrmAuditoria()
        {
            InitializeComponent();

            // Inicialización de todas las capas de servicio en memoria
            _auditoriaService = new AuditoriaService();
            _clienteService = new ClienteService();
            _cuentaService = new CuentaService();

            // Configuración visual de elementos desplegables
            ConfigurarCombos();

            // CORRECCIÓN DEFENSIVA: Forzamos la carga directa aquí para romper el "Cuadro Gris"
            CargarAuditorias();
        }

        private void ConfigurarCombos()
        {
            // Opciones de Tablas Afectadas en tu Sistema Bancario
            cmbTabla.Items.Clear();
            cmbTabla.Items.Add("Clientes");
            cmbTabla.Items.Add("Cuentas");
            cmbTabla.Items.Add("Tarjetas");
            cmbTabla.Items.Add("Prestamos");
            cmbTabla.Items.Add("Movimientos");
            cmbTabla.DropDownStyle = ComboBoxStyle.DropDownList;

            // Opciones de Operaciones DML estándar de tus Triggers/Procedimientos
            cmbOperacion.Items.Clear();
            cmbOperacion.Items.Add("INSERT");
            cmbOperacion.Items.Add("UPDATE");
            cmbOperacion.Items.Add("DELETE");
            cmbOperacion.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void FrmAuditoria_Load(object sender, EventArgs e)
        {
            CargarAuditorias();
        }

        private void CargarAuditorias()
        {
            try
            {
                dgvAuditoria.DataSource = null;
                dgvAuditoria.DataSource = _auditoriaService.ObtenerTodas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error de Carga",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBuscarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    MessageBox.Show("Por favor, digite un usuario para filtrar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // CORRECCIÓN: Reseteo del DataSource previo a la asignación
                dgvAuditoria.DataSource = null;
                dgvAuditoria.DataSource = _auditoriaService.ObtenerPorUsuario(txtUsuario.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBuscarTabla_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbTabla.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione una tabla del menú desplegable.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dgvAuditoria.DataSource = null;
                dgvAuditoria.DataSource = _auditoriaService.ObtenerPorTabla(cmbTabla.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBuscarOperacion_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbOperacion.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un tipo de operación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dgvAuditoria.DataSource = null;
                dgvAuditoria.DataSource = _auditoriaService.ObtenerPorOperacion(cmbOperacion.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHoy_Click(object sender, EventArgs e)
        {
            try
            {
                dgvAuditoria.DataSource = null;
                dgvAuditoria.DataSource = _auditoriaService.ObtenerOperacionesHoy();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            try
            {
                int total = _auditoriaService.TotalOperaciones();
                MessageBox.Show($"Total de operaciones auditadas: {total}", "Reporte", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnTotalHoy_Click(object sender, EventArgs e)
        {
            try
            {
                int total = _auditoriaService.TotalOperacionesHoy();
                MessageBox.Show($"Operaciones realizadas hoy: {total}", "Reporte", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnPorTabla_Click(object sender, EventArgs e)
        {
            try
            {
                Dictionary<string, int> datos = _auditoriaService.OperacionesPorTabla();
                string mensaje = "";
                foreach (var item in datos) { mensaje += $"{item.Key}: {item.Value}\n"; }
                MessageBox.Show(mensaje, "Operaciones por Tabla", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnPorUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                Dictionary<string, int> datos = _auditoriaService.OperacionesPorUsuario();
                string mensaje = "";
                foreach (var item in datos) { mensaje += $"{item.Key}: {item.Value}\n"; }
                MessageBox.Show(mensaje, "Operaciones por Usuario", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnPorTipo_Click(object sender, EventArgs e)
        {
            try
            {
                Dictionary<string, int> datos = _auditoriaService.OperacionesPorTipo();
                string mensaje = "";
                foreach (var item in datos) { mensaje += $"{item.Key}: {item.Value}\n"; }
                MessageBox.Show(mensaje, "Operaciones por Tipo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarAuditorias();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            cmbTabla.SelectedIndex = -1;
            cmbOperacion.SelectedIndex = -1;
            CargarAuditorias();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvAuditoria_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // CORRECCIÓN: Traslado interactivo seguro de renglón a controles de búsqueda
            if (e.RowIndex >= 0)
            {
                if (dgvAuditoria.Rows[e.RowIndex].DataBoundItem is Auditoria auditoria)
                {
                    txtUsuario.Text = auditoria.UsuarioSistema;
                    cmbTabla.Text = auditoria.TablaAfectada;
                    cmbOperacion.Text = auditoria.Operacion;
                }
            }
        }
    }
}
