namespace MVVMXamlMauiApp.Pages;

public partial class MainPage : BasePage<MainPageViewModel>
{
	public MainPage(MainPageViewModel vm) : base(vm)
    {
		InitializeComponent();
	}
	private async void PageLoaded(object sender, EventArgs e)
	{
		if (BindingContext is MainPageViewModel vm)
		{
			await vm.GreetUser();
		}
	}
}