
using MySqlConnector;

namespace VetControl.Datos
{
    /// <summary>
    /// Administra la conexión con la base de datos VetControl.
    /// </summary>
    public static class Conexion
    {
        private const string cadenaConexion =
            "Server=localhost;Port=3306;Database=vetcontrol;User ID=root;Password=root;";

        /// <summary>
        /// Crea y devuelve una nueva conexión a MySQL.
        /// </summary>
        public static MySqlConnection Obtener()
        {
            return new MySqlConnection(cadenaConexion);
        }
    }
}
