using System;
using System.Collections.Generic;
using System.Text;


namespace VetControl.Logica
{
    // Clase Gato que hereda de Mascota.
    public class Gato : Mascota
    {
        public Gato(string nombre, int edad, double peso,
            char sexo, string servicio)
            : base(nombre, "Gato", edad, peso, sexo, servicio)
        {
        }


        // Constructor para recuperar un gato desde la base de datos.
        public Gato(int id, string nombre, int edad, double peso,
            char sexo, string servicio, DateTime fechaRegistro)
            : base(id, nombre, "Gato", edad, peso, sexo, servicio, fechaRegistro)
        {
        }


        // Aplica un costo especial al baño de gatos.
        public override decimal ObtenerCostoBase()
        {
            if (Servicio == "Baño")
                return 18000m;

            return base.ObtenerCostoBase();
        }
    }
}

