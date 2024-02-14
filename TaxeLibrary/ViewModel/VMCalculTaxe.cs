using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TaxeLibrary.ViewModel
{
    public class VMCalculTaxe : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private CalculTaxe _cTaxe = new CalculTaxe();
        public bool EntréeTTC {  get; set; }

        public double TauxTaxe 
        { 
            get { 
                return _cTaxe.TauxTaxe * 100;  
            } 
            set {
                if (TauxTaxe != value)
                {
                    _cTaxe.TauxTaxe = value / 100;
                    NotifyPropertyChanged(nameof(TauxTaxeAffiché));

                }
                
            }
        }
        public string TauxTaxeAffiché { get { return String.Format("{0:F2} %", TauxTaxe); } }

        private void NotifyPropertyChanged([CallerMemberName] string member = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(member));
        }



    }
}
