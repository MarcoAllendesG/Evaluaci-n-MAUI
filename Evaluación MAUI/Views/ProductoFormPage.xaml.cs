using Evaluación_MAUI.ViewModels;

namespace Evaluación_MAUI.Views
{
    public partial class ProductoFormPage : ContentPage
    {
        private readonly ProductoFormViewModel _viewModel;

        public ProductoFormPage(ProductoFormViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.InitializeCommand.ExecuteAsync(null);
        }
    }
}