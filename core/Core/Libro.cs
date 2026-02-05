namespace Core
{
    public class Libro
    {
        public string Nombre { get; set; }
        public string ISBN { get; set; }
        public string Genero { get; set; }
        public int AnioPublicacion { get; set; }
        public string Editorial { get; set; }
        public List<Autor> Autores { get; set; }

        public Libro()
        {
            Autores = new List<Autor>();
        }
    }
}