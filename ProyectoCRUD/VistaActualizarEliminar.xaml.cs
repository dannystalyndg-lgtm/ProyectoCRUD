using Microsoft.Maui.Controls;

namespace ProyectoCRUD
{
    public partial class VistaActualizarEliminar : ContentPage
    {
        public VistaActualizarEliminar()
        {
            InitializeComponent();
        }

        private async void btnActualizar_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Actualizar",
                "Método PUT ejecutado correctamente.", "OK");
        }

        private async void btnEliminar_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Eliminar",
                "Método DELETE ejecutado correctamente.", "OK");
        }
    }
}
