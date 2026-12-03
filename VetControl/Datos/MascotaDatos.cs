
using MySqlConnector;
using System;
using System.Collections.Generic;
using VetControl.Logica;

namespace VetControl.Datos
{
    /// <summary>
    /// Administra las operaciones de mascotas en MySQL.
    /// </summary>
    public class MascotaDatos
    {
        /// <summary>
        /// Registra una mascota nueva en la base de datos.
        /// </summary>
        public void Insertar(Mascota m)
        {
            using (var conexion = Conexion.Obtener())
            {
                conexion.Open();

                string sql = @"
                    INSERT INTO mascota
                    (nombre, id_especie, edad, peso, sexo, id_servicio, fecha_registro)
                    VALUES
                    (@nombre,
                     (SELECT id_especie FROM especie WHERE nombre = @especie),
                     @edad, @peso, @sexo,
                     (SELECT id_servicio FROM servicio WHERE nombre = @servicio),
                     @fecha)";

                using (var comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", m.Nombre);
                    comando.Parameters.AddWithValue("@especie", m.Especie);
                    comando.Parameters.AddWithValue("@edad", m.Edad);
                    comando.Parameters.AddWithValue("@peso", m.Peso);
                    comando.Parameters.AddWithValue("@sexo", m.Sexo.ToString());
                    comando.Parameters.AddWithValue("@servicio", m.Servicio);
                    comando.Parameters.AddWithValue("@fecha", m.FechaRegistro);

                    comando.ExecuteNonQuery();

                }

            }
        }



        /// <summary>
        /// Recupera todas las mascotas registradas en MySQL.
        /// </summary>
        public List<Mascota> Listar()
        {
            List<Mascota> lista = new List<Mascota>();

            using (var conexion = Conexion.Obtener())
            {
                conexion.Open();

                string sql = @"
                    SELECT m.id_mascota, m.nombre, e.nombre AS especie,
                           m.edad, m.peso, m.sexo, s.nombre AS servicio,
                           m.fecha_registro
                    FROM mascota m
                    INNER JOIN especie e ON m.id_especie = e.id_especie
                    INNER JOIN servicio s ON m.id_servicio = s.id_servicio
                    ORDER BY m.nombre";

                using (var comando = new MySqlCommand(sql, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        int id = Convert.ToInt32(lector["id_mascota"]);
                        string nombre = lector["nombre"].ToString()!;
                        string especie = lector["especie"].ToString()!;
                        int edad = Convert.ToInt32(lector["edad"]);
                        double peso = Convert.ToDouble(lector["peso"]);
                        char sexo = Convert.ToChar(lector["sexo"].ToString()![0]);
                        string servicio = lector["servicio"].ToString()!;
                        DateTime fecha = Convert.ToDateTime(lector["fecha_registro"]);

                        Mascota mascota;

                        if (especie == "Perro")
                        {
                            mascota = new Perro(id, nombre, edad, peso, sexo, servicio, fecha);
                        }
                        else if (especie == "Gato")
                        {
                            mascota = new Gato(id, nombre, edad, peso, sexo, servicio, fecha);
                        }
                        else
                        {
                            mascota = new Mascota(id, nombre, especie, edad, peso, sexo, servicio, fecha);
                        }

                        lista.Add(mascota);
                    }
                }
            }

            return lista;
        }

/// <summary>
/// Busca mascotas por una parte de su nombre.
/// </summary>
public List<Mascota> Buscar(string texto)
        {
            List<Mascota> lista = new List<Mascota>();

            using (var conexion = Conexion.Obtener())
            {
                conexion.Open();

                string sql = @"
                    SELECT m.id_mascota, m.nombre, e.nombre AS especie,
                           m.edad, m.peso, m.sexo, s.nombre AS servicio,
                           m.fecha_registro
                    FROM mascota m
                    INNER JOIN especie e ON m.id_especie = e.id_especie
                    INNER JOIN servicio s ON m.id_servicio = s.id_servicio
                    WHERE m.nombre LIKE @texto
                    ORDER BY m.nombre";

                using (var comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@texto", "%" + texto + "%");

                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            int id = Convert.ToInt32(lector["id_mascota"]);
                            string nombre = lector["nombre"].ToString()!;
                            string especie = lector["especie"].ToString()!;
                            int edad = Convert.ToInt32(lector["edad"]);
                            double peso = Convert.ToDouble(lector["peso"]);
                            char sexo = Convert.ToChar(lector["sexo"].ToString()![0]);
                            string servicio = lector["servicio"].ToString()!;
                            DateTime fecha = Convert.ToDateTime(lector["fecha_registro"]);

                            Mascota mascota;

                            if (especie == "Perro")
                                mascota = new Perro(id, nombre, edad, peso, sexo, servicio, fecha);
                            else if (especie == "Gato")
                                mascota = new Gato(id, nombre, edad, peso, sexo, servicio, fecha);
                            else
                                mascota = new Mascota(id, nombre, especie, edad, peso, sexo, servicio, fecha);

                            lista.Add(mascota);
                        }
                    }
                }
            }

            return lista;
        }

        /// <summary>
        /// Comprueba si otra mascota tiene el mismo nombre.
        /// </summary>
        public bool ExisteNombre(string nombre, int idExcluir)
        {
            using (var conexion = Conexion.Obtener())
            {
                conexion.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM mascota
                    WHERE LOWER(nombre) = LOWER(@nombre)
                    AND id_mascota <> @idExcluir";

                using (var comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", nombre);
                    comando.Parameters.AddWithValue("@idExcluir", idExcluir);

                    int cantidad = Convert.ToInt32(comando.ExecuteScalar());

                    return cantidad > 0;
                }
            }
        }
    
        /// <summary>
        /// Actualiza los datos de una mascota existente.
        /// </summary>
        public bool Modificar(Mascota m)
        {
            using (var conexion = Conexion.Obtener())
            {
                conexion.Open();

                string sql = @"
                    UPDATE mascota
                    SET nombre = @nombre,
                        id_especie = (SELECT id_especie FROM especie WHERE nombre = @especie),
                        edad = @edad,
                        peso = @peso,
                        sexo = @sexo,
                        id_servicio = (SELECT id_servicio FROM servicio WHERE nombre = @servicio)
                    WHERE id_mascota = @id";

                using (var comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", m.Nombre);
                    comando.Parameters.AddWithValue("@especie", m.Especie);
                    comando.Parameters.AddWithValue("@edad", m.Edad);
                    comando.Parameters.AddWithValue("@peso", m.Peso);
                    comando.Parameters.AddWithValue("@sexo", m.Sexo.ToString());
                    comando.Parameters.AddWithValue("@servicio", m.Servicio);
                    comando.Parameters.AddWithValue("@id", m.Id);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
        /// <summary>
        /// Elimina una mascota de la base de datos mediante su identificador.
        /// </summary>
        public bool Eliminar(int id)
        {
            using (var conexion = Conexion.Obtener())
            {
                conexion.Open();

                string sql = "DELETE FROM mascota WHERE id_mascota = @id";

                using (var comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
        /// <summary>
        /// Elimina todas las mascotas registradas en la base de datos.
        /// </summary>
        public void EliminarTodas()
        {
            using (var conexion = Conexion.Obtener())
            {
                conexion.Open();

                string sql = "DELETE FROM mascota";

                using (var comando = new MySqlCommand(sql, conexion))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }
        /// <summary>
        /// Recupera los nombres de las especies disponibles.
        /// </summary>
        public List<string> ListarEspecies()
        {
            List<string> especies = new List<string>();

            using (var conexion = Conexion.Obtener())
            {
                conexion.Open();

                string sql = "SELECT nombre FROM especie ORDER BY nombre";

                using (var comando = new MySqlCommand(sql, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        especies.Add(lector["nombre"].ToString()!);
                    }
                }
            }

            return especies;
        }

    }

}












