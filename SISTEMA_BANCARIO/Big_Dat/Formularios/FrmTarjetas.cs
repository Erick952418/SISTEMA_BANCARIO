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
    public partial class FrmTarjetas : Form
    {
        private readonly TarjetaService _tarjetaService;
        private readonly ClienteService _clienteService;


        private int _idTarjetaSeleccionada = 0;

        public FrmTarjetas()
        {
            InitializeComponent();
            _tarjetaService = new TarjetaService();
            _clienteService = new ClienteService();

            // ──> ¡ESTA LÍNEA OBLIGA AL FORMULARIO A CARGAR LOS DATOS AL ABRIRSE! <──
            this.Load += new System.EventHandler(this.FrmTarjetas_Load);

            cmbTipoTarjeta.Items.Add("Visa Clásica");
            cmbTipoTarjeta.Items.Add("Visa Oro");
            cmbTipoTarjeta.Items.Add("Mastercard");
            cmbTipoTarjeta.Items.Add("Mastercard Oro");

            // Configuración de Estados de la Tarjeta
            cmbEstado.Items.Add("ACTIVA");
            cmbEstado.Items.Add("BLOQUEADA");
            cmbEstado.Items.Add("CANCELADA");
        }
        private void CargarClientes()
        {
            try
            {
                cmbClientes.DataSource = null;
                cmbClientes.DataSource = _clienteService.ObtenerTodos();
                cmbClientes.DisplayMember = "Nombre"; // O "NombreCompleto" si lo implementaste
                cmbClientes.ValueMember = "IdCliente";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar catálogos de clientes: {ex.Message}");
            }
        }

        private void CargarTarjetas()
        {
            dgvTarjetas.DataSource = null;
            dgvTarjetas.DataSource = _tarjetaService.ObtenerTodas();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Tarjeta tarjeta = new Tarjeta
                {
                    NumeroTarjeta = txtNumeroTarjeta.Text.Trim(),
                    TipoTarjeta = cmbTipoTarjeta.Text,
                    LimiteCredito = Convert.ToDecimal(txtLimite.Text),
                    IdCliente = Convert.ToInt32(cmbClientes.SelectedValue)
                };

                _tarjetaService.CrearTarjeta(tarjeta);

                MessageBox.Show("Tarjeta registrada correctamente.");

                Limpiar();
                CargarTarjetas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idTarjetaSeleccionada == 0)
                {
                    MessageBox.Show("Seleccione una tarjeta.");
                    return;
                }

                Tarjeta tarjeta = new Tarjeta
                {
                    IdTarjeta = _idTarjetaSeleccionada,
                    NumeroTarjeta = txtNumeroTarjeta.Text.Trim(), // <- Necesario para no perderlo
                    TipoTarjeta = cmbTipoTarjeta.Text,
                    LimiteCredito = Convert.ToDecimal(txtLimite.Text),
                    SaldoUtilizado = Convert.ToDecimal(txtSaldoUtilizado.Text),
                    IdCliente = Convert.ToInt32(cmbClientes.SelectedValue), // <- ¡Evita el error FK!
                    Estado = cmbEstado.Text
                };

                _tarjetaService.Actualizar(tarjeta);

                MessageBox.Show("Tarjeta actualizada.");

                Limpiar();
                CargarTarjetas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvTarjetas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Tarjeta tarjeta = (Tarjeta)dgvTarjetas.Rows[e.RowIndex].DataBoundItem;

                _idTarjetaSeleccionada = tarjeta.IdTarjeta;
                txtNumeroTarjeta.Text = tarjeta.NumeroTarjeta;
                cmbTipoTarjeta.Text = tarjeta.TipoTarjeta;
                txtLimite.Text = tarjeta.LimiteCredito.ToString();
                txtSaldoUtilizado.Text = tarjeta.SaldoUtilizado.ToString();
                cmbEstado.Text = tarjeta.Estado;
                cmbClientes.SelectedValue = tarjeta.IdCliente;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idTarjetaSeleccionada == 0)
                {
                    MessageBox.Show("Seleccione una tarjeta.");
                    return;
                }

                DialogResult respuesta =
                    MessageBox.Show(
                        "¿Desea eliminar esta tarjeta?",
                        "Confirmar",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    _tarjetaService.Eliminar(_idTarjetaSeleccionada);

                    MessageBox.Show("Tarjeta eliminada.");

                    Limpiar();
                    CargarTarjetas();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCreditoDisponible_Click(object sender, EventArgs e)
        {

            try
            {
                if (_idTarjetaSeleccionada == 0)
                {
                    MessageBox.Show("Por favor, seleccione una tarjeta de la lista primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal disponible = _tarjetaService.ObtenerCreditoDisponible(_idTarjetaSeleccionada);
                MessageBox.Show($"Crédito disponible: C$ {disponible:N2}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPorcentajeUso_Click(object sender, EventArgs e)
        {
            try
            {
                decimal porcentaje =
                    _tarjetaService.ObtenerPorcentajeUso(_idTarjetaSeleccionada);

                MessageBox.Show($"Porcentaje utilizado: {porcentaje:N2}%");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTotalTarjetas_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
               $"Total tarjetas: {_tarjetaService.CantidadTarjetas()}");
        }

        private void btnTotlaCredito_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"Crédito otorgado: C$ {_tarjetaService.TotalCreditoOtorgado():N2}");
        }

        private void Limpiar()
        {
            txtNumeroTarjeta.Clear();
            txtLimite.Clear();
            txtSaldoUtilizado.Clear();

            cmbTipoTarjeta.SelectedIndex = -1;
            cmbEstado.SelectedIndex = -1;

            _idTarjetaSeleccionada = 0;

            txtNumeroTarjeta.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmTarjetas_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarTarjetas();
        }
    }
}
