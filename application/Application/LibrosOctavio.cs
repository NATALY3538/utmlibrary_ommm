using System.Collections.Generic;
using System.Linq;
using Core; // To use the Libro class

namespace Application
{
    public static class LibrosOctavio
    {
        /// <summary>
        /// Filtra una lista de libros y devuelve aquellos que tienen a "Octavio Paz" en su lista de autores.
        /// </summary>
        /// <param name="libros">La lista de libros a filtrar.</param>
        /// <returns>Una nueva lista que contiene solo los libros de "Octavio Paz".</returns>
        public static List<Libro> ObtenerLibrosPorOctavioPaz(List<Libro> libros)
        {
            if (libros == null)
            {
                return new List<Libro>();
            }

            // Using LINQ to filter books where the Autores list contains "Octavio Paz"
            return libros.Where(libro => libro.Autores != null && libro.Autores.Any(autor => autor.Nombre == "Octavio Paz")).ToList();
        }
    }
}