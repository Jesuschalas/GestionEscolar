using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Capa_Datos.MateriaDAL;

namespace CapaDatos
{
    public class ReporteDAL
    {

        public DataTable ReporteEstudiante(int idEstudiante, int idArea)
        {
            using (SqlConnection con = new SqlConnection(Conexion.cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_ReporteEstudiante", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdEstudiante", idEstudiante);
                cmd.Parameters.AddWithValue("@IdAreaTecnica", idArea);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }


    }
}
