using Consultation.App.Presenters;
using Consultation.App.Services;
using Consultation.App.Views;
using Consultation.App.Views.IViews;
using Consultation.BackEndCRUD.Service;
using Consultation.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Linq;

namespace Consultation.App
{
    internal static class Program
    {
        private static BulletinApiServer _apiServer;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static async Task Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NNaF5cXmBCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXpecXRcQ2BcV0BwVktWYUA=");

            ApplicationConfiguration.Initialize();

            // Start API Server for Next.js integration
            _apiServer = new BulletinApiServer();
            try
            {
                await _apiServer.StartAsync();

                MessageBox.Show(
              "Bulletin API Bridge is running on http://localhost:5000\n\n" +
          "You can now start your Next.js application.",
      "API Bridge Started",
              MessageBoxButtons.OK,
         MessageBoxIcon.Information);
             }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not start API server: {ex.Message}");
          MessageBox.Show(
              $"Failed to start API Bridge:\n{ex.Message}\n\n" +
            "The application will continue without API access.",
            "API Bridge Error",
         MessageBoxButtons.OK,
          MessageBoxIcon.Warning);
              // Continue running the app even if API server fails
       }

            AppDbContext appDbContext = new AppDbContext();
            try
            {
                EnsureDatabase(appDbContext);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database initialization failed:\n{ex.Message}\n\nPlease verify your SQL Server LocalDB installation and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            var authservice = new AuthService(appDbContext);

            ILoginView loginView = new LogInView();
            new LogInPresenter(loginView, authservice, appDbContext);

            // Run the login form and check the result
            var loginResult = ((Form)loginView).ShowDialog();

            // If login was successful, the MainView will already be shown
            // and will be the active form, so we run the application with it
            if (loginResult == DialogResult.OK)
            {
                // Find the active MainView form
                var mainForm = Application.OpenForms.OfType<MainView>().FirstOrDefault();
                if (mainForm != null)
                {
                    Application.Run(mainForm);
                }
            }

            // Stop API Server when app closes
            if (_apiServer != null && _apiServer.IsRunning)
            {
                await _apiServer.StopAsync();
            }
        }

        private static void EnsureDatabase(AppDbContext context)
        {
            try
            {
                context.Database.EnsureCreated();
            }
            catch (SqlException ex) when (ex.Message.Contains("Cannot create file", StringComparison.OrdinalIgnoreCase)
                                         || ex.Message.Contains("CREATE DATABASE failed", StringComparison.OrdinalIgnoreCase)
                                         || ex.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
            {
                var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                var databaseFile = Path.Combine(userProfile, "ConsultationDatabase.mdf");

                if (File.Exists(databaseFile))
                {
                    AttachDatabase(databaseFile);
                    context.Database.EnsureCreated();
                    return;
                }

                if (ex.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                throw;
            }
        }

        private static void AttachDatabase(string databaseFile)
        {
            var masterConnectionString =
                "Data Source=(localdb)\\MSSQLLocalDB;" +
                "Initial Catalog=master;" +
                "Integrated Security=True;" +
                "Encrypt=False;Trust Server Certificate=True;" +
                "Application Intent=ReadWrite;Multi Subnet Failover=False";

            using var connection = new SqlConnection(masterConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            var escapedFile = databaseFile.Replace("'", "''");
            command.CommandText =
                "IF DB_ID('ConsultationDatabase') IS NULL " +
                $"BEGIN CREATE DATABASE [ConsultationDatabase] ON (FILENAME = '{escapedFile}') FOR ATTACH; END";
            command.ExecuteNonQuery();
        }
    }
}

