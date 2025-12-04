using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TPFinal_PVA_Consudec
{
    public class MateriaDB
    {
        // =======================================================
        // OBTENER TODAS LAS MATERIAS
        // =======================================================
        public static List<Materia> ObtenerTodasMaterias()
        {
            List<Materia> lista = new List<Materia>();

            string query = "SELECT ID_Materia, Nombre_Materia, Descripcion, Horario, Requisitos_Previos " +
                          "FROM Materias ORDER BY Nombre_Materia";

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
                                lista.Add(new Materia
                                {
                                    IdMateria = reader.GetInt32(0),
                                    NombreMateria = reader.GetString(1),
                                    Descripcion = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                                    Horario = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                                    RequisitosPrevios = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al cargar la lista de materias: " + ex.Message,
                            "Error de Base de Datos");
                    }
                }
            }
            return lista;
        }

        // =======================================================
        // OBTENER MATERIA POR ID
        // =======================================================
        public static Materia? ObtenerMateriaPorId(int idMateria)
        {
            Materia? materia = null;

            string query = "SELECT ID_Materia, Nombre_Materia, Descripcion, Horario, Requisitos_Previos " +
                          "FROM Materias WHERE ID_Materia = @idMateria";

            using (SqlConnection? conexion = ConexionDB.ObtenerConexion())
            {
                if (conexion == null) return null;

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@idMateria", idMateria);

                    try
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                materia = new Materia
                                {
                                    IdMateria = reader.GetInt32(0),
                                    NombreMateria = reader.GetString(1),
                                    Descripcion = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                                    Horario = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                                    RequisitosPrevios = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                                };
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al consultar materia: " + ex.Message,
                            "Error de Base de Datos");
                    }
                }
            }
            return materia;
        }
    }
}
