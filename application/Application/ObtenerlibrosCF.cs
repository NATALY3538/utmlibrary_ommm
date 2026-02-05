using System.Collections.Generic;
using System.Linq;
using Core; // To use the Libro class

namespace Application
{
    public static class ObtenerLibrosCF
    {
        /// <summary>
        /// Filtra una lista de libros y devuelve aquellos cuyo género es "Ciencia Ficción".
        /// </summary>
        /// <param name="libros">La lista de libros a filtrar.</param>
        /// <returns>Una nueva lista que contiene solo los libros de "Ciencia Ficción".</returns>
        public static List<Libro> Ejecutar(List<Libro> libros)
        {
            if (libros == null)
            {
                return new List<Libro>();
            }

            return libros.Where(libro => libro.Genero == "Ciencia Ficción").ToList();
        }
    }
}