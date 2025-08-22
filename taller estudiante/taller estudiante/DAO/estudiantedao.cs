using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using taller_estudiante.MODEl;

namespace taller_estudiante.DAO
{
    public class estudiantedao
    {
        public static List<Estudiante> estudiantes = new List<Estudiante>();
        public List<Estudiante> GetAll()
        {
            return estudiantes;
        }
        public Estudiante GetById(int documento)
        {
            foreach (var e in estudiantes)
            {
                if (e.documento == documento)
                {
                    return e;
                }
            }

            return null;

        }
        public void Add(Estudiante estu)

        {
            var est = GetById(estu.documento);
            if (est != null)
            {
                

            }
            else

            {
                est.Nombre = estu.Nombre;
                est.Apellido = estu.Apellido;
                est.documento=estu.documento;
                est.tipodesangre=estu.tipodesangre;
                est.peso=estu.peso;
                est.correo=estu.correo;
                est.Foto=estu.Foto;


            }
        }
        public void update (Estudiante estu)
        {
            var est = GetById(estu.documento);
                if (est != null)
            {
                est.Nombre = estu.Nombre;
                est.Apellido = estu.Apellido;
                est.documento = estu.documento;
                est.tipodesangre = estu.tipodesangre;
                est.peso = estu.peso;
                est.correo = estu.correo;
                est.Foto = estu.Foto;
            }

        }
        public void delete(int documento)
        {
            var estu = GetById(documento);
            if (estu != null)
            {
                estudiantes.Remove(estu);
            }

        }
        
    }
}
