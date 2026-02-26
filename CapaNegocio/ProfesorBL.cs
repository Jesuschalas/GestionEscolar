using Capa_Datos;
using CapaDatos;
using System.Collections.Generic;
using System.Linq;

namespace CapaNegocio
{
    public class ProfesorBL
    {
        public static object Listar()
        {
            using (var context = new GestionEscolarEntities())
            {
                var lista = context.Profesor
                    .Where(p => p.Estado == true)
                    .Select(p => new
                    {
                        p.id_Profesor,
                        p.Nombre_Profesor,
                        p.Telefono,
                        p.Email,
                        p.id_Area_Tecnica,
                        Area = p.Area_Tecnica.Nombre_Area_Tecnica
                    })
                    .ToList();

                return lista;
            }
        }

        public static List<Profesor> Buscar(string texto)
        {
            using (var context = new GestionEscolarEntities())
            {
                return context.Profesor
                    .Where(p =>
                        p.Estado == true &&
                        (
                            p.Nombre_Profesor.Contains(texto) ||
                            p.Email.Contains(texto)
                        )
                    )
                    .ToList();
            }
        }

        public static void Guardar(Profesor p)
        {
            using (var context = new GestionEscolarEntities())
            {
                p.Estado = true;
                context.Profesor.Add(p);
                context.SaveChanges();
            }
        }

        public static void Actualizar(Profesor p)
        {
            using (var context = new GestionEscolarEntities())
            {
                var prof = context.Profesor.Find(p.id_Profesor);
                if (prof != null)
                {
                    prof.Nombre_Profesor = p.Nombre_Profesor;
                    prof.Telefono = p.Telefono;
                    prof.Email = p.Email;
                    prof.id_Area_Tecnica = p.id_Area_Tecnica;
                    context.SaveChanges();
                }
            }
        }

        public static void Eliminar(int id)
        {
            using (var context = new GestionEscolarEntities())
            {
                var prof = context.Profesor.Find(id);
                if (prof != null)
                {
                    prof.Estado = false;
                    context.SaveChanges();
                }
            }
        }
    }
}