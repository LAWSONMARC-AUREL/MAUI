using System.Collections.ObjectModel;

namespace Tp1
{
    public partial class App : Application

    {
        public static ObservableCollection<string> NumérosAppelés { get; set; }
        public App()
        {
            InitializeComponent();

            NumérosAppelés = new ObservableCollection<string>();

            MainPage = new AppShell();
        }
    }
}
