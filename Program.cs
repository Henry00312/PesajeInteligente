using PesajeInteligente.Data;
using PesajeInteligente.Views;

namespace PesajeInteligente
{
    internal static class Program
    {
        [STAThread]
        static async Task Main()
        {
            ApplicationConfiguration.Initialize();

            // Crear la base de datos si no existe
            await EnsureDatabaseCreated();

            // Ejecutar la aplicación
            Application.Run(new FormCompanyList());
        }

        private static async Task EnsureDatabaseCreated()
        {
            try
            {
                using var context = new PesajeInteligenteContext();
                await context.Database.EnsureCreatedAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear la base de datos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}