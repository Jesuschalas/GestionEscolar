using System.Data;
using System.Data.SqlClient;
using static Capa_Datos.MateriaDAL;

namespace CapaDatos
{
    public class EstudianteDAL
    {
        public DataTable Listar()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_Estudiante_Listarr", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(dt);
            }

            return dt;
        }
    }
}
