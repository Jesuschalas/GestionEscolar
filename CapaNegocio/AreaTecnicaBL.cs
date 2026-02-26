using CapaDatos;
using System.Collections.Generic;
using System.Linq;

namespace CapaNegocio
{
    public class AreaTecnicaBL
    {
        public static List<Area_Tecnica> Listar()
        {
            using (var context = new GestionEscolarEntities())
            {
                return context.Area_Tecnica
                    .Where(a => a.Estado == true)
                    .ToList();
            }
        }
    }
}

