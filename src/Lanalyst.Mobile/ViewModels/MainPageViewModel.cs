using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lanalyst.Application.Interfaces.UseCases;

namespace Lanalyst.Mobile.ViewModels
{
	public partial class MainPageViewModel(
		IResetScriptUseCase resetScript	
	) : ObservableObject
	{
		[RelayCommand]
		private async Task AppearingAsync()
		{
			await resetScript.ExecuteAsync();
		}
	}
}