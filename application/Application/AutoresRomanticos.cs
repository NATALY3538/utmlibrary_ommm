using System.Collections.Generic;
using System.Linq;
using Core; // To use Libro and Autor classes

namespace Application
{
    public static class AutoresRomanticos
    {
        /// <summary>
        /// Obtiene una lista de autores que han escrito libros del género "Romance".
        /// </summary>
        /// <param name="libros">La lista completa de libros disponibles.</param>
        /// <returns>Una lista de objetos Autor que han escrito al menos un libro de romance.</returns>
        public static List<Autor> ObtenerAutoresDeNovelasRomanticas(List<Libro> libros)
        {
            if (libros == null)
            {
                return new List<Autor>();
            }

            // Get all books categorized as "Romance"
            var librosRomanticos = libros.Where(libro => libro.Genero == "Romance").ToList();

            // Extract all unique authors from these romantic books based on their name
            var autoresRomanticos = librosRomanticos
                                    .Where(libro => libro.Autores != null)
                                    .SelectMany(libro => libro.Autores)
                                    .GroupBy(autor => autor.Nombre) // Group by author name to get unique authors
                                    .Select(group => group.First()) // Select the first author from each group
                                    .ToList();

            return autoresRomanticos;
        }
    }
}