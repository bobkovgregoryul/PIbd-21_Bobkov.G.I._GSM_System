using GSM_System.Data;
using GSM_System.Forms;
using GSM_System.Reports;
using GSM_System.Repositories;
using GSM_System.Repositories.Implementations;
using Microsoft.Extensions.Configuration;
using PdfSharp;
using Serilog;
using Unity;

namespace GSM_System;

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
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        PdfSharpLicense.SetAgplLicense();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        try
        {
            Log.Information("Запуск приложения GSM_System");
            ApplicationConfiguration.Initialize();
            Application.Run(CreateContainer().Resolve<FormGSM>());
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Критическая ошибка при работе приложения");
            throw;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();

        container.RegisterInstance<ILogger>(Log.Logger);
        container.RegisterType<DataContext>();

        container.RegisterType<ICarRepository, CarRepository>();
        container.RegisterType<IDriverRepository, DriverRepository>();
        container.RegisterType<IFuelStationRepository, FuelStationRepository>();
        container.RegisterType<IRefillRepository, RefillRepository>();
        container.RegisterType<IRouteRepository, RouteRepository>();
        container.RegisterType<IRouteSheetRepository, RouteSheetRepository>();

        return container;
    }
}