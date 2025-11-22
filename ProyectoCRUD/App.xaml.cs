using ProyectoCRUD;  // ← IMPORTANTE

namespace ProyectoCRUD
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new VistaActualizarEliminar(); // ← CORREGIDO
        }
    }
}
