using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Busqueda_Binaria
{
    internal class Estudiante
    {
            public string Nombre { get; set; }
            public string Matricula { get; set; }
            public double Calificacion { get; set; }

            public Estudiante(string nombre, string matricula, double calificacion)
            {
                Nombre = nombre;
                Matricula = matricula;
                Calificacion = calificacion;
            }
        }
    }
