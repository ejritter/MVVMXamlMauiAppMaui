

namespace MVVMXamlMauiApp.ViewModels;

public abstract class BaseViewModel(IPopupService popupService) : ObservableObject
{
    

    protected readonly IPopupService _popupService = popupService;
    protected static AppTheme CurrentTheme => Application.Current?.RequestedTheme switch
    {
        AppTheme.Light => AppTheme.Light,
        AppTheme.Dark  => AppTheme.Dark,
        _              => AppTheme.Dark
    };
    protected virtual async Task<bool> ShowPopupAsync(string title, string message, bool isDismissable = true)
    {
        var queryAttributes = new Dictionary<string, object>
        {
            [nameof(BasePopupViewModel.Title)] = title,
            [nameof(BasePopupViewModel.Message)] = message
        };

        var results = await _popupService
                                .ShowPopupAsync<GeneralPopupViewModel>
                                   (shell: Shell.Current,
                                    options: new PopupOptions
                                    {
                                        CanBeDismissedByTappingOutsideOfPopup = isDismissable,
                                        PageOverlayColor = CurrentTheme == AppTheme.Light ? Colors.White : Colors.Black
                                    },
                                    shellParameters: queryAttributes);
        if (results is not null &&
                 results is IPopupResult<bool> userResults)
        {
            return userResults.Result;
        }
        else
        {
            return false;
        }
    }
}
