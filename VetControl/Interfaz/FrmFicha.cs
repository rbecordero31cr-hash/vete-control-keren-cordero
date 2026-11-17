
using System;
using System.Windows.Forms;
using VetControl.Logica;

namespace VetControl.Interfaz
{
    public partial class FrmFicha : Form
    {
        public FrmFicha()
        {
            InitializeComponent();
        }

        public FrmFicha(Mascota mascota)
        {

            InitializeComponent();
            this.KeyPreview = true;
            this.CancelButton = btnCerrar;
            MostrarMascota(mascota);

        }

        public void MostrarMascota(Mascota m)
        {
            lblFicha.Text =
                "DATOS GENERALES\n" +
                "Nombre: " + m.Nombre + "\n" +
                "Especie: " + m.Especie + "\n" +
                "Sexo: " + m.ObtenerSexoCompleto() + "\n" +
                "Edad: " + m.Edad + " años (" + m.EdadEnMeses + " meses)\n" +
                "Peso: " + m.Peso + " kg\n" +
                "Etapa: " + m.Etapa + "\n" +
                "Servicio: " + m.Servicio + "\n\n" +

                "DETALLE DEL COSTO\n" +
                "Costo base: ₡" + m.ObtenerCostoBase().ToString("N2") + "\n" +
                "Descuento: ₡" + m.CalcularDescuento().ToString("N2") + "\n" +
                "Impuesto: ₡" + m.CalcularImpuesto().ToString("N2") + "\n" +
                "Total: ₡" + m.Total.ToString("N2") + "\n\n" +

                "FECHAS\n" +
                "Registro: " + m.FechaRegistro.ToString("dd/MM/yyyy HH:mm") + "\n" +
                "Próximo control: " + m.ProximoControl.ToString("dd/MM/yyyy");
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void lblFicha_Click(object sender, EventArgs e)
        {

        }
    }
}
