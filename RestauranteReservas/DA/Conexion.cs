using System.Data.SqlClient;

namespace DA
{
    public static class Conexion
    {
        // Cambia el connection string según tu entorno
        private static readonly string _connectionString =
     "Server=(localdb)\\MSSQLLocalDB;Database=ExamenRestaurante;Trusted_Connection=True;";
        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
