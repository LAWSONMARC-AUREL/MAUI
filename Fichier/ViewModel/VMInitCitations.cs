using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Fichier.ViewModel
{
    public class VMInitCitations : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private MainPage? mainPage = null;
        private IList<VMCitation>? liste= null;
        public string Count 
        {
            get
            {
                if (liste == null)
                {
                    return "???";
                }
                return liste.Count().ToString();
            }
        }
        public string ButtonText 
        {
            get
            {
                if (liste == null) 
                {
                return "Chargement des citations en cours…";
                }
                return "Afficher les citations";
            } 
        }

        public ICommand DisplayCommand { get; }
        private void DisplayListePAge()
        {
            if (mainPage != null)
            {
                mainPage.DisplayListePage();
            }
        }

        private bool canDisplayListePage()
        {
            return liste == null;
        }

        private void NotifyPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }

        public VMInitCitations()
        {
            DisplayCommand = new Command(DisplayListePAge,canDisplayListePage);
        }

        public void Init (MainPage mainPage)
        {
            this.mainPage = mainPage;
            Task.Run(() =>
            {
                this.liste = (Application.Current as App).Citations;
                NotifyPropertyChanged(nameof(Count));
                NotifyPropertyChanged(nameof(ButtonText));
                this.mainPage.Dispatcher.Dispatch(() =>
                {
                    (DisplayCommand as Command)?.ChangeCanExecute();
                });
            });
        }

    }
}
