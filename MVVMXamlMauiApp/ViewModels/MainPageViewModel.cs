namespace MVVMXamlMauiApp.ViewModels;

public sealed partial class MainPageViewModel(IPopupService popupService)  : BaseViewModel(popupService)
{
    public async Task GreetUser()
    {
        _ = await ShowPopupAsync(title:"Hello!", message:"Welcome to Maui Xaml MVVM!",isDismissable:true);
    }
}

