using Microsoft.Extensions.DependencyInjection;

namespace Midterm
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new MainPage();
        }

       
    }
}