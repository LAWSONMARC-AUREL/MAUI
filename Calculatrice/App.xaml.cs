[assembly: ExportFont("digital-7.ttf" , Alias ="digit")]
namespace Calculatrice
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
