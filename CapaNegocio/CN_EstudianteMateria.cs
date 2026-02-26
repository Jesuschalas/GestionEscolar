using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class CN_EstudianteMateria
    {
        CD_EstudianteMateria cd = new CD_EstudianteMateria();

        public DataTable Listar()
        {
            return cd.Listar();
        }

        public void GuardarActualizar(int id, int idEstudiante, int idMateria)
        {
            cd.GuardarActualizar(id, idEstudiante, idMateria);
        }

        public void Eliminar(int id)
        {
            cd.Eliminar(id);
        }

        public DataTable ListarEstudiantes()
        {
            return cd.ListarEstudiantes();
        }

        public DataTable ListarMaterias()
        {
            return cd.ListarMaterias();
        }
    }
}