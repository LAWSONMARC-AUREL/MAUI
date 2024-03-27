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
            /*
             base.OnAppearing();
            this.IsBusy = true;
            int? count = await Task<int?>.Run(() =>
            {
                return (Application.Current as App)?.Citations.Count;
            });
           
            LblCount.Text = count is null ? "???" : count.ToString() + " citations";
            BtnDisplay.IsEnabled = true;
            BtnDisplay.Text = "Afficher les citations";
            this.IsBusy = false;
            */
            initCitations.Init(this);
        }


        private async void BtnDisplay_ClickedAsync(object sender, EventArgs e)
        {
            
            await this.Navigation.PushAsync(new ListePage());
        }

        public async void DisplayListePage()
        {
            await this.Navigation.PushAsync(new ListePage());
        }



    }

}
