using Fichier.ViewModel;

namespace Fichier
{
    public partial class App : Application
    {
        private readonly VMListCitations vmListe = new VMListCitations();
        public IList<VMCitation> Citations {
            get { return vmListe.ListCitations; }
        }
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new MainPage());
        }

    }
}
