using System;
using System.Data;
using System.Data.SqlClient;

namespace Capa_Datos
    {
        public class MateriaDAL
        {

        public class Conexion
        {
            public static string cadenaConexion =
                "Server=.;Database=GestionEscolar;Integrated Security=true;";
        }

        public static DataTable ListarMateriasProfesorPorArea(int idArea)
            {
                DataTable dt = new DataTable();

                using (SqlConnection cn = new SqlConnection(Conexion.cadenaConexion))
                {
                    SqlCommand cmd = new SqlCommand("sp_MateriasProfesorPorArea", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idAreaTecnica", idArea);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }

                return dt;
            }
    
        public static DataTable ListarAreas()
            {
                DataTable dt = new DataTable();

                using (SqlConnection cn = new SqlConnection(Conexion.cadenaConexion))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT id_Area_Tecnica, Nombre_Area_Tecnica FROM Area_Tecnica", cn);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }

                return dt;
            }
        }
    }



