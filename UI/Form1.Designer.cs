namespace UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabClientes = new TabPage();
            tabCanchas = new TabPage();
            tabReservas = new TabPage();

            // Clientes
            lblTituloClientes = new Label();
            lblIdClienteMod = new Label();
            txtIdClienteMod = new TextBox();
            lblNombreCliente = new Label();
            txtNombreCliente = new TextBox();
            lblApellidoCliente = new Label();
            txtApellidoCliente = new TextBox();
            lblDniCliente = new Label();
            txtDniCliente = new TextBox();
            lblTelefonoCliente = new Label();
            txtTelefonoCliente = new TextBox();
            btnAltaCliente = new Button();
            btnModificarCliente = new Button();
            btnEliminarCliente = new Button();
            dgvClientes = new DataGridView();

            // Canchas
            lblTituloCanchas = new Label();
            lblNumeroCancha = new Label();
            txtNumeroCancha = new TextBox();
            lblPrecioCancha = new Label();
            txtPrecioCancha = new TextBox();
            btnAltaCancha = new Button();
            dgvCanchas = new DataGridView();

            // Reservas
            lblTituloReservas = new Label();
            lblClienteReserva = new Label();
            cmbClienteReserva = new ComboBox();
            lblCanchaReserva = new Label();
            cmbCanchaReserva = new ComboBox();
            lblFechaHora = new Label();
            dtpFechaHora = new DateTimePicker();
            lblDuracion = new Label();
            numDuracion = new NumericUpDown();
            btnAltaReserva = new Button();
            lblIdReservaCancelar = new Label();
            txtIdReservaCancelar = new TextBox();
            btnCancelarReserva = new Button();
            dgvReservas = new DataGridView();

            tabControl1.SuspendLayout();
            tabClientes.SuspendLayout();
            tabCanchas.SuspendLayout();
            tabReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCanchas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDuracion).BeginInit();
            SuspendLayout();

            // ================== TAB CONTROL ==================
            tabControl1.Controls.Add(tabClientes);
            tabControl1.Controls.Add(tabCanchas);
            tabControl1.Controls.Add(tabReservas);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1100, 700);

            // ================== TAB CLIENTES ==================
            tabClientes.Text = "Clientes";
            tabClientes.Padding = new Padding(3);
            tabClientes.BackColor = SystemColors.Control;

            lblTituloClientes.AutoSize = true;
            lblTituloClientes.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloClientes.Location = new Point(20, 15);
            lblTituloClientes.Text = "Gestion de Clientes";

            lblIdClienteMod.AutoSize = true;
            lblIdClienteMod.Location = new Point(20, 60);
            lblIdClienteMod.Text = "ID (solo para modificar/eliminar)";

            txtIdClienteMod.Location = new Point(20, 82);
            txtIdClienteMod.Size = new Size(300, 27);

            lblNombreCliente.AutoSize = true;
            lblNombreCliente.Location = new Point(20, 118);
            lblNombreCliente.Text = "Nombre";

            txtNombreCliente.Location = new Point(20, 140);
            txtNombreCliente.Size = new Size(300, 27);

            lblApellidoCliente.AutoSize = true;
            lblApellidoCliente.Location = new Point(20, 176);
            lblApellidoCliente.Text = "Apellido";

            txtApellidoCliente.Location = new Point(20, 198);
            txtApellidoCliente.Size = new Size(300, 27);

            lblDniCliente.AutoSize = true;
            lblDniCliente.Location = new Point(20, 234);
            lblDniCliente.Text = "DNI";

            txtDniCliente.Location = new Point(20, 256);
            txtDniCliente.Size = new Size(300, 27);

            lblTelefonoCliente.AutoSize = true;
            lblTelefonoCliente.Location = new Point(20, 292);
            lblTelefonoCliente.Text = "Telefono";

            txtTelefonoCliente.Location = new Point(20, 314);
            txtTelefonoCliente.Size = new Size(300, 27);

            btnAltaCliente.Location = new Point(20, 360);
            btnAltaCliente.Size = new Size(300, 35);
            btnAltaCliente.Text = "Alta";
            btnAltaCliente.UseVisualStyleBackColor = true;
            btnAltaCliente.Click += btnAltaCliente_Click;

            btnModificarCliente.Location = new Point(20, 405);
            btnModificarCliente.Size = new Size(145, 35);
            btnModificarCliente.Text = "Modificar";
            btnModificarCliente.UseVisualStyleBackColor = true;
            btnModificarCliente.Click += btnModificarCliente_Click;

            btnEliminarCliente.Location = new Point(175, 405);
            btnEliminarCliente.Size = new Size(145, 35);
            btnEliminarCliente.Text = "Eliminar";
            btnEliminarCliente.UseVisualStyleBackColor = true;
            btnEliminarCliente.Click += btnEliminarCliente_Click;

            dgvClientes.Location = new Point(350, 60);
            dgvClientes.Size = new Size(730, 590);
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            tabClientes.Controls.Add(lblTituloClientes);
            tabClientes.Controls.Add(lblIdClienteMod);
            tabClientes.Controls.Add(txtIdClienteMod);
            tabClientes.Controls.Add(lblNombreCliente);
            tabClientes.Controls.Add(txtNombreCliente);
            tabClientes.Controls.Add(lblApellidoCliente);
            tabClientes.Controls.Add(txtApellidoCliente);
            tabClientes.Controls.Add(lblDniCliente);
            tabClientes.Controls.Add(txtDniCliente);
            tabClientes.Controls.Add(lblTelefonoCliente);
            tabClientes.Controls.Add(txtTelefonoCliente);
            tabClientes.Controls.Add(btnAltaCliente);
            tabClientes.Controls.Add(btnModificarCliente);
            tabClientes.Controls.Add(btnEliminarCliente);
            tabClientes.Controls.Add(dgvClientes);

            // ================== TAB CANCHAS ==================
            tabCanchas.Text = "Canchas";
            tabCanchas.Padding = new Padding(3);
            tabCanchas.BackColor = SystemColors.Control;

            lblTituloCanchas.AutoSize = true;
            lblTituloCanchas.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloCanchas.Location = new Point(20, 15);
            lblTituloCanchas.Text = "Gestion de Canchas";

            lblNumeroCancha.AutoSize = true;
            lblNumeroCancha.Location = new Point(20, 60);
            lblNumeroCancha.Text = "Numero";

            txtNumeroCancha.Location = new Point(20, 82);
            txtNumeroCancha.Size = new Size(300, 27);

            lblPrecioCancha.AutoSize = true;
            lblPrecioCancha.Location = new Point(20, 118);
            lblPrecioCancha.Text = "Precio por hora";

            txtPrecioCancha.Location = new Point(20, 140);
            txtPrecioCancha.Size = new Size(300, 27);

            btnAltaCancha.Location = new Point(20, 190);
            btnAltaCancha.Size = new Size(300, 35);
            btnAltaCancha.Text = "Alta Cancha";
            btnAltaCancha.UseVisualStyleBackColor = true;
            btnAltaCancha.Click += btnAltaCancha_Click;

            dgvCanchas.Location = new Point(350, 60);
            dgvCanchas.Size = new Size(730, 590);
            dgvCanchas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            tabCanchas.Controls.Add(lblTituloCanchas);
            tabCanchas.Controls.Add(lblNumeroCancha);
            tabCanchas.Controls.Add(txtNumeroCancha);
            tabCanchas.Controls.Add(lblPrecioCancha);
            tabCanchas.Controls.Add(txtPrecioCancha);
            tabCanchas.Controls.Add(btnAltaCancha);
            tabCanchas.Controls.Add(dgvCanchas);

            // ================== TAB RESERVAS ==================
            tabReservas.Text = "Reservas";
            tabReservas.Padding = new Padding(3);
            tabReservas.BackColor = SystemColors.Control;

            lblTituloReservas.AutoSize = true;
            lblTituloReservas.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloReservas.Location = new Point(20, 15);
            lblTituloReservas.Text = "Gestion de Reservas";

            lblClienteReserva.AutoSize = true;
            lblClienteReserva.Location = new Point(20, 60);
            lblClienteReserva.Text = "Cliente";

            cmbClienteReserva.Location = new Point(20, 82);
            cmbClienteReserva.Size = new Size(300, 28);
            cmbClienteReserva.DropDownStyle = ComboBoxStyle.DropDownList;

            lblCanchaReserva.AutoSize = true;
            lblCanchaReserva.Location = new Point(20, 118);
            lblCanchaReserva.Text = "Cancha";

            cmbCanchaReserva.Location = new Point(20, 140);
            cmbCanchaReserva.Size = new Size(300, 28);
            cmbCanchaReserva.DropDownStyle = ComboBoxStyle.DropDownList;

            lblFechaHora.AutoSize = true;
            lblFechaHora.Location = new Point(20, 176);
            lblFechaHora.Text = "Fecha y Hora de Inicio";

            dtpFechaHora.Location = new Point(20, 198);
            dtpFechaHora.Size = new Size(300, 27);
            dtpFechaHora.Format = DateTimePickerFormat.Custom;
            dtpFechaHora.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaHora.ShowUpDown = true;

            lblDuracion.AutoSize = true;
            lblDuracion.Location = new Point(20, 234);
            lblDuracion.Text = "Duracion (horas)";

            numDuracion.Location = new Point(20, 256);
            numDuracion.Size = new Size(300, 27);
            numDuracion.Minimum = 1;
            numDuracion.Maximum = 3;
            numDuracion.Value = 1;

            btnAltaReserva.Location = new Point(20, 300);
            btnAltaReserva.Size = new Size(300, 35);
            btnAltaReserva.Text = "Confirmar Reserva";
            btnAltaReserva.UseVisualStyleBackColor = true;
            btnAltaReserva.Click += btnAltaReserva_Click;

            lblIdReservaCancelar.AutoSize = true;
            lblIdReservaCancelar.Location = new Point(20, 360);
            lblIdReservaCancelar.Text = "ID de Reserva a cancelar";

            txtIdReservaCancelar.Location = new Point(20, 382);
            txtIdReservaCancelar.Size = new Size(300, 27);

            btnCancelarReserva.Location = new Point(20, 415);
            btnCancelarReserva.Size = new Size(300, 35);
            btnCancelarReserva.Text = "Cancelar Reserva";
            btnCancelarReserva.UseVisualStyleBackColor = true;
            btnCancelarReserva.Click += btnCancelarReserva_Click;

            dgvReservas.Location = new Point(350, 60);
            dgvReservas.Size = new Size(730, 590);
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            tabReservas.Controls.Add(lblTituloReservas);
            tabReservas.Controls.Add(lblClienteReserva);
            tabReservas.Controls.Add(cmbClienteReserva);
            tabReservas.Controls.Add(lblCanchaReserva);
            tabReservas.Controls.Add(cmbCanchaReserva);
            tabReservas.Controls.Add(lblFechaHora);
            tabReservas.Controls.Add(dtpFechaHora);
            tabReservas.Controls.Add(lblDuracion);
            tabReservas.Controls.Add(numDuracion);
            tabReservas.Controls.Add(btnAltaReserva);
            tabReservas.Controls.Add(lblIdReservaCancelar);
            tabReservas.Controls.Add(txtIdReservaCancelar);
            tabReservas.Controls.Add(btnCancelarReserva);
            tabReservas.Controls.Add(dgvReservas);

            // ================== FORM ==================
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "PadelClub - Sistema de Alquiler de Canchas";
            Load += Form1_Load;

            tabControl1.ResumeLayout(false);
            tabClientes.ResumeLayout(false);
            tabClientes.PerformLayout();
            tabCanchas.ResumeLayout(false);
            tabCanchas.PerformLayout();
            tabReservas.ResumeLayout(false);
            tabReservas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCanchas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDuracion).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabClientes;
        private TabPage tabCanchas;
        private TabPage tabReservas;

        // Clientes
        private Label lblTituloClientes;
        private Label lblIdClienteMod;
        private TextBox txtIdClienteMod;
        private Label lblNombreCliente;
        private TextBox txtNombreCliente;
        private Label lblApellidoCliente;
        private TextBox txtApellidoCliente;
        private Label lblDniCliente;
        private TextBox txtDniCliente;
        private Label lblTelefonoCliente;
        private TextBox txtTelefonoCliente;
        private Button btnAltaCliente;
        private Button btnModificarCliente;
        private Button btnEliminarCliente;
        private DataGridView dgvClientes;

        // Canchas
        private Label lblTituloCanchas;
        private Label lblNumeroCancha;
        private TextBox txtNumeroCancha;
        private Label lblPrecioCancha;
        private TextBox txtPrecioCancha;
        private Button btnAltaCancha;
        private DataGridView dgvCanchas;

        // Reservas
        private Label lblTituloReservas;
        private Label lblClienteReserva;
        private ComboBox cmbClienteReserva;
        private Label lblCanchaReserva;
        private ComboBox cmbCanchaReserva;
        private Label lblFechaHora;
        private DateTimePicker dtpFechaHora;
        private Label lblDuracion;
        private NumericUpDown numDuracion;
        private Button btnAltaReserva;
        private Label lblIdReservaCancelar;
        private TextBox txtIdReservaCancelar;
        private Button btnCancelarReserva;
        private DataGridView dgvReservas;
    }
}
