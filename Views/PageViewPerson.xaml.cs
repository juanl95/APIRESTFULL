using Microsoft.Maui.Controls;
using APIRESTFULL.Models;
using APIRESTFULL.Controllers;
using System.Threading.Tasks;
using System; // Necesario para la clase Exception

namespace APIRESTFULL.Views
{
    public partial class PageViewPerson : ContentPage
    {
        // Usamos 'readonly' para la ID que no cambia
        private readonly int PersonasId;

        // Inicializamos a 'new Personas()' para evitar advertencias de nulidad 
        // y asegurar que CurrentPerson siempre tenga un objeto base.
        private Personas CurrentPerson = new Personas();

        public PageViewPerson(int id)
        {
            InitializeComponent();
            PersonasId = id;
            // No se establece el BindingContext aquí, se hace después de cargar los datos.
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadPersonData(PersonasId);
        }

        private async Task LoadPersonData(int id)
        {
            try
            {
                // GetPerson devuelve Personas? (tipo nulable)
                var personResult = await PersonasController.GetPerson(id);

                if (personResult != null)
                {
                    // Asignamos el resultado no nulo
                    CurrentPerson = personResult;
                    this.BindingContext = CurrentPerson;
                }
                else
                {
                    await DisplayAlert("Error", "No se encontró la persona.", "Aceptar");
                    await Navigation.PopAsync();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error al cargar los datos: {ex.Message}", "Aceptar");
                await Navigation.PopAsync();
            }
        }

        // Evento corregido a PascalCase
        private async void BtnGuardar_Clicked(object sender, EventArgs e)
        {
            // Usamos el operador de coalescencia nula '??' como guardia
            var personToUpdate = CurrentPerson ?? new Personas();

            bool confirmed = await DisplayAlert("Confirmar", "¿Deseas guardar los cambios?", "Sí", "No");
            if (confirmed)
            {
                // ✅ CORRECCIÓN CLAVE: Solución al error "Ninguna sobrecarga..."
                // Llamamos a UpdatePerson con UN SOLO argumento (el objeto Personas),
                // ya que la corrección previa del Controller eliminó el argumento 'id'.
                bool success = await PersonasController.UpdatePerson(personToUpdate);

                if (success)
                {
                    await DisplayAlert("Éxito", "Los cambios han sido guardados correctamente.", "Aceptar");
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Error", "No se pudieron guardar los cambios. Intenta de nuevo.", "Aceptar");
                }
            }
        }

        // Evento corregido a PascalCase
        private async void BtnEliminar_Clicked(object sender, EventArgs e)
        {
            var personToDelete = CurrentPerson ?? new Personas(); // Desreferencia segura

            bool confirmed = await DisplayAlert("Confirmar", "¿Estás seguro de que quieres ELIMINAR este registro?", "Sí, Eliminar", "Cancelar");

            if (confirmed)
            {
                // Usamos el ID del objeto seguro
                bool success = await PersonasController.DeletePerson(personToDelete.Id);
                if (success)
                {
                    await DisplayAlert("Éxito", "El registro ha sido eliminado.", "Aceptar");
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo eliminar el registro.", "Aceptar");
                }
            }
        }

        // Evento corregido a PascalCase
        private async void BtnFoto_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Funcionalidad", "Aquí se implementaría la selección de una nueva foto.", "Entendido");
        }
    }
}