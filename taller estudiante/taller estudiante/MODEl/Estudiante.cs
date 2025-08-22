using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace taller_estudiante.MODEl
{
    public class Estudiante
    {
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string tipodesangre { get; set; } = "";
        public double estatura { get; set; } 
        public int peso { get; set; }
        public int documento { get; set; } 
        public string correo { get; set; }
        public byte[] Foto { get; set; }
    }
}
