using CommunityToolkit.Maui.Services;

namespace MVVMXamlMauiApp.ViewModels;

public abstract partial class BasePopupViewModel(IPopupService popupService) : ObservableObject, IQueryAttributable
{
           
    public virtual void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        Title = (string)query[nameof(BasePopupViewModel.Title)];
        Message = (string)query[nameof(BasePopupViewModel.Message)];
    }

    protected readonly IPopupService _popupService = popupService;

    [ObservableProperty]
    private string? _title = string.Empty;

    [ObservableProperty]
    private string? _message = string.Empty;

    [RelayCommand]
    private async Task OkayClicked()
    {
        await _popupService.ClosePopupAsync(Shell.Current, true);
    }

    [RelayCommand]
    private async Task CancelClicked()
    {
        await _popupService.ClosePopupAsync(Shell.Current, false);
    }

}
