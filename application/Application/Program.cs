using System;
using System.Collections.Generic;
using System.Linq; // Added for .SelectMany, .GroupBy, .Select, .Distinct
using Core; // For Libro, Autor, LibrosAlmacenados
using Application; // For the application services

namespace Application
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- UTMLibrary Application ---");

            // --- Sample Data (Existing Authors and Books) ---
            Autor octavioPaz = new Autor { Nombre = "Octavio Paz", PaisOrigen = "México", AnioNacimiento = 1914 };
            Autor gabrielGarciaMarquez = new Autor { Nombre = "Gabriel García Márquez", PaisOrigen = "Colombia", AnioNacimiento = 1927 };
            Autor isabelAllende = new Autor { Nombre = "Isabel Allende", PaisOrigen = "Chile", AnioNacimiento = 1942 };
            Autor julesVerne = new Autor { Nombre = "Julio Verne", PaisOrigen = "Francia", AnioNacimiento = 1828 };
            Autor janeAusten = new Autor { Nombre = "Jane Austen", PaisOrigen = "Reino Unido", AnioNacimiento = 1775 };
            Autor lauraRestrepo = new Autor { Nombre = "Laura Restrepo", PaisOrigen = "Colombia", AnioNacimiento = 1950 };

            Libro libro1 = new Libro
            {
                Nombre = "Cien años de soledad",
                ISBN = "978-0307474728",
                Genero = "Realismo Mágico",
                AnioPublicacion = 1967,
                Editorial = "Editorial Sudamericana",
                Autores = new List<Autor> { gabrielGarciaMarquez }
            };

            Libro libro2 = new Libro
            {
                Nombre = "El Laberinto de la Soledad",
                ISBN = "978-9681603522",
                Genero = "Ensayo",
                AnioPublicacion = 1950,
                Editorial = "Fondo de Cultura Económica",
                Autores = new List<Autor> { octavioPaz }
            };

            Libro libro3 = new Libro
            {
                Nombre = "Veinte mil leguas de viaje submarino",
                ISBN = "978-8423348630",
                Genero = "Ciencia Ficción",
                AnioPublicacion = 1870,
                Editorial = "Pierre-Jules Hetzel",
                Autores = new List<Autor> { julesVerne }
            };

            Libro libro4 = new Libro
            {
                Nombre = "Orgullo y Prejuicio",
                ISBN = "978-0141439518",
                Genero = "Romance",
                AnioPublicacion = 1813,
                Editorial = "T. Egerton, Whitehall",
                Autores = new List<Autor> { janeAusten }
            };

            Libro libro5 = new Libro
            {
                Nombre = "Delirio",
                ISBN = "978-8420471900",
                Genero = "Novela Negra",
                AnioPublicacion = 2004,
                Editorial = "Alfaguara",
                Autores = new List<Autor> { lauraRestrepo }
            };
            
            Libro libro6 = new Libro
            {
                Nombre = "Piedra de Sol",
                ISBN = "978-6071615598",
                Genero = "Poesía",
                AnioPublicacion = 1957,
                Editorial = "Fondo de Cultura Económica",
                Autores = new List<Autor> { octavioPaz }
            };

            Libro libro7 = new Libro
            {
                Nombre = "Crónica de una muerte anunciada",
                ISBN = "978-0307474728",
                Genero = "Realismo Mágico",
                AnioPublicacion = 1981,
                Editorial = "Editorial Sudamericana",
                Autores = new List<Autor> { gabrielGarciaMarquez }
            };

            // --- Add Sample Books using AgregarLibro ---
            AgregarLibro.Ejecutar(libro1);
            AgregarLibro.Ejecutar(libro2);
            AgregarLibro.Ejecutar(libro3);
            AgregarLibro.Ejecutar(libro4);
            AgregarLibro.Ejecutar(libro5);
            AgregarLibro.Ejecutar(libro6);
            AgregarLibro.Ejecutar(libro7);

            bool exitApp = false;
            while (!exitApp)
            {
                Console.WriteLine("\n--- Menú Principal UTMLibrary ---");
                Console.WriteLine("1. Agregar un nuevo libro");
                Console.WriteLine("2. Mostrar autores de novelas románticas");
                Console.WriteLine("3. Mostrar libros de Octavio Paz");
                Console.WriteLine("4. Mostrar libros de Ciencia Ficción");
                Console.WriteLine("5. Mostrar todos los autores");
                Console.WriteLine("6. Mostrar todos los libros");
                Console.WriteLine("7. Mostrar autores colombianos");
                Console.WriteLine("8. Salir");
                Console.Write("Seleccione una opción: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n--- Agregar un Nuevo Libro ---");
                        Libro nuevoLibro = new Libro();
                        nuevoLibro.Nombre = GetUserInput("Nombre del libro: ")!;
                        nuevoLibro.ISBN = GetUserInput("ISBN: ")!;
                        nuevoLibro.Genero = GetUserInput("Género: ")!;

                        int anioPublicacion;
                        while (!int.TryParse(GetUserInput("Año de publicación: "), out anioPublicacion))
                        {
                            Console.WriteLine("Entrada inválida. Por favor, ingrese un número para el año.");
                        }
                        nuevoLibro.AnioPublicacion = anioPublicacion;

                        nuevoLibro.Editorial = GetUserInput("Editorial: ")!;

                        Console.WriteLine("Ingrese los autores (deje en blanco y presione Enter para terminar):");
                        List<Autor> autoresLibro = new List<Autor>();
                        string nombreAutor = string.Empty;
                        do
                        {
                            nombreAutor = GetUserInput("Nombre del autor: ")!;
                            if (!string.IsNullOrWhiteSpace(nombreAutor))
                            {
                                string paisOrigen = GetUserInput($"País de origen de {nombreAutor}: ")!;
                                int anioNacimiento;
                                while (!int.TryParse(GetUserInput($"Año de nacimiento de {nombreAutor}: "), out anioNacimiento))
                                {
                                    Console.WriteLine("Entrada inválida. Por favor, ingrese un número para el año de nacimiento.");
                                }
                                autoresLibro.Add(new Autor { Nombre = nombreAutor, PaisOrigen = paisOrigen, AnioNacimiento = anioNacimiento });
                            }
                        } while (!string.IsNullOrWhiteSpace(nombreAutor));
                        nuevoLibro.Autores = autoresLibro;

                        AgregarLibro.Ejecutar(nuevoLibro);
                        Console.WriteLine($"Libro '{nuevoLibro.Nombre}' agregado exitosamente.");
                        break;

                    case "2":
                        Console.WriteLine("\n--- Autores de Novelas Románticas ---");
                        List<Autor> romanticAuthors = AutoresRomanticos.ObtenerAutoresDeNovelasRomanticas(Core.LibrosAlmacenados.Libros);
                        if (romanticAuthors.Any())
                        {
                            foreach (var autor in romanticAuthors)
                            {
                                Console.WriteLine($"Nombre: {autor.Nombre}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se encontraron autores de novelas románticas.");
                        }
                        break;

                    case "3":
                        Console.WriteLine("\n--- Libros de Octavio Paz ---");
                        List<Libro> librosOctavio = LibrosOctavio.ObtenerLibrosPorOctavioPaz(Core.LibrosAlmacenados.Libros);
                        if (librosOctavio.Any())
                        {
                            foreach (var libro in librosOctavio)
                            {
                                Console.WriteLine($"Título: {libro.Nombre}, Género: {libro.Genero}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se encontraron libros de Octavio Paz.");
                        }
                        break;

                    case "4":
                        Console.WriteLine("\n--- Libros de Ciencia Ficción ---");
                        List<Libro> cienciaFiccionLibros = ObtenerLibrosCF.Ejecutar(Core.LibrosAlmacenados.Libros);
                        if (cienciaFiccionLibros.Any())
                        {
                            foreach (var libro in cienciaFiccionLibros)
                            {
                                Console.WriteLine($"Título: {libro.Nombre}, Autor: {string.Join(", ", libro.Autores.Select(a => a.Nombre))}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se encontraron libros de Ciencia Ficción.");
                        }
                        break;
                    
                    case "5":
                        Console.WriteLine("\n--- Todos los Autores ---");
                        List<Autor> allAuthors = Core.LibrosAlmacenados.Libros
                                                    .Where(libro => libro.Autores != null)
                                                    .SelectMany(libro => libro.Autores)
                                                    .GroupBy(autor => autor.Nombre)
                                                    .Select(group => group.First())
                                                    .ToList();
                        if (allAuthors.Any())
                        {
                            foreach (var autor in allAuthors)
                            {
                                Console.WriteLine($"Nombre: {autor.Nombre}, País: {autor.PaisOrigen}, Año Nacimiento: {autor.AnioNacimiento}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se encontraron autores.");
                        }
                        break;

                    case "6":
                        Console.WriteLine("\n--- Todos los Libros ---");
                        if (Core.LibrosAlmacenados.Libros.Any())
                        {
                            foreach (var libro in Core.LibrosAlmacenados.Libros)
                            {
                                Console.WriteLine($"Título: {libro.Nombre}, Género: {libro.Genero}, Autores: {string.Join(", ", libro.Autores.Select(a => a.Nombre))}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se han añadido libros.");
                        }
                        break;

                    case "7":
                        Console.WriteLine("\n--- Autores Colombianos ---");
                        List<Autor> allAuthorsForColombianCheck = Core.LibrosAlmacenados.Libros
                                                    .Where(libro => libro.Autores != null)
                                                    .SelectMany(libro => libro.Autores)
                                                    .GroupBy(autor => autor.Nombre)
                                                    .Select(group => group.First())
                                                    .ToList();

                        List<Autor> colombianAuthors = EscritoresColombianos.ObtenerAutoresColombianos(allAuthorsForColombianCheck);

                        if (colombianAuthors.Any())
                        {
                            foreach (var autor in colombianAuthors)
                            {
                                Console.WriteLine($"Nombre: {autor.Nombre}, Año Nacimiento: {autor.AnioNacimiento}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se encontraron autores colombianos.");
                        }
                        break;

                    case "8":
                        exitApp = true;
                        Console.WriteLine("Saliendo de la aplicación. ¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                        break;
                }
            }
        }

        // Helper method to get user input
        static string GetUserInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }
    }
}