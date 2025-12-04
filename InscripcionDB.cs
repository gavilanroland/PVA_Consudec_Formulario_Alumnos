using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TPFinal_PVA_Consudec
{
    public class InscripcionDB
    {
        // =======================================================
        // INSCRIBIR ESTUDIANTE A MATERIA
        // =======================================================
        public static bool InscribirEstudiante(int idEstudiante, int idMateria)
        {
            string query = "INSERT INTO Inscripciones (ID_Estudiante, ID_Materia, Fecha_Inscripcion) " +
                          "VALUES (@idEstudiante, @idMateria, GETDATE())";

            using (SqlConnection? conexion = ConexionDB.ObtenerConexion())
            {
                if (conexion == null) return false;

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@idEstudiante", idEstudiante);
                    comando.Parameters.AddWithValue("@idMateria", idMateria);

                    try
                    {
                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627 || ex.Number == 2601) // Error de duplicidad
                        {
                            MessageBox.Show("El estudiante ya está inscrito en esta materia.",
                                "Inscripción Duplicada",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show("Error al inscribir estudiante: " + ex.Message,
                                "Error de Base de Datos");
                        }
                        return false;
                    }
                }
            }
        }

        // =======================================================
        // OBTENER INSCRIPCIONES DE UN ESTUDIANTE
        // =======================================================
        public static List<Inscripcion> ObtenerInscripcionesPorEstudiante(int idEstudiante)
        {
            List<Inscripcion> lista = new List<Inscripcion>();

            string query = @"SELECT i.ID_Inscripcion, i.ID_Estudiante, i.ID_Materia, i.Fecha_Inscripcion,
                                    e.Nombre, e.Apellido, e.Legajo, m.Nombre_Materia
                             FROM Inscripciones i
                             INNER JOIN Estudiantes e ON i.ID_Estudiante = e.ID_Estudiante
                             INNER JOIN Materias m ON i.ID_Materia = m.ID_Materia
                             WHERE i.ID_Estudiante = @idEstudiante
                             ORDER BY i.Fecha_Inscripcion DESC";

            using (SqlConnection? conexion = ConexionDB.ObtenerConexion())
            {
                if (conexion == null) return lista;

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@idEstudiante", idEstudiante);

                    try
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Inscripcion
                                {
                                    IdInscripcion = reader.GetInt32(0),
                                    IdEstudiante = reader.GetInt32(1),
                                    IdMateria = reader.GetInt32(2),
                                    FechaInscripcion = reader.GetDateTime(3),
                                    NombreEstudiante = reader.GetString(4),
                                    ApellidoEstudiante = reader.GetString(5),
                                    Legajo = reader.GetString(6),
                                    NombreMateria = reader.GetString(7)
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al cargar inscripciones: " + ex.Message,
                            "Error de Base de Datos");
                    }
                }
            }
            return lista;
        }

        // =======================================================
        // OBTENER TODAS LAS INSCRIPCIONES
        // =======================================================
        public static List<Inscripcion> ObtenerTodasInscripciones()
        {
            List<Inscripcion> lista = new List<Inscripcion>();

            string query = @"SELECT i.ID_Inscripcion, i.ID_Estudiante, i.ID_Materia, i.Fecha_Inscripcion,
                                    e.Nombre, e.Apellido, e.Legajo, m.Nombre_Materia
                             FROM Inscripciones i
                             INNER JOIN Estudiantes e ON i.ID_Estudiante = e.ID_Estudiante
                             INNER JOIN Materias m ON i.ID_Materia = m.ID_Materia
                             ORDER BY i.Fecha_Inscripcion DESC";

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
                                lista.Add(new Inscripcion
                                {
                                    IdInscripcion = reader.GetInt32(0),
                                    IdEstudiante = reader.GetInt32(1),
                                    IdMateria = reader.GetInt32(2),
                                    FechaInscripcion = reader.GetDateTime(3),
                                    NombreEstudiante = reader.GetString(4),
                                    ApellidoEstudiante = reader.GetString(5),
                                    Legajo = reader.GetString(6),
                                    NombreMateria = reader.GetString(7)
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al cargar inscripciones: " + ex.Message,
                            "Error de Base de Datos");
                    }
                }
            }
            return lista;
        }

        // =======================================================
        // ELIMINAR INSCRIPCIÓN
        // =======================================================
        public static bool EliminarInscripcion(int idInscripcion)
        {
            string query = "DELETE FROM Inscripciones WHERE ID_Inscripcion = @idInscripcion";

            using (SqlConnection? conexion = ConexionDB.ObtenerConexion())
            {
                if (conexion == null) return false;

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@idInscripcion", idInscripcion);

                    try
                    {
                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al eliminar inscripción: " + ex.Message,
                            "Error de Base de Datos");
                        return false;
                    }
                }
            }
        }

        // =======================================================
        // VERIFICAR SI ESTUDIANTE YA ESTÁ INSCRITO EN MATERIA
        // =======================================================
        public static bool EstudianteYaInscrito(int idEstudiante, int idMateria)
        {
            string query = "SELECT COUNT(*) FROM Inscripciones " +
                          "WHERE ID_Estudiante = @idEstudiante AND ID_Materia = @idMateria";

            using (SqlConnection? conexion = ConexionDB.ObtenerConexion())
            {
                if (conexion == null) return false;

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@idEstudiante", idEstudiante);
                    comando.Parameters.AddWithValue("@idMateria", idMateria);

                    try
                    {
                        int count = (int)comando.ExecuteScalar();
                        return count > 0;
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al verificar inscripción: " + ex.Message,
                            "Error de Base de Datos");
                        return false;
                    }
                }
            }
        }
    }
}
