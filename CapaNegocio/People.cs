using Capa_Datos;
using CapaDatos;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace CapaNegocio
{
  
    public class EstudianteBL
    {
        EstudianteDAL dal = new EstudianteDAL();

        public DataTable Listar()
        {
            return dal.Listar();
        }


        public static object ListarConArea()
        {
            using (var context = new GestionEscolarEntities())
            {
                var consulta =
                    from e in context.Estudiante
                    join a in context.Area_Tecnica
                        on e.id_Area_Tecnica equals a.id_Area_Tecnica
                    where e.Estado == true
                    select new
                    {
                        e.id_Estudiante,
                        e.Nombre,
                        e.Apellidos,
                        e.Direccion,
                        e.Telefono,
                        e.Email,
                        e.id_Area_Tecnica,
                        AreaTecnica = a.Nombre_Area_Tecnica
                    };

                return consulta.ToList();
            }
        }




        public static List<Estudiante> Buscar(string texto)
        {
            using (var context = new GestionEscolarEntities())
            {
                return context.Estudiante
                    .Where(e =>
                        e.Estado == true &&
                        (
                            e.Nombre.Contains(texto) ||
                            e.Apellidos.Contains(texto) ||
                            e.Email.Contains(texto)
                        )
                    )
                    .ToList();
            }
        }

        public static void Guardar(Estudiante e)
        {
            using (var context = new GestionEscolarEntities())
            {
                e.Estado = true;
                context.Estudiante.Add(e);
                context.SaveChanges();
            }
        }

        public class MateriaBL
        {
            public static DataTable ObtenerMateriasProfesorPorArea(int idArea)
            {
                return MateriaDAL.ListarMateriasProfesorPorArea(idArea);
            }

            public static DataTable ObtenerAreas()
            {
                return MateriaDAL.ListarAreas();
            }
        }


        public static void Actualizar(Estudiante e)
        {
            using (var context = new GestionEscolarEntities())
            {
                var est = context.Estudiante.Find(e.id_Estudiante);
                if (est != null)
                {
                    est.Nombre = e.Nombre;
                    est.Apellidos = e.Apellidos;
                    est.Direccion = e.Direccion;
                    est.Telefono = e.Telefono;
                    est.Email = e.Email;
                    est.id_Area_Tecnica = e.id_Area_Tecnica;
                    context.SaveChanges();
                }
            }
        }

        public static void Eliminar(int id)
        {
            using (var context = new GestionEscolarEntities())
            {
                var est = context.Estudiante.Find(id);
                if (est != null)
                {
                    est.Estado = false;
                    context.SaveChanges();
                }
            }
        }
    }
}
