using System;
using System.IO;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Media;
using System.Threading.Tasks;
using APIRESTFULL.Models;
using APIRESTFULL.Controllers;

namespace APIRESTFULL.Views
{
    public partial class PageCreatePerson : ContentPage
    {
        // Usamos 'null!' para silenciar la advertencia de nulidad y se inicializa en el constructor o en el constructor implícito.
        private string base64Image = string.Empty;

        public PageCreatePerson()
        {
            InitializeComponent();
            // Ya no es necesario inicializar base64Image si se inicializa arriba con string.Empty
        }

        // ✅ MÉTODO REQUERIDO: BtnFoto_Clicked con la firma correcta
        private async void BtnFoto_Clicked(object sender, EventArgs e)
        {
            try
            {
                // Verifica y solicita permisos si es necesario
                var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.Camera>();
                    if (status != PermissionStatus.Granted)
                    {
                        await DisplayAlert("Permiso Requerido", "Necesitas otorgar permiso para la cámara.", "OK");
                        return;
                    }
                }

                var photo = await MediaPicker.Default.CapturePhotoAsync();

                if (photo != null)
                {
                    using var stream = await photo.OpenReadAsync();
                    byte[] bytes = new byte[stream.Length];

                    // ✅ CORRECCIÓN CLAVE: Uso de ReadAsync con AsMemory() para compatibilidad moderna
                    await stream.ReadAsync(bytes.AsMemory(0, bytes.Length));

                    base64Image = Convert.ToBase64String(bytes);

                    // ✅ Usamos new(bytes) para simplificar la inicialización
                    foto.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
                }
            }
            catch (Exception ex)
            {
                // Manejo de error si el usuario cancela o falla el permiso
                await DisplayAlert("Error al Tomar Foto", ex.Message, "OK");
            }
        }

        // ✅ MÉTODO REQUERIDO: BtnGuardar_Clicked con la firma correcta
        private async void BtnGuardar_Clicked(object sender, EventArgs e)
        {
            // Validamos campos de entrada simples para evitar mandar nulos
            if (string.IsNullOrWhiteSpace(Nombres.Text) || string.IsNullOrWhiteSpace(Apellidos.Text))
            {
                await DisplayAlert("Advertencia", "Los campos Nombre y Apellidos son obligatorios.", "OK");
                return;
            }

            // ✅ Simplificación de inicialización
            var persona = new Personas
            {
                // ✅ Manejo de posibles nulos con operador '??' para asegurar cadenas vacías si el Entry es null
                Nombres = Nombres.Text ?? string.Empty,
                Apellidos = Apellidos.Text ?? string.Empty,
                Direccion = Direccion.Text ?? string.Empty,
                Telefono = Telefono.Text ?? string.Empty,
                Foto = base64Image ?? string.Empty
            };

            var res = await PersonasController.CreatePerson(persona);

            // ✅ CORRECCIÓN CLAVE: Usamos las propiedades IsSuccess y Message (PascalCase)
            if (res.IsSuccess)
            {
                await DisplayAlert("Éxito", res.Message, "OK");
                await Navigation.PopAsync();
            }
            else
            {
                // Mostrar error detallado si la API lo proporciona
                await DisplayAlert("Error al Guardar", res.Message, "OK");
            }
        }
    }
}