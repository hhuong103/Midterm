using Midterm.ViewModels;

namespace Midterm
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is ClassroomEquipmentViewModel vm)
                await vm.InitializeAsync();
        }

    }
}
