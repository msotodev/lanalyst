namespace Lanalyst.Mobile
{
	public partial class AppShell : Shell
	{
		public AppShell()
		{
			InitializeComponent();

			RegisterRoutes();
		}

		private static void RegisterRoutes()
		{
			//Routing.RegisterRoute(VEHICLE_DATA_PAGE_ROUTE, typeof(VehicleDataPage));
		}
	}
}