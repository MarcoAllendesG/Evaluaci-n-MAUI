using CommunityToolkit.Mvvm.ComponentModel;

namespace Evaluación_MAUI.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool isBusy;

        [ObservableProperty]
        private string title = string.Empty;

        public bool IsNotBusy => !IsBusy;

        protected async Task ShowAlertAsync(string title, string message, string cancel = "Aceptar")
        {
            if (Shell.Current is not null)
                await Shell.Current.DisplayAlert(title, message, cancel);
        }

        protected async Task<bool> ShowConfirmAsync(string title, string message, string accept = "Sí", string cancel = "No")
        {
            if (Shell.Current is not null)
                return await Shell.Current.DisplayAlert(title, message, accept, cancel);
            return false;
        }
    }
}