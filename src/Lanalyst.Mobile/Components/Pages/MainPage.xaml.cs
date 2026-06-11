using Lanalyst.Mobile.ViewModels;

namespace Lanalyst.Mobile.Components.Pages
{
	public partial class MainPage : ContentPage
	{
		private readonly MainPageViewModel _viewModel;

		public MainPage(MainPageViewModel viewModel)
		{
			InitializeComponent();

			BindingContext = _viewModel = viewModel;
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();

			_viewModel.AppearingCommand.ExecuteAsync(this);
		}
	}
}