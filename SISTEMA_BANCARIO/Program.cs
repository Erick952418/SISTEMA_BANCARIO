using SISTEMA_BANCARIO.Big_Dat.Data;
using SISTEMA_BANCARIO.Big_Dat.Formularios;
using System;
using System.Windows.Forms;

namespace SISTEMA_BANCARIO
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            try
            {
                // Instanciamos el contexto mapeado en el Paso 6
                using (BancoContext db = new BancoContext())
                {
                    // Intentamos conectar al servidor DESKTOP-F9R69KO\SQLEXPRESS
                    if (db.Database.CanConnect())
                    {
                        MessageBox.Show(
                            "Conexión Exitosa con SQL Server.\n¡La base de datos BANCO_BIGDATA está lista!",
                            "Finanzas ATLANTA - Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            "No se pudo establecer la conexión con el servidor SQL Server.\n\nPor favor, verifica lo siguiente:\n1. Que tu instancia de SQLEXPRESS esté encendida.\n2. Que la base de datos BANCO_BIGDATA exista.",
                            "Finanzas ATLANTA - Error de Conexión",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return; // Cancela el encendido de la aplicación si no hay base de datos
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error crítico al inicializar el ORM:\n{ex.Message}",
                    "Error Crítico de Sistema",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return; // Detiene la ejecución por seguridad
            }

            // Si la conexión pasó la prueba con éxito, abre tu formulario principal
            Application.Run(new FrmMenuPrincipal());
        }
    }
}