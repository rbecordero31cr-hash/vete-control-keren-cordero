using System;
using System.Collections.Generic;
using VetControl.Datos;

namespace VetControl.Logica
{
    // Administra la lista de mascotas.
    public class GestorMascotas
    {
        private MascotaDatos datos = new MascotaDatos();

        // Agrega una mascota si no existe otra con el mismo nombre.
        public bool Agregar(Mascota m)
        {
            if (datos.ExisteNombre(m.Nombre, 0))
                return false;

            datos.Insertar(m);
            return true;
        }
        // Modifica una mascota existente.
        public bool Modificar(Mascota m)
        {
            if (datos.ExisteNombre(m.Nombre, m.Id))
                return false;

            return datos.Modificar(m);
        }

        // Elimina una mascota mediante su identificador.
        public void Eliminar(int id)
        {
            datos.Eliminar(id);
        }

        // Elimina todas las mascotas de la base de datos.
        public void Limpiar()
        {
            datos.EliminarTodas();
        }

        // Devuelve todas las mascotas registradas en MySQL.
        public List<Mascota> ObtenerTodas()
        {
            return datos.Listar();
        }

        // Busca mascotas por una parte de su nombre.
        public List<Mascota> Buscar(string texto)
        {
            return datos.Buscar(texto.Trim());
        }

        // Obtiene las especies disponibles en la base de datos.
        public List<string> ObtenerEspecies()
        {
            return datos.ListarEspecies();
        }
        // Devuelve la cantidad de mascotas registradas.
        public int CantidadMascotas()
        {
            return ObtenerTodas().Count;
        }

        // Calcula los ingresos totales.
        public decimal CalcularIngresos()
        {
            decimal total = 0;

            foreach (Mascota mascota in ObtenerTodas())
                total += mascota.Total;

            return total;
        }

        // Cuenta las mascotas según su etapa.
        public int ContarPorEtapa(string etapa)
        {
            int cantidad = 0;

            foreach (Mascota mascota in ObtenerTodas())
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

            foreach (Mascota mascota in ObtenerTodas())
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