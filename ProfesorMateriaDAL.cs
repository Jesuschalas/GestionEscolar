using System.Data;
using System.Data.SqlClient;
using static Capa_Datos.MateriaDAL;

namespace CapaDatos
{
    public class ProfesorMateriaDAL
    {
        // GUARDAR / ACTUALIZAR
        public void GuardarActualizar(int idProfesorMateria, int idProfesor, int idMateria)
        {
            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "sp_ProfesorMateria_GuardarActualizar", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdProfesorMateria", idProfesorMateria);
                cmd.Parameters.AddWithValue("@Id_Profesor", idProfesor);
                cmd.Parameters.AddWithValue("@Id_Materia", idMateria);

                cmd.ExecuteNonQuery();
            }
        }

        // ELIMINACIÓN LÓGICA
        public void Eliminar(int idProfesorMateria)
        {
            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "sp_ProfesorMateria_Eliminar", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProfesorMateria", idProfesorMateria);

                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Listar()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "sp_ProfesorMateria_Listar", con);

                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.Fill(dt);
            }

            return dt;
        }

        // LISTAR PROFESORES ACTIVOS
        public DataTable ListarProfesores()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Id_Profesor, Nombre_Profesor FROM Profesor WHERE Estado = 1",
                    con);

                da.Fill(dt);
            }

            return dt;
        }
        public DataTable Buscar(string texto)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_ProfesorMateria_Buscar", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Texto", texto);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }


        // LISTAR MATERIAS ACTIVAS
        public DataTable ListarMaterias()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Id_Materia, Nombre_Materia FROM Materia WHERE Estado = 1", con);

                da.Fill(dt);
            }

            return dt;
        }

    }
}
