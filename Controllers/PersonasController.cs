using Newtonsoft.Json;
using System.Text;
using APIRESTFULL.Models;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Net.Http.Headers; // Importación útil, aunque opcional

namespace APIRESTFULL.Controllers
{
    public static class PersonasController
    {
        private static string URL = "http://192.168.1.39/crud-php/";


        // --- LISTAR TODAS LAS PERSONAS ---
        public static async Task<List<Personas>> GetPersons()
        {
            using var client = new HttpClient(); // ✅ Simplificación 'using'
            {
                try
                {
                    var response = await client.GetAsync(URL + "GetPersons.php");
                    response.EnsureSuccessStatusCode();

                    var json = await response.Content.ReadAsStringAsync();

                    // ✅ Desreferencia segura (usa '?' y maneja el posible NULL)
                    var lista = JsonConvert.DeserializeObject<List<Personas>>(json);

                    // ✅ Simplificación de inicialización de colección (new List<Personas>() a new())
                    return lista ?? new();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener personas: {ex.Message}");
                    return new(); // ✅ Simplificación 'new()'
                }
            }
        }

        // --- CREAR UNA PERSONA ---
        public static async Task<Models.Msg> CreatePerson(Personas persona)
        {
            var contenido = new StringContent( // ✅ Simplificación 'new'
                JsonConvert.SerializeObject(persona),
                Encoding.UTF8,
                "application/json"
            );

            using var client = new HttpClient();
            {
                try
                {
                    var response = await client.PostAsync(URL + "PostPersons.php", contenido);
                    response.EnsureSuccessStatusCode();

                    var json = await response.Content.ReadAsStringAsync();

                    // ✅ Uso de IsSuccess/Message corregido
                    var msg = JsonConvert.DeserializeObject<Models.Msg>(json);

                    // Retorna el mensaje o un objeto Msg de error si la deserialización falla (Desreferencia NULL)
                    return msg ?? new Models.Msg() { IsSuccess = false, Message = "Error desconocido al crear." };
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al crear persona: {ex.Message}");
                    return new Models.Msg() { IsSuccess = false, Message = $"Error de conexión: {ex.Message}" };
                }
            }
        }

        // --- OBTENER UNA PERSONA POR ID ---
        public static async Task<Personas?> GetPerson(int id) // Retorna Personas? para manejar NULL
        {
            using var client = new HttpClient();
            {
                try
                {
                    var response = await client.GetAsync(URL + "GetPersonById.php?id=" + id);
                    response.EnsureSuccessStatusCode();

                    var json = await response.Content.ReadAsStringAsync();

                    return JsonConvert.DeserializeObject<Personas>(json);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener persona: {ex.Message}");
                    return null;
                }
            }
        }

        // --- EDITAR UNA PERSONA ---
        // ✅ Se eliminó el parámetro 'id' no utilizado para resolver la advertencia.
        public static async Task<bool> UpdatePerson(Personas persona)
        {
            var contenido = new StringContent( // ✅ Simplificación 'new'
                JsonConvert.SerializeObject(persona),
                Encoding.UTF8,
                "application/json"
            );

            using var client = new HttpClient();
            {
                try
                {
                    var response = await client.PostAsync(URL + "UpdatePerson.php", contenido);
                    response.EnsureSuccessStatusCode();

                    var json = await response.Content.ReadAsStringAsync();
                    var msg = JsonConvert.DeserializeObject<Models.Msg>(json);

                    // ✅ Corrección de comparación de cadenas (StringComparison.OrdinalIgnoreCase)
                    return msg != null &&
                           !string.IsNullOrEmpty(msg.Message) &&
                           !msg.Message.Contains("error", StringComparison.OrdinalIgnoreCase);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al actualizar persona: {ex.Message}");
                    return false;
                }
            }
        }

        // --- ELIMINAR UNA PERSONA ---
        public static async Task<bool> DeletePerson(int id)
        {
            using var client = new HttpClient();
            {
                try
                {
                    var response = await client.GetAsync(URL + "DeletePerson.php?id=" + id);
                    response.EnsureSuccessStatusCode();

                    var json = await response.Content.ReadAsStringAsync();
                    var msg = JsonConvert.DeserializeObject<Models.Msg>(json);

                    // ✅ Corrección de comparación de cadenas (StringComparison.OrdinalIgnoreCase)
                    return msg != null &&
                           !string.IsNullOrEmpty(msg.Message) &&
                           !msg.Message.Contains("error", StringComparison.OrdinalIgnoreCase);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al eliminar persona: {ex.Message}");
                    return false;
                }
            }
        }
    }
}