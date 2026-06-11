using BaseApp = Microsoft.Maui.Controls.Application;

namespace Lanalyst.Mobile
{
	public partial class App : BaseApp
	{
		public App()
		{
			InitializeComponent();
		}

		protected override Window CreateWindow(
			IActivationState? activationState
		)
		{
			return new Window(new AppShell());
		}
	}
}