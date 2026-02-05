using System.Collections.Generic;
using System.Linq;
using Core; // To use the Autor class

namespace Application
{
    public static class EscritoresColombianos
    {
        /// <summary>
        /// Filtra una lista de autores y devuelve aquellos cuyo país de origen es "Colombia".
        /// </summary>
        /// <param name="autores">La lista de autores a filtrar.</param>
        /// <returns>Una nueva lista que contiene solo los autores de "Colombia".</returns>
        public static List<Autor> ObtenerAutoresColombianos(List<Autor> autores)
        {
            if (autores == null)
            {
                return new List<Autor>();
            }

            return autores.Where(autor => autor.PaisOrigen == "Colombia").ToList();
        }
    }
}