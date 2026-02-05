using System.Collections.Generic;

namespace Core
{
    public static class LibrosAlmacenados
    {
        public static List<Libro> Libros { get; private set; }

        static LibrosAlmacenados()
        {
            Libros = new List<Libro>();
        }

        // You might want methods here to load/save to an actual file
        // but for now, it's an in-memory collection.
    }
}