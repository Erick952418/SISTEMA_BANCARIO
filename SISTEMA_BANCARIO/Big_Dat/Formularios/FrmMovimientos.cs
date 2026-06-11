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
    public partial class FrmMovimientos : Form
    {
        private readonly MovimientoService _movimientoService;

        public FrmMovimientos()
        {
            InitializeComponent();
            _movimientoService = new MovimientoService();
        }

        private void FrmMovimientos_Load(object sender, EventArgs e)
        {
            CargarMovimientos();
        }

        private void CargarMovimientos()
        {
            try
            {
                dgvMovimientos.DataSource = null;
                dgvMovimientos.DataSource = _movimientoService.ObtenerTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBuscarCuenta_Click(object sender, EventArgs e)
        {
            try
            {
                int idCuenta = Convert.ToInt32(txtCuenta.Text);

                dgvMovimientos.DataSource =
                    _movimientoService.ObtenerPorCuenta(idCuenta);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBuscarFecha_Click(object sender, EventArgs e)
        {
            try
            {
                dgvMovimientos.DataSource =
                    _movimientoService.ObtenerPorFecha(dtpFecha.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUltimos_Click(object sender, EventArgs e)
        {
            try
            {
                int cantidad = Convert.ToInt32(txtCantidad.Text);

                dgvMovimientos.DataSource =
                    _movimientoService.ObtenerUltimos(cantidad);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTotalHoy_Click(object sender, EventArgs e)
        {
            try
            {
                decimal total =
                    _movimientoService.TotalMovidoHoy();

                MessageBox.Show(
                    $"Total movido hoy: C$ {total:N2}",
                    "Reporte");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCantidadHoy_Click(object sender, EventArgs e)
        {
            try
            {
                int cantidad =
                    _movimientoService.CantidadMovimientosHoy();

                MessageBox.Show(
                    $"Movimientos realizados hoy: {cantidad}",
                    "Reporte");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMaximo_Click(object sender, EventArgs e)
        {
            try
            {
                decimal monto =
                    _movimientoService.MontoMaximo();

                MessageBox.Show(
                    $"Movimiento más alto: C$ {monto:N2}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMinimo_Click(object sender, EventArgs e)
        {
            try
            {
                decimal monto =
                    _movimientoService.MontoMinimo();

                MessageBox.Show(
                    $"Movimiento más bajo: C$ {monto:N2}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPromedio_Click(object sender, EventArgs e)
        {
            try
            {
                decimal promedio =
                    _movimientoService.PromedioMovimientos();

                MessageBox.Show(
                    $"Promedio de movimientos: C$ {promedio:N2}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTotalMovimientos_Click(object sender, EventArgs e)
        {
            try
            {
                int total =
                    _movimientoService.TotalMovimientos();

                MessageBox.Show(
                    $"Total de movimientos registrados: {total}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarMovimientos();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCuenta.Clear();

            txtCantidad.Clear();

            dtpFecha.Value = DateTime.Now;

            CargarMovimientos();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
