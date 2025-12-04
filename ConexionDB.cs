// Usar el paquete moderno de Microsoft para SQL Client
// Asegúrate de instalar este paquete NuGet
//using System.Data.SqlClient;
using System.Windows.Forms; // Necesario para MessageBox.Show
using Microsoft.Data.SqlClient;

// 1. Asegúrate de que este sea el namespace correcto de tu proyecto
namespace TPFinal_PVA_Consudec
{
    public class ConexionDB
    {
        // Cadena de conexión usando tu servidor ROLANDO\SQLEXPRESS
        // Si usas Autenticación de Windows, esta es la cadena correcta:
        private static string cadenaConexion =
            "Data Source=ROLANDO\\SQLEXPRESS;Initial Catalog=InscripcionEstudiantesDB;Integrated Security=True;TrustServerCertificate=True;";

        // Puedes cambiar la Cadena de Conexión a un archivo de configuración 
        // (como App.config o settings) en un proyecto más avanzado.

        // Método para obtener una nueva conexión abierta
        public static SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            try
            {
                conexion.Open();
                return conexion;
            }
            catch (SqlException ex)
            {
                // Muestra el error de conexión si falla
                MessageBox.Show("Error al conectar a la Base de Datos: " + ex.Message +
                                 "\nVerifique: 1. El servicio SQL Server. 2. El nombre del servidor ('ROLANDO\\SQLEXPRESS'). 3. El firewall.", "Error Crítico de Conexión");
                return null;
            }
        }
    }
}
