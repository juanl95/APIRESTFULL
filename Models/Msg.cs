// EN Models/Msg.cs

namespace APIRESTFULL.Models
{
    public class Msg
    {
        // ❌ ANTES: issuccess
        // ✅ AHORA: IsSuccess (Resuelve los errores de compilación)
        public bool IsSuccess { get; set; }

        // ❌ ANTES: message
        // ✅ AHORA: Message (Resuelve los errores de compilación)
        public string Message { get; set; } = null!; // Usa 'null!' para la advertencia de nulidad
    }
}