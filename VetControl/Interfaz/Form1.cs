
using System;
using System.Drawing;
using System.Windows.Forms;
using VetControl.Interfaz;
using VetControl.Logica;
using System.Collections.Generic;

namespace VetControl
{
    public partial class Form1 : Form
    {
        // Administrador de las mascotas.
        private GestorMascotas gestor = new GestorMascotas();

        public Form1()
        {
            InitializeComponent();
            dgvMascotas.CellClick += dgvMascotas_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                this.MinimumSize = new Size(1000, 650);
                this.Text = "VetControl - Registro de mascotas";

                lblTotal.Text = "Mascotas: 0";
                lblEtapa.Text = "-";
                lblEtapa.BackColor = Color.White;

                dgvMascotas.ContextMenuStrip = cmsLista;
                lblFecha.Text = DateTime.Now.ToString("dddd dd 'de' MMMM 'de' yyyy");

                cboEspecie.DataSource = gestor.ObtenerEspecies();

                RefrescarTabla();
                ActualizarTotal();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }
        // Muestra mensajes en pantalla.
        private void MostrarMensaje(string texto, Color color)
        {
            lblMensaje.Text = texto;
            lblMensaje.ForeColor = color;
        }

        // Muestra los errores relacionados con la base de datos.
        private void MostrarError(Exception ex)
        {
            MessageBox.Show(
                "No se pudo completar la operación con la base de datos.\n\n" +
                ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // Actualiza el total de mascotas.
        private void ActualizarTotal()
        {
            lblTotal.Text = "Mascotas: " + gestor.CantidadMascotas();

            lblResumenPerros.Text =
            "Perros: " + gestor.ContarPorEspecie("Perro");

            lblResumenGatos.Text =
                "Gatos: " + gestor.ContarPorEspecie("Gato");

            lblResumen.Text =
                "Cachorros: " + gestor.ContarPorEtapa("Cachorro") +
                " · Adultos: " + gestor.ContarPorEtapa("Adulto") +
                " · Seniors: " + gestor.ContarPorEtapa("Senior");

            lblResumenIngresos.Text =
                "Ingresos: ₡" + gestor.CalcularIngresos().ToString("N0");
        }
        // Actualiza los datos de la tabla.
        private void RefrescarTabla()
        {
            MostrarLista(gestor.ObtenerTodas());
        }

        // Muestra una lista de mascotas en la tabla.
        private void MostrarLista(List<Mascota> lista)
        {
            dgvMascotas.DataSource = null;
            dgvMascotas.DataSource = lista;

            foreach (DataGridViewColumn columna in dgvMascotas.Columns)
            {
                columna.Visible = false;
            }

            dgvMascotas.Columns["Id"].Visible = false;
            dgvMascotas.Columns["Nombre"].Visible = true;
            dgvMascotas.Columns["Especie"].Visible = true;
            dgvMascotas.Columns["Etapa"].Visible = true;
            dgvMascotas.Columns["Servicio"].Visible = true;
            dgvMascotas.Columns["Total"].Visible = true;
            dgvMascotas.Columns["ProximoControl"].Visible = true;

            dgvMascotas.Columns["Total"].DefaultCellStyle.Format = "N2";
            dgvMascotas.Columns["ProximoControl"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }
        // Limpia los campos del formulario.
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            cboEspecie.SelectedIndex = -1;
            txtEdad.Clear();
            txtPeso.Clear();
            txtSexo.Clear();

            lblEtapa.Text = "-";
            lblEtapa.BackColor = Color.White;
            lblMeses.Text = "";
            lblCosto.Text = "";
            lblMensaje.Text = "";

            errorProvider1.Clear();
            txtNombre.Focus();
        }

        // Agrega una mascota.
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos())
                    return;

                string nombre = txtNombre.Text.Trim();
                string especie = cboEspecie.Text.Trim();
                int edad = int.Parse(txtEdad.Text);
                double peso = double.Parse(txtPeso.Text);
                char sexo = char.ToUpper(txtSexo.Text.Trim()[0]);
                string servicio = lstServicios.Text;

                Mascota mascota;

                if (especie.Equals("Perro", StringComparison.OrdinalIgnoreCase))
                {
                    mascota = new Perro(nombre, edad, peso, sexo, servicio);
                }
                else if (especie.Equals("Gato", StringComparison.OrdinalIgnoreCase))
                {
                    mascota = new Gato(nombre, edad, peso, sexo, servicio);
                }
                else
                {
                    mascota = new Mascota(nombre, especie, edad, peso, sexo, servicio);
                }

                if (!gestor.Agregar(mascota))
                {
                    errorProvider1.SetError(
                        txtNombre,
                        "Ya existe una mascota con ese nombre.");

                    MessageBox.Show(
                        "Ya existe una mascota con ese nombre.",
                        "Nombre duplicado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                string etapa = mascota.Etapa;
                lblEtapa.Text = etapa;

                switch (etapa)
                {
                    case "Cachorro":
                        lblEtapa.BackColor = Color.LightSkyBlue;
                        break;

                    case "Adulto":
                        lblEtapa.BackColor = Color.LightGreen;
                        break;

                    case "Senior":
                        lblEtapa.BackColor = Color.Khaki;
                        break;
                }

                lblMeses.Text = "Edad en meses: " + mascota.EdadEnMeses;

                decimal costoBase = mascota.ObtenerCostoBase();
                decimal descuento = mascota.CalcularDescuento();
                decimal impuesto = mascota.CalcularImpuesto();
                decimal total = mascota.Total;

                lblCosto.Text =
                    "Costo base: ₡" + costoBase.ToString("N2") +
                    "\nDescuento: ₡" + descuento.ToString("N2") +
                    "\nImpuesto (13%): ₡" + impuesto.ToString("N2") +
                    "\nTotal: ₡" + total.ToString("N2");

                RefrescarTabla();
                ActualizarTotal();

                MessageBox.Show(
                    "Mascota registrada correctamente.\n\n" +
                    "Próximo control: " + mascota.ProximoControl.ToString("dd/MM/yyyy"),
                    "VetControl",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarCampos();
                lstServicios.ClearSelected();

                MostrarMensaje(
                    "Mascota registrada: " + mascota.Nombre,
                    Color.Green);
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }


        // Valida los datos ingresados.
        private bool ValidarCampos()
        {
            errorProvider1.Clear();
            bool valido = true;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(
                    txtNombre,
                    "Ingrese el nombre de la mascota.");

                valido = false;
            }

            if (cboEspecie.SelectedIndex == -1)
            {
                errorProvider1.SetError(
                     cboEspecie,
                    "Seleccione la especie.");

                valido = false;
            }

            int edad;

            if (!int.TryParse(txtEdad.Text, out edad) ||
                edad < 0 || edad > 30)
            {
                errorProvider1.SetError(
                    txtEdad,
                    "La edad debe ser un número entre 0 y 30.");

                valido = false;
            }

            double peso;

            if (!double.TryParse(txtPeso.Text, out peso) || peso <= 0)
            {
                errorProvider1.SetError(
                    txtPeso,
                    "El peso debe ser mayor que cero.");

                valido = false;
            }

            string sexo = txtSexo.Text.Trim().ToUpper();

            if (sexo != "M" && sexo != "H")
            {
                errorProvider1.SetError(
                    txtSexo,
                    "Ingrese M para macho o H para hembra.");

                valido = false;
            }

            if (lstServicios.SelectedIndex == -1)
            {
                errorProvider1.SetError(
                    lstServicios,
                    "Seleccione un servicio.");

                valido = false;
            }

            return valido;
        }

        // Limpia los campos.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lstServicios.ClearSelected();
        }

        // Cambia el color del formulario.
        private void btnColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                this.BackColor = colorDialog1.Color;
            }
        }

        // Sale del programa.
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir de VetControl?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // Elimina la mascota seleccionada.
        private void eliminarToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            try
            {
                if (dgvMascotas.CurrentRow == null)
            {
                MessageBox.Show(
                    "Primero seleccione una mascota de la lista.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            Mascota mascota =
                (Mascota)dgvMascotas.CurrentRow.DataBoundItem;

            DialogResult respuesta = MessageBox.Show(
               "¿Desea eliminar esta mascota?\n\n" +
                mascota.ObtenerResumen(),
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                gestor.Eliminar(mascota.Id);
                RefrescarTabla();
                ActualizarTotal();

                MostrarMensaje("Mascota eliminada.", Color.Green);

                }
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }


        // Limpia la lista de mascotas.
        private void limpiarListaToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            try
            {
                DialogResult respuesta = MessageBox.Show(
                "¿Desea limpiar la lista de mascotas?",
                "Limpiar lista",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                gestor.Limpiar();

                RefrescarTabla();
                ActualizarTotal();

                MostrarMensaje("Lista de mascotas limpiada.", Color.Green);
            }
        }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        // Eventos auxiliares.
        private void label7_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void lblEtapa_Click(object sender, EventArgs e) { }
        private void lstServicios_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmsLista_Opening(object sender,
            System.ComponentModel.CancelEventArgs e)
        { }
        private void label5_Click(object sender, EventArgs e) { }
        private void lblTotal_Click(object sender, EventArgs e) { }
        private void lblMeses_Click(object sender, EventArgs e) { }

        // Valida que la edad contenga solamente números.
        private void txtEdad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void lblMensaje_Click(object sender, EventArgs e)
        {

        }

        private void dgvMascotas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Mascota mascota = gestor.ObtenerTodas()[e.RowIndex];

            FrmFicha ficha = new FrmFicha(mascota);
            ficha.ShowDialog();
        }
        // Carga los datos de la mascota seleccionada en los campos.
        private void dgvMascotas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Mascota mascota = (Mascota)dgvMascotas.Rows[e.RowIndex].DataBoundItem;

            txtNombre.Text = mascota.Nombre;
            cboEspecie.Text = mascota.Especie;
            txtEdad.Text = mascota.Edad.ToString();
            txtPeso.Text = mascota.Peso.ToString();
            txtSexo.Text = mascota.Sexo.ToString();

            int indiceServicio = lstServicios.FindStringExact(mascota.Servicio);

            if (indiceServicio >= 0)
                lstServicios.SelectedIndex = indiceServicio;
        }

        private void lblResumen_Click(object sender, EventArgs e)
        {

        }

        private void lblFecha_Click(object sender, EventArgs e)
        {

        }

        private void btnFicha_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvMascotas.CurrentRow == null)
                {
               
                    MessageBox.Show(
                    "Primero seleccione una mascota de la lista.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
        }

            Mascota mascota =
      (Mascota)dgvMascotas.CurrentRow.DataBoundItem;

            FrmFicha ficha = new FrmFicha(mascota);

            DialogResult respuesta = ficha.ShowDialog();

            if (respuesta == DialogResult.Yes)
            {
                gestor.Eliminar(mascota.Id);

                RefrescarTabla();
                ActualizarTotal();

                MostrarMensaje(
                    "Se dio de alta a " + mascota.Nombre,
                    Color.Green);
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void pnlDatos_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblResumenPerros_Click(object sender, EventArgs e)
        {

        }

        private void dgvMascotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
        }

        private void cboEspecie_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                List<Mascota> resultados = gestor.Buscar(txtBuscar.Text);
                MostrarLista(resultados);
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void btnMostrarTodas_Click(object sender, EventArgs e)
        {
            try
            {
                txtBuscar.Clear();
                RefrescarTabla();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMascotas.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione una mascota para modificar.");
                    return;
                }

                if (!ValidarCampos())
                    return;

                Mascota mascotaOriginal =
                    (Mascota)dgvMascotas.CurrentRow.DataBoundItem;

                string nombre = txtNombre.Text.Trim();
                string especie = cboEspecie.Text.Trim();
                int edad = int.Parse(txtEdad.Text);
                double peso = double.Parse(txtPeso.Text);
                char sexo = char.ToUpper(txtSexo.Text.Trim()[0]);
                string servicio = lstServicios.Text;

                Mascota mascota;

                if (especie == "Perro")
                    mascota = new Perro(nombre, edad, peso, sexo, servicio);
                else if (especie == "Gato")
                    mascota = new Gato(nombre, edad, peso, sexo, servicio);
                else
                    mascota = new Mascota(nombre, especie, edad, peso, sexo, servicio);

                mascota.Id = mascotaOriginal.Id;

                if (!gestor.Modificar(mascota))
                {
                    MessageBox.Show("Ya existe otra mascota con ese nombre.");
                    return;
                }

                RefrescarTabla();
                ActualizarTotal();
                LimpiarCampos();
                lstServicios.ClearSelected();

                MostrarMensaje("Se actualizó a " + nombre, Color.Green);
                dgvMascotas.ClearSelection();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }
    }
}



