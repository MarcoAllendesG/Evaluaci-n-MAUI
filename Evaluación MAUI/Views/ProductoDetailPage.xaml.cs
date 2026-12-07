using Evaluación_MAUI.ViewModels;

namespace Evaluación_MAUI.Views
{
    public partial class ProductoDetailPage : ContentPage
    {
        private readonly ProductoDetailViewModel _viewModel;

        public ProductoDetailPage(ProductoDetailViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadDetalleCommand.ExecuteAsync(null);
        }
    }
}