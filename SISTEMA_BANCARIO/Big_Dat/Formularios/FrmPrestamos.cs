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
    public partial class FrmPrestamos : Form
    {
        private readonly PrestamoService _prestamoService;
        private readonly ClienteService _clienteService;

        private int _idPrestamoSeleccionado = 0;

        public FrmPrestamos()
        {
            InitializeComponent();

            _prestamoService = new PrestamoService();
            _clienteService = new ClienteService();
        }

        private void FrmPrestamos_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarPrestamos();
        }

        private void CargarClientes()
        {
            try
            {
                cmbClientes.DataSource = null;
                cmbClientes.DataSource = _clienteService.ObtenerTodos();

                // Si agregaste NombreCompleto en Cliente.cs
                cmbClientes.DisplayMember = "NombreCompleto";

                // Si no existe NombreCompleto usa:
                // cmbClientes.DisplayMember = "Nombre";

                cmbClientes.ValueMember = "IdCliente";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes: {ex.Message}");
            }
        }

        private void CargarPrestamos()
        {
            try
            {
                dgvPrestamos.DataSource = null;
                dgvPrestamos.DataSource = _prestamoService.ObtenerTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar préstamos: {ex.Message}");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Prestamo prestamo = new Prestamo
                {
                    Monto = Convert.ToDecimal(txtMonto.Text),

                    TasaInteres = Convert.ToDecimal(txtTasa.Text),

                    PlazoMeses = Convert.ToInt32(txtPlazo.Text),

                    CuotaMensual = Convert.ToDecimal(txtCuota.Text),

                    IdCliente = Convert.ToInt32(cmbClientes.SelectedValue)
                };

                _prestamoService.CrearPrestamo(prestamo);

                MessageBox.Show(
                    "Préstamo registrado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarPrestamos();

                Limpiar();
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

        private void dgvPrestamos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Prestamo prestamo =
                    (Prestamo)dgvPrestamos.Rows[e.RowIndex].DataBoundItem;

                _idPrestamoSeleccionado = prestamo.IdPrestamo;

                txtMonto.Text = prestamo.Monto.ToString();

                txtTasa.Text = prestamo.TasaInteres.ToString();

                txtPlazo.Text = prestamo.PlazoMeses.ToString();

                txtCuota.Text = prestamo.CuotaMensual.ToString();

                cmbClientes.SelectedValue = prestamo.IdCliente;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idPrestamoSeleccionado == 0)
                {
                    MessageBox.Show("Por favor, seleccione un préstamo de la tabla antes de intentar editar.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Prestamo prestamo = new Prestamo
                {
                    IdPrestamo = _idPrestamoSeleccionado,
                    Monto = Convert.ToDecimal(txtMonto.Text),
                    TasaInteres = Convert.ToDecimal(txtTasa.Text),
                    PlazoMeses = Convert.ToInt32(txtPlazo.Text),
                    CuotaMensual = Convert.ToDecimal(txtCuota.Text),
                    IdCliente = Convert.ToInt32(cmbClientes.SelectedValue), // Aseguramos que no vaya en 0
                    Estado = "Activo"
                };

                _prestamoService.Actualizar(prestamo);

                MessageBox.Show("Préstamo modificado y actualizado correctamente en el sistema.",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarPrestamos();
                Limpiar();
            }
            catch (Exception ex)
            {
                // Rompemos el misterio: aquí saltará el mensaje exacto de SQL Server
                MessageBox.Show($"Error detallado: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idPrestamoSeleccionado == 0)
                {
                    MessageBox.Show("Seleccione un préstamo.");
                    return;
                }

                DialogResult respuesta =
                    MessageBox.Show(
                        "¿Desea eliminar el préstamo?",
                        "Confirmar",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    _prestamoService.Eliminar(_idPrestamoSeleccionado);

                    MessageBox.Show(
                        "Préstamo eliminado correctamente.");

                    CargarPrestamos();

                    Limpiar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTotalPrestamo_Click(object sender, EventArgs e)
        {
            try
            {
                decimal total =
                    _prestamoService.TotalPrestado();

                MessageBox.Show(
                    $"Total prestado: C$ {total:N2}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCantidad_Click(object sender, EventArgs e)
        {
            try
            {
                int cantidad =
                    _prestamoService.CantidadPrestamos();

                MessageBox.Show(
                    $"Cantidad de préstamos: {cantidad}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            txtMonto.Clear();

            txtTasa.Clear();

            txtPlazo.Clear();

            txtCuota.Clear();

            _idPrestamoSeleccionado = 0;

            if (cmbClientes.Items.Count > 0)
            {
                cmbClientes.SelectedIndex = 0;
            }

            txtMonto.Focus();
        }

        private void brnRegresar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
