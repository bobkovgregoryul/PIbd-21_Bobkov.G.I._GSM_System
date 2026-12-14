using GSM_System.Repositories;
using GSM_System.Repositories.Implementations;
using Unity;

namespace GSM_System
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
            Application.Run(CreateContainer().Resolve<FormGSM>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();
            container.RegisterType<ICarRepository, CarRepository>();
            container.RegisterType<IDriverRepository, DriverRepository>();
            container.RegisterType<IFuelStationRepository, FuelStationRepository>();
            container.RegisterType<IRefillRepository, RefillRepository>();
            container.RegisterType<IRouteRepository, RouteRepository>();
            container.RegisterType<IRouteSheetRepository, RouteSheetRepository>();

            return container;
        }
    }
}