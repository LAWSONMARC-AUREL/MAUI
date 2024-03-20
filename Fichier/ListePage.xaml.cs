using Fichier.Model;

namespace Fichier;

public partial class ListePage : ContentPage
{
	public ListePage()
	{
		InitializeComponent();
		LstCitations.ItemsSource = new ListCitations().Citations;
	}
}