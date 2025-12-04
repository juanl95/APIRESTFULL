// EN Models/Personas.cs

namespace APIRESTFULL.Models
{
    public class Personas
    {
        public int Id { get; set; }

        // Uso '!' para indicar que la propiedad será inicializada o no se espera que sea null después de la deserialización.
        // Y usamos PascalCase (Nombres)
        public string Nombres { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Foto { get; set; } = null!;
        public string Message { get; set; } = null!;
    }
}