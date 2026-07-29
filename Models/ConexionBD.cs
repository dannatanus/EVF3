using MySql.Data.MySqlClient;

namespace ComercializadoraAricaApp.Models
{
    public class ConexionBD
    {
        private readonly string _cadenaConexion;

        public ConexionBD(IConfiguration configuration)
        {
            // Lee la cadena de conexión definida en appsettings.json
            _cadenaConexion = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión.");
        }

        // Método que devuelve una conexión abierta a MySQL
        public MySqlConnection ObtenerConexion()
        {
            var conexion = new MySqlConnection(_cadenaConexion);
            conexion.Open();
            return conexion;
        }
    }
}