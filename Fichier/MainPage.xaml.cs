using Fichier.ViewModel;

namespace Fichier
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            IList<VMCitation>? liste = (Application.Current as App)?.Citations;
            LblCount.Text = (liste is null ? "???" : liste.Count.ToString()) + " citations";
            BtnDisplay.Text = "Afficher les citations";
            BtnDisplay.IsEnabled = true;
        }

        private async void BtnDisplay_ClickedAsync(object sender, EventArgs e)
        {
            await this.Navigation.PushAsync(new ListePage());
        }



    }

}
