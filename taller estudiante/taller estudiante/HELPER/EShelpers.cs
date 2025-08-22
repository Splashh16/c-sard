using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using taller_estudiante.DAO;
using taller_estudiante.MODEl;

namespace taller_estudiante.HELPER
{
    internal class EShelpers
    {
        private static estudiantedao dao = new estudiantedao();

        public static void seed()
        {
            Estudiante ob1 = new Estudiante()
            {
            documento = 1,
            Nombre = "jose pez",
            Apellido ="gomez",
            correo = "jose@gmail.com",
            estatura =  1.70,
            peso = 90,
            tipodesangre =  "o+"


            };
            Estudiante ob2 = new Estudiante()
            {
                documento = 2,
                Nombre = "maria lopes",
                Apellido = "dario",
                correo = "maria @gmail.com",
                estatura = 1.60,
                peso = 87,
                tipodesangre ="o-"
            };
                dao.Add(ob1);
            dao.Add(ob2);

        }
        
    }
}
