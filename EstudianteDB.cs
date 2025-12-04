using Microsoft.Data.SqlClient; // Para la conexión a SQL Server
using System.Collections.Generic; // Para usar List<T>
using System.Windows.Forms;    // Para usar MessageBox.Show
using System.Security.Cryptography.X509Certificates;

// ¡IMPORTANTE! Este namespace debe coincidir con el de tu proyecto
namespace TPFinal_PVA_Consudec
{
    public class EstudianteDB
    {
        // =======================================================
        // 1. OBTENER TODOS LOS ESTUDIANTES (Para DataGridView)
        // =======================================================
        public static List<Estudiante> ObtenerTodosEstudiantes()
        {
            List<Estudiante> lista = new List<Estudiante>();

            // Consulta SQL que obtiene todos los campos relevantes
            string query = "SELECT ID_Estudiante, Nombre, Apellido, Numero_Identificacion, Legajo FROM Estudiantes ORDER BY Apellido, Nombre";

            using (SqlConnection? conexion = ConexionDB.ObtenerConexion())
            {
                if (conexion == null) return lista;

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    try
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Estudiante
                                {
                                    // Asegúrate de que los índices coincidan con la SELECT
                                    IdEstudiante = reader.GetInt32(0),
                                    Nombre = reader.GetString(1),
                                    Apellido = reader.GetString(2),
                                    DNI = reader.GetString(3),
                                    Legajo = reader.GetString(4)
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al cargar la lista de estudiantes: " + ex.Message, "Error de Base de Datos");
                    }
                }
            }
            return lista;
        }

        // =======================================================
        // 2. INGRESAR (Botón Ingresar)
        // =======================================================
        public static bool InsertarEstudiante(Estudiante nuevoEstudiante)
        {
            // Consulta SQL para insertar. 
            string query = "INSERT INTO Estudiantes (Nombre, Apellido, Numero_Identificacion, Legajo) " +
                           "VALUES (@nombre, @apellido, @dni, @legajo)";

            using (SqlConnection? conexion = ConexionDB.ObtenerConexion())
            {
                if (conexion == null) return false;

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", nuevoEstudiante.Nombre);
                    comando.Parameters.AddWithValue("@apellido", nuevoEstudiante.Apellido);
                    comando.Parameters.AddWithValue("@dni", nuevoEstudiante.DNI);
                    comando.Parameters.AddWithValue("@legajo", nuevoEstudiante.Legajo);

                    try
                    {
                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                    catch (SqlException ex)
                    {
                        // Mensaje útil en caso de duplicidad de DNI o Legajo (si son únicos)
                        MessageBox.Show("Error al insertar estudiante: " + ex.Message +
                                       "\nVerifique que DNI o Legajo no estén duplicados.", "Error de Base de Datos");
                        return false;
                    }
                }
            }
        }

        // =======================================================
        // 3. CONSULTAR (Botón Consultar: Búsqueda por DNI O Legajo)
        // =======================================================
        public static Estudiante? ObtenerEstudiantePorDNIoLegajo(string identificador)
        {
            Estudiante? estudiante = null;

            // Consulta SQL: Busca si el valor coincide con Numero_Identificacion O Legajo
            string query = "SELECT ID_Estudiante, Nombre, Apellido, Numero_Identificacion, Legajo FROM Estudiantes " +
                           "WHERE Numero_Identificacion = @identificador OR Legajo = @identificador";

            using (SqlConnection? conexion = ConexionDB.ObtenerConexion())
            {
                if (conexion == null) return null;

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@identificador", identificador);

                    try
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Si se encuentra un registro, llenamos el objeto Estudiante
                                estudiante = new Estudiante
                                {
                                    IdEstudiante = reader.GetInt32(0),
                                    Nombre = reader.GetString(1),
                                    Apellido = reader.GetString(2),
                                    DNI = reader.GetString(3),
                                    Legajo = reader.GetString(4)
                                };
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al consultar estudiante: " + ex.Message, "Error de Base de Datos");
                    }
                }
            }
            return estudiante;
        }

        // =======================================================
        // 4. MODIFICAR (Botón Modificar)
        // =======================================================
        public static bool ActualizarEstudiante(Estudiante estudianteAEditar)
        {
            // Consulta SQL para actualizar. Usamos el ID_Estudiante en el WHERE.
            string query = "UPDATE Estudiantes SET Nombre = @nombre, Apellido = @apellido, Legajo = @legajo " +
                           "WHERE ID_Estudiante = @idEstudiante";

            using (SqlConnection? conexion = ConexionDB.ObtenerConexion())
            {
                if (conexion == null) return false;

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", estudianteAEditar.Nombre);
                    comando.Parameters.AddWithValue("@apellido", estudianteAEditar.Apellido);
                    comando.Parameters.AddWithValue("@legajo", estudianteAEditar.Legajo);
                    comando.Parameters.AddWithValue("@idEstudiante", estudianteAEditar.IdEstudiante); // Clave para el WHERE

                    try
                    {
                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al modificar estudiante: " + ex.Message, "Error de Base de Datos");
                        return false;
                    }
                }
            }
        }
    }
}