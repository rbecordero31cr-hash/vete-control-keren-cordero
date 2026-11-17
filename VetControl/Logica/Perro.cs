using System;
using System.Collections.Generic;
using System.Text;

namespace VetControl.Logica
{
    // Clase Perro que hereda de Mascota.
    public class Perro : Mascota
    {
        public Perro(string nombre, int edad, double peso,
            char sexo, string servicio)
            : base(nombre, "Perro", edad, peso, sexo, servicio)
        {
        }

        // Aplica un costo especial a perros de más de 20 kg.
        public override decimal ObtenerCostoBase()
        {
            if (Servicio == "Desparasitación" && Peso > 20)
                return 14000m;

            return base.ObtenerCostoBase();
        }
    }
}