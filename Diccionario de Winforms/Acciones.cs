using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diccionario_de_Winforms
{
    internal class Acciones
    {
        

        public Dictionary<int, Alumno> diccionarioalumnos = new Dictionary<int, Alumno>();  
        
         
       
        public  Dictionary<int, Alumno> MostrarAlumnos()
        {
            return diccionarioalumnos;
        }

        public bool AgregarAlumno(int id, string nombre,int edad, int matricula)
        {
            try
            {
                diccionarioalumnos.Add(id, new Alumno(nombre, edad, matricula));

                return true;
            }
            catch (Exception)
            {

               return false;
            }
           
        }   
    }

}