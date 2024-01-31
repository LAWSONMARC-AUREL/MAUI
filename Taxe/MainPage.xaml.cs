using Windows.ApplicationModel.VoiceCommands;

namespace Taxe
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Calculer()
        {
            double tauxTaxe = slTauxTaxe.Value / 100.0;
            double taxe;
            double total;
            double prixHt;
            if (String.IsNullOrEmpty(entPrix.Text) || !double.TryParse(entPrix.Text, out prixHt))
            {
                lblTauxTaxe.Text = "---";
                lblTotal.Text = "---";
            }
            else if(!swTaxeIncluse.IsToggled)
            {
               lblTaxe.Text  =(prixHt * tauxTaxe).ToString();
                lblTotal.Text = (prixHt + prixHt * tauxTaxe).ToString();
            }
            else
            {
                lblTaxe.Text = (prixHt * tauxTaxe / (1 + tauxTaxe)).ToString();
                lblTotal.Text = prixHt.ToString();
            }
           
        }

        private void NewPrice(object sender, EventArgs e)
        {
            Calculer();
        }

        private void NewsliderValue(object sender,EventArgs e)
        {
            lblTauxTaxe.Text= slTauxTaxe.Value.ToString();
            Calculer();
        }

        private void NewToggleValue(object sender,EventArgs e)
        {
            Calculer();
        }

        private void button15(object sender,EventArgs e) 
        {
            slTauxTaxe.Value = 15.0;
        }

        private void button20(object sender,EventArgs e)
        {
            slTauxTaxe.Value = 20.0;
        }



    }

}
