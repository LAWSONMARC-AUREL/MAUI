using System.Collections.ObjectModel;

namespace Tp1
{
    public partial class App : Application

    {
        public static ObservableCollection<string>? NumérosAppelés { get; set; }
        public const string NUMEROSTELEPHONE = "numerostelephone"; 
        public App()
        {
            InitializeComponent();

            NumérosAppelés = new ObservableCollection<string>();

            MainPage = new AppShell();
        }

        protected override void OnStart()
        {   if(Preferences.ContainsKey(NUMEROSTELEPHONE))
            {
                string numero_appeles_string = Preferences.Get(NUMEROSTELEPHONE, string.Empty);
                string[]  history= numero_appeles_string.Split(';');
                foreach(string str in history)
                {
                    NumérosAppelés.Add(str);
                }


            }

        }

        protected override void OnSleep()
        {
            string numero_appeles_string = String.Join(';', NumérosAppelés);
            Preferences.Set(NUMEROSTELEPHONE, numero_appeles_string);



        }

    }
}
