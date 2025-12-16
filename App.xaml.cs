using LibreaXamarinFinal.Data;
using LibreaXamarinFinal.Views;
using Microsoft.Extensions.DependencyInjection;

namespace LibreaXamarinFinal
{
    public partial class App : Application
    {
        public App(MainPage mainPage)
        {

            InitializeComponent();

            MainPage = new NavigationPage(mainPage);
        }
    }
}