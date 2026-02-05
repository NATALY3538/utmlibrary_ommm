using Core; // To use the Libro class and LibrosAlmacenados

namespace Application
{
    public static class AgregarLibro
    {
        /// <summary>
        /// Agrega un libro a la colección de libros almacenados en la aplicación.
        /// </summary>
        /// <param name="libro">El libro a agregar.</param>
        public static void Ejecutar(Libro libro)
        {
            if (libro != null)
            {
                LibrosAlmacenados.Libros.Add(libro);
            }
        }
    }
}