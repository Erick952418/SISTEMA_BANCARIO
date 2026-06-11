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
    public partial class FrmClientes : Form
    {

        private readonly ClienteService _clienteService;
        private int _idClienteSeleccionado = 0;



        public FrmClientes()
        {
            InitializeComponent();
            _clienteService = new ClienteService();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void CargarClientes()
        {
            try
            {
                dgvClientes.DataSource = null;
                dgvClientes.DataSource = _clienteService.ObtenerTodos();

                // OCULTAR COLUMNAS INTERNAS DEL ORM PARA QUE LA UI SE VEA LIMPIA
                if (dgvClientes.Columns.Contains("Cuentas")) dgvClientes.Columns["Cuentas"].Visible = false;
                if (dgvClientes.Columns.Contains("Prestamos")) dgvClientes.Columns["Prestamos"].Visible = false;
                if (dgvClientes.Columns.Contains("Tarjetas")) dgvClientes.Columns["Tarjetas"].Visible = false;
                if (dgvClientes.Columns.Contains("Direccion")) dgvClientes.Columns["Direccion"].Visible = false;
                if (dgvClientes.Columns.Contains("Correo")) dgvClientes.Columns["Correo"].Visible = false;
                if (dgvClientes.Columns.Contains("FechaRegistro")) dgvClientes.Columns["FechaRegistro"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validación defensiva básica en la UI
                if (string.IsNullOrWhiteSpace(txtCedula.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("La Cédula y el Nombre son campos obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Cliente cliente = new Cliente
                {
                    Cedula = txtCedula.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
                };

                _clienteService.Agregar(cliente);
                MessageBox.Show("Cliente registrado correctamente en el sistema bancario.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                CargarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];

                _idClienteSeleccionado = Convert.ToInt32(fila.Cells["IdCliente"].Value);
                txtCedula.Text = Convert.ToString(fila.Cells["Cedula"].Value);
                txtNombre.Text = Convert.ToString(fila.Cells["Nombre"].Value);
                txtApellido.Text = Convert.ToString(fila.Cells["Apellido"].Value);

                // Manejo seguro del nulo gracias a Convert.ToString
                txtTelefono.Text = Convert.ToString(fila.Cells["Telefono"].Value);
            }
        }


        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idClienteSeleccionado == 0)
                {
                    MessageBox.Show("Por favor, seleccione un cliente de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Cliente cliente = new Cliente
                {
                    IdCliente = _idClienteSeleccionado,
                    Cedula = txtCedula.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
                };

                _clienteService.Actualizar(cliente);
                MessageBox.Show("Información del cliente actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                CargarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al Editar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idClienteSeleccionado == 0)
                {
                    MessageBox.Show("Por favor, seleccione el cliente que desea dar de baja.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Está completamente seguro de eliminar este cliente? Esta acción podría afectar sus cuentas asociadas.",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    _clienteService.Eliminar(_idClienteSeleccionado);
                    MessageBox.Show("El registro del cliente ha sido removido.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Limpiar();
                    CargarClientes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Paso 9: Limpiar controles
        private void Limpiar()
        {
            txtCedula.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            _idClienteSeleccionado = 0;
            txtCedula.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
