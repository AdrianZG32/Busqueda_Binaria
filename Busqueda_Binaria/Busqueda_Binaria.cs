using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Busqueda_Binaria
{
    internal class Busqueda_Binaria
    {
        public static Estudiante BuscarPorCalificacion(List<Estudiante> lista, double calificacionBuscada)
        {
            int inicio = 0;
            int fin = lista.Count - 1;

            while (inicio <= fin)
            {
                int medio = (inicio + fin) / 2;
                if (lista[medio].Calificacion == calificacionBuscada)
                    return lista[medio];
                else if (lista[medio].Calificacion < calificacionBuscada)
                    inicio = medio + 1;
                else
                    fin = medio - 1;
            }

            return null;
        }
    }
}
