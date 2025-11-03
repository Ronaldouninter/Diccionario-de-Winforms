using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diccionario_de_Winforms
{
    internal class Alumno
    {
        public Alumno(string nombre, int edad, int matricula)
        {
            Nombre = nombre;
            Edad = edad;
            Matricula = matricula;
        }

        public string Nombre { get; set; }
        public int Edad { get; set; }
        public int Matricula  { get; set; }
        
    }
}
