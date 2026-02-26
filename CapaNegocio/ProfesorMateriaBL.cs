using System.Data;
using CapaDatos;   
namespace CapaNegocio
{
    public class ProfesorMateriaBL
    {
        ProfesorMateriaDAL dal = new ProfesorMateriaDAL();

   
        public void GuardarActualizar(int idProfesorMateria, int idProfesor, int idMateria)
        {
            if (idProfesor <= 0)
                throw new System.Exception("Debe seleccionar un profesor.");

            if (idMateria <= 0)
                throw new System.Exception("Debe seleccionar una materia.");

            dal.GuardarActualizar(idProfesorMateria, idProfesor, idMateria);
        }
        public DataTable Buscar(string texto)
        {
            return dal.Buscar(texto);
        }


        public void Eliminar(int idProfesorMateria)
        {
            if (idProfesorMateria <= 0)
                throw new System.Exception("Debe seleccionar un registro válido.");

            dal.Eliminar(idProfesorMateria);
        }


        public DataTable Listar()
        {
            return dal.Listar();
        }

  
        public DataTable ListarProfesores()
        {
            return dal.ListarProfesores();
        }

        // ===============================
        // LISTAR MATERIAS (ComboBox)
        // ===============================
        public DataTable ListarMaterias()
        {
            return dal.ListarMaterias();
        }
    }
}
