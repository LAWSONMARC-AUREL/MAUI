namespace Tp1
{
    public partial class App : Application

    {
        public static List<string> NumérosAppelés { get; set; }
        public App()
        {
            InitializeComponent();

            NumérosAppelés = new List<string>();

            MainPage = new AppShell();
        }
    }
}
