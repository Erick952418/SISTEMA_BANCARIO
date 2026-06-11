using SISTEMA_BANCARIO.Big_Dat.Servicios;
using SISTEMA_BANCARIO.Big_Dat.Entidades;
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
    public partial class FrmCuentas : Form
    {

        private readonly CuentaService _cuentaService;
        private readonly ClienteService _clienteService;

        private int _idCuentaSeleccionada = 0;
        public FrmCuentas()
        {
            InitializeComponent();
            _cuentaService = new CuentaService();
            _clienteService = new ClienteService();
        }

        private void FrmCuentas_Load(object sender, EventArgs e)
        {
            CargarTiposCuenta();
            CargarClientes();
            CargarCuentas();
            CargarCuentasDestino();
        }

        private void CargarTiposCuenta()
        {
            cmbTipoCuenta.Items.Clear();

            cmbTipoCuenta.Items.Add("Ahorro en Córdobas");
            cmbTipoCuenta.Items.Add("Ahorro en Dólares");
            cmbTipoCuenta.Items.Add("Cuenta Corriente");

            cmbTipoCuenta.SelectedIndex = 0;
        }

        private void CargarCuentasDestino()
        {
            cmbCuentaDestino.DataSource = null;

            cmbCuentaDestino.DataSource = _cuentaService.ObtenerTodas();

            cmbCuentaDestino.DisplayMember = "NumeroCuenta";

            cmbCuentaDestino.ValueMember = "IdCuenta";
        }

        private void CargarClientes()
        {
            cmbClientes.DataSource = null;

            cmbClientes.DataSource =
                _clienteService.ObtenerTodos();

            cmbClientes.DisplayMember = "Nombre";

            cmbClientes.ValueMember = "IdCliente";
        }

        private void CargarCuentas()
        {
            dgvCuentas.DataSource = null;

            dgvCuentas.DataSource =
                _cuentaService.ObtenerTodas();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Cuenta cuenta = new Cuenta
                {
                    NumeroCuenta = txtNumeroCuenta.Text.Trim(),

                    TipoCuenta =
                        cmbTipoCuenta.Text,

                    IdCliente =
                        Convert.ToInt32(
                            cmbClientes.SelectedValue)
                };

                _cuentaService.CrearCuenta(cuenta);

                MessageBox.Show(
                    "Cuenta creada correctamente.");

                CargarCuentas();

                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvCuentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var itemSeleccionado = dgvCuentas.Rows[e.RowIndex].DataBoundItem;

                // Si la tabla actualmente tiene cargada una Cuenta
                if (itemSeleccionado is Cuenta cuenta)
                {
                    _idCuentaSeleccionada = cuenta.IdCuenta;
                    txtNumeroCuenta.Text = cuenta.NumeroCuenta;
                }
                // Si la tabla actualmente tiene cargados Movimientos, extraemos el ID de forma segura
                else if (itemSeleccionado is Movimiento movimiento)
                {
                    _idCuentaSeleccionada = movimiento.IdCuenta;
                    // Opcional: puedes buscar el número de cuenta o dejarlo intacto
                }
            }
        }

        private void btnDepositar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal monto =
                    Convert.ToDecimal(
                        txtMonto.Text);

                _cuentaService.Depositar(
                    _idCuentaSeleccionada,
                    monto);

                MessageBox.Show(
                    "Depósito realizado.");

                CargarCuentas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnRetirar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal monto =
                    Convert.ToDecimal(
                        txtMonto.Text);

                _cuentaService.Retirar(
                    _idCuentaSeleccionada,
                    monto);

                MessageBox.Show(
                    "Retiro realizado.");

                CargarCuentas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTransferir_Click(object sender, EventArgs e)
        {
            try
            {
                decimal monto =
                    Convert.ToDecimal(
                        txtMonto.Text);

                int destino =
                    Convert.ToInt32(
                        cmbCuentaDestino.SelectedValue);

                _cuentaService.Transferir(
                    _idCuentaSeleccionada,
                    destino,
                    monto);

                MessageBox.Show(
                    "Transferencia realizada.");

                CargarCuentas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal saldo =
                    _cuentaService.ConsultarSaldo(
                        _idCuentaSeleccionada);

                MessageBox.Show(
                    $"Saldo actual: C$ {saldo:N2}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                _cuentaService.DesactivarCuenta(
                    _idCuentaSeleccionada);

                MessageBox.Show(
                    "Cuenta desactivada.");

                CargarCuentas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMovimientos_Click(object sender, EventArgs e)
        {
            try
            {
                dgvCuentas.DataSource =
                    _cuentaService.ObtenerMovimientos(
                        _idCuentaSeleccionada);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Limpiar()
        {
            txtNumeroCuenta.Clear();

            txtMonto.Clear();

            _idCuentaSeleccionada = 0;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
