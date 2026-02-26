using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;

namespace CapaNegocio
{
    public class ReporteBL
    {
        ReporteDAL objDatos = new ReporteDAL();

        public DataTable ReporteEstudiante(int idEstudiante, int idArea)
        {
            return objDatos.ReporteEstudiante(idEstudiante, idArea);
        }

    }
}
