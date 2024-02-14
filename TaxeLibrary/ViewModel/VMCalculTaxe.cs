using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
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
        public string PrixAffiché 
        { 
            get 
            {
                return String.Format(CultureInfo.CurrentCulture,"{0:C}", _cTaxe.PrixTTC);
               //  return _cTaxe.PrixTTC.ToString("c", CultureInfo.CurrentCulture);
            }
        }
        public string PrixEntré
        {
            get
            {
                if (EntréeTTC)
                {
                    return _cTaxe.PrixTTC == 0.0 ? "" : Math.Round(_cTaxe.PrixTTC, 2).ToString();
                }
                return _cTaxe.PrixHT == 0.0 ? "" : Math.Round(_cTaxe.PrixHT, 2).ToString();
            }
            set
            {
                double price;
                if(double.TryParse(value, out price))
                {
                    if (EntréeTTC)
                    {
                        _cTaxe.PrixTTC= price;
                    }
                    else
                    {
                        _cTaxe.PrixHT= price;
                    }
                }
                else
                {
                    if (EntréeTTC)
                    {
                        _cTaxe.PrixHT = 0.0;
                    }
                    else
                    {
                        _cTaxe.PrixTTC = 0.0;
                    }
                }
               

            }
        }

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

        public string Taxe 
        { get 
            {
                return String.Format(CultureInfo.CurrentCulture, "{0:C}", _cTaxe.Taxe);

            }
        }


    }
}
