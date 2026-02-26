
using System;
using System.Data;
using System.Data.SqlClient;
using static Capa_Datos.MateriaDAL;

namespace CapaDatos
{
    public class CD_EstudianteMateria
    {
        public DataTable Listar()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_EstudianteMateria_Listar", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }

        public void GuardarActualizar(int id, int idEstudiante, int idMateria)
        {
            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_EstudianteMateria_GuardarActualizar", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@IdEstudiante", idEstudiante);
                cmd.Parameters.AddWithValue("@IdMateria", idMateria);

                cmd.ExecuteNonQuery();
            }
        }


        public void Eliminar(int id)
        {
            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_EstudianteMateria_Eliminar", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("IdEstudianteMateria", id);

                cmd.ExecuteNonQuery();
            }
        }


        public DataTable ListarEstudiantes()
        {
            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id_Estudiante, Nombre FROM Estudiante", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable ListarMaterias()
        {
            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id_Materia, Nombre_Materia FROM Materia", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
