using System.Collections.ObjectModel;

namespace Tp1
{
    public partial class App : Application

    {
        public static ObservableCollection<string>? NumérosAppelés { get; set; }
        public const string NUMEROS_TELEPHONE = ""; 
        public App()
        {
            InitializeComponent();

            NumérosAppelés = new ObservableCollection<string>();

            MainPage = new AppShell();
        }
        
        protected override void OnStart()
        {
            if(Preferences.ContainsKey(NUMEROS_TELEPHONE))
            {
                string numero_appeles_string = String.Join(';', NumérosAppelés);
                numero_appeles_string = Preferences.Get(NUMEROS_TELEPHONE, string.Empty);
                string[] historique_num= numero_appeles_string.Split(';');

                foreach(string num_called in  historique_num)
                {
                    NumérosAppelés.Add(num_called);
                }

            }
        }

        protected override void OnSleep()
        {
            string numero_appeles_string = String.Join(';', NumérosAppelés);
            Preferences.Set(NUMEROS_TELEPHONE, numero_appeles_string);



        }

    }
}
