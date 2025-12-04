// EN Views/PageListPersons.xaml.cs
using Microsoft.Maui.Controls;
using APIRESTFULL.Controllers;
using APIRESTFULL.Models;
using System; // ✅ Aseguramos el using

namespace APIRESTFULL.Views
{
    public partial class PageListPersons : ContentPage
    {
        public PageListPersons()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            ListaPersonas.SelectedItem = null;

            try
            {
                // ✅ 'PersonasController.GetPersons()' ahora se resuelve correctamente.
                ListaPersonas.ItemsSource = await PersonasController.GetPersons();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error de Conexión", $"No se pudieron cargar las personas: {ex.Message}", "Aceptar");
            }
        }

        private void NuevaPersona_Clicked(object sender, EventArgs e)
        {
            // ✅ Simplificación de 'new PageCreatePerson()' a 'new()'
            Navigation.PushAsync(new PageCreatePerson());
        }

        private void ListaPersonas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0) return;

            // ✅ Usar coincidencia de patrones (is Personas item) resuelve la desreferencia de posible NULL
            if (e.CurrentSelection[0] is Personas item)
            {
                ListaPersonas.SelectedItem = null;

                // Ahora 'item' está garantizado como Personas no nulo.
                Navigation.PushAsync(new PageViewPerson(item.Id));
            }
        }
    }
}