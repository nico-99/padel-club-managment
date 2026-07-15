using BLL;
using Entity;

namespace UI
{
    public partial class Form1 : Form
    {
        private ClienteBusiness clienteBusiness = new ClienteBusiness();
        private CanchaBusiness canchaBusiness = new CanchaBusiness();
        private ReservaBusiness reservaBusiness = new ReservaBusiness();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ActualizarTodo();
        }

        private void ActualizarTodo()
        {
            ActualizarDgvClientes();
            ActualizarDgvCanchas();
            ActualizarDgvReservas();
            ActualizarCombosReserva();
        }

        // ================== CLIENTES ==================
        private void ActualizarDgvClientes()
        {
            try
            {
                dgvClientes.DataSource = null;
                dgvClientes.DataSource = clienteBusiness.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAltaCliente_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente cliente = new Cliente
                {
                    Nombre = txtNombreCliente.Text,
                    Apellido = txtApellidoCliente.Text,
                    Dni = txtDniCliente.Text,
                    Telefono = txtTelefonoCliente.Text
                };
                clienteBusiness.CargarCliente(cliente);
                LimpiarCamposCliente();
                ActualizarDgvClientes();
                ActualizarCombosReserva();
                MessageBox.Show("Cliente cargado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnModificarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                clienteBusiness.Update(
                    Convert.ToInt32(txtIdClienteMod.Text),
                    txtNombreCliente.Text,
                    txtApellidoCliente.Text,
                    txtDniCliente.Text,
                    txtTelefonoCliente.Text);
                LimpiarCamposCliente();
                ActualizarDgvClientes();
                ActualizarCombosReserva();
                MessageBox.Show("Cliente modificado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                clienteBusiness.DeleteById(Convert.ToInt32(txtIdClienteMod.Text));
                LimpiarCamposCliente();
                ActualizarDgvClientes();
                ActualizarCombosReserva();
                MessageBox.Show("Cliente eliminado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LimpiarCamposCliente()
        {
            txtIdClienteMod.Text = "";
            txtNombreCliente.Text = "";
            txtApellidoCliente.Text = "";
            txtDniCliente.Text = "";
            txtTelefonoCliente.Text = "";
        }

        // ================== CANCHAS ==================
        private void ActualizarDgvCanchas()
        {
            try
            {
                dgvCanchas.DataSource = null;
                dgvCanchas.DataSource = canchaBusiness.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAltaCancha_Click(object sender, EventArgs e)
        {
            try
            {
                Cancha cancha = new Cancha
                {
                    Numero = Convert.ToInt32(txtNumeroCancha.Text),
                    PrecioHora = Convert.ToDecimal(txtPrecioCancha.Text)
                };
                canchaBusiness.CargarCancha(cancha);
                txtNumeroCancha.Text = "";
                txtPrecioCancha.Text = "";
                ActualizarDgvCanchas();
                ActualizarCombosReserva();
                MessageBox.Show("Cancha cargada correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ================== RESERVAS ==================
        private void ActualizarCombosReserva()
        {
            try
            {
                cmbClienteReserva.DisplayMember = "NombreCompleto";
                cmbClienteReserva.ValueMember = "IdCliente";
                cmbClienteReserva.DataSource = clienteBusiness.GetAll();

                cmbCanchaReserva.DisplayMember = "Numero";
                cmbCanchaReserva.ValueMember = "IdCancha";
                cmbCanchaReserva.DataSource = canchaBusiness.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ActualizarDgvReservas()
        {
            try
            {
                dgvReservas.DataSource = null;
                dgvReservas.DataSource = reservaBusiness.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAltaReserva_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbClienteReserva.SelectedValue == null || cmbCanchaReserva.SelectedValue == null)
                {
                    throw new Exception("Debe seleccionar cliente y cancha");
                }

                Reserva reserva = new Reserva
                {
                    Cliente = new Cliente { IdCliente = Convert.ToInt32(cmbClienteReserva.SelectedValue) },
                    Cancha = new Cancha { IdCancha = Convert.ToInt32(cmbCanchaReserva.SelectedValue) },
                    FechaHoraInicio = dtpFechaHora.Value,
                    DuracionHoras = Convert.ToInt32(numDuracion.Value)
                };
                reservaBusiness.CargarReserva(reserva);
                ActualizarDgvReservas();
                MessageBox.Show("Reserva cargada correctamente. Monto: $" + reserva.MontoTotal);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancelarReserva_Click(object sender, EventArgs e)
        {
            try
            {
                reservaBusiness.CancelarReserva(Convert.ToInt32(txtIdReservaCancelar.Text));
                txtIdReservaCancelar.Text = "";
                ActualizarDgvReservas();
                MessageBox.Show("Reserva cancelada correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
