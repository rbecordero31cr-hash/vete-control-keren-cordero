using System;
using System.Collections.Generic;

namespace VetControl.Logica
{
    // Administra la lista de mascotas.
    public class GestorMascotas
    {
        private List<Mascota> mascotas = new List<Mascota>();

        // Agrega una mascota si no existe otra con el mismo nombre.
        public bool Agregar(Mascota m)
        {
            foreach (Mascota mascota in mascotas)
            {
                if (mascota.Nombre.Equals(
                    m.Nombre, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            mascotas.Add(m);
            return true;
        }

        // Elimina una mascota por su posición.
        public void Eliminar(int indice)
        {
            if (indice >= 0 && indice < mascotas.Count)
                mascotas.RemoveAt(indice);
        }

        // Limpia la lista de mascotas.
        public void Limpiar()
        {
            mascotas.Clear();
        }

        // Devuelve una copia de la lista.
        public List<Mascota> ObtenerTodas()
        {
            return new List<Mascota>(mascotas);
        }

        // Devuelve la cantidad de mascotas.
        public int CantidadMascotas()
        {
            return mascotas.Count;
        }

        // Calcula los ingresos totales.
        public decimal CalcularIngresos()
        {
            decimal total = 0;

            foreach (Mascota mascota in mascotas)
                total += mascota.Total;

            return total;
        }

        // Cuenta las mascotas según su etapa.
        public int ContarPorEtapa(string etapa)
        {
            int cantidad = 0;

            foreach (Mascota mascota in mascotas)
            {
                if (mascota.Etapa == etapa)
                    cantidad++;
            }

            return cantidad;
        }
        // Cuenta las mascotas según su especie.
        public int ContarPorEspecie(string especie)
        {
            int cantidad = 0;

            foreach (Mascota mascota in mascotas)
            {
                if (mascota.Especie.Equals(
                    especie, StringComparison.OrdinalIgnoreCase))
                {
                    cantidad++;
                }
            }

            return cantidad;
        }
    }
}