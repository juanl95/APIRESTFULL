// EN Views/PageEditPerson.xaml.cs

using System;
using System.IO;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Media;
using APIRESTFULL.Models; // Asegurar el using
using APIRESTFULL.Controllers; // Asegurar el using

namespace APIRESTFULL.Views
{
    public partial class PageEditPerson : ContentPage
    {
        private int idperson; // ✅ Usar camelCase: 'idPerson' es preferido
        private string base64Image = "";

        public PageEditPerson(int id)
        {
            InitializeComponent();
            idperson = id;
            // No llamamos a LoadData en el constructor, sino en OnAppearing (es async)
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadData();
        }

        private async void LoadData()
        {
            // ✅ Desreferencia de una referencia posiblemente NULL: Añadir chequeo
            var p = await Controllers.PersonasController.GetPerson(idperson);

            if (p != null)
            {
                // ✅ Simplificación de asignación de texto
                Nombres.Text = p.Nombres;
                Apellidos.Text = p.Apellidos;
                Direccion.Text = p.Direccion;
                Telefono.Text = p.Telefono;

                base64Image = p.Foto;

                if (!string.IsNullOrEmpty(p.Foto))
                {
                    byte[] bytes = Convert.FromBase64String(p.Foto);
                    Foto.Source = ImageSource.FromStream(() => new MemoryStream(bytes)); // ✅ Simplificación de 'new MemoryStream(bytes)' a 'new(bytes)'
                }
            }
            else
            {
                await DisplayAlert("Error", "No se encontraron los datos para editar.", "OK");
                await Navigation.PopAsync();
            }
        }

        private async void CambiarFoto_Clicked(object sender, EventArgs e)
        {
            var photo = await MediaPicker.Default.CapturePhotoAsync();

            if (photo != null)
            {
                using var stream = await photo.OpenReadAsync();
                var bytes = new byte[stream.Length];

                // ✅ CORRECCIÓN CLAVE: Sobrecarga ReadAsync(Memory<byte>, CancellationToken)
                await stream.ReadAsync(bytes.AsMemory(0, bytes.Length));

                base64Image = Convert.ToBase64String(bytes);

                Foto.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
            }
        }

        private async void Guardar_Clicked(object sender, EventArgs e)
        {
            var persona = new Personas // ✅ Simplificación de 'new Models.Personas'
            {
                Id = idperson,
                // ✅ Manejo de posibles nulos en los Entry
                Nombres = Nombres.Text ?? string.Empty,
                Apellidos = Apellidos.Text ?? string.Empty,
                Direccion = Direccion.Text ?? string.Empty,
                Telefono = Telefono.Text ?? string.Empty,
                Foto = base64Image ?? string.Empty
            };

            // ✅ CORRECCIÓN CLAVE: Ninguna sobrecarga para 'UpdatePerson' toma 2 argumentos
            // La versión corregida del controlador solo toma el objeto 'persona'.
            var success = await Controllers.PersonasController.UpdatePerson(persona);

            if (success)
            {
                await DisplayAlert("Éxito", "Los datos de la persona han sido actualizados.", "OK");
            }
            else
            {
                await DisplayAlert("Error", "No se pudieron actualizar los datos.", "OK");
            }
            await Navigation.PopAsync();
        }
    }
}