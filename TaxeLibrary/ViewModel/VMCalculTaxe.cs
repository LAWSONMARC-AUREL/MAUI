using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace TaxeLibrary.ViewModel
{
    public class VMCalculTaxe : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private CalculTaxe _cTaxe = new CalculTaxe();
        private bool _entréeTTC;
        public  ICommand SetTauxTaxe { get; }
        public bool EntréeTTC 
        {
            get { return _entréeTTC; }
            set
            {
                if (_entréeTTC != value)
                {   
                    
                    _entréeTTC = value;
                    if (value)
                    {
                        _cTaxe.PrixTTC = _cTaxe.PrixHT;
                    }
                    else
                    {
                        _cTaxe.PrixHT=_cTaxe.PrixTTC;
                    }
                    NotifyPropertyChanged(nameof(PrixAffiché));
                    NotifyPropertyChanged(nameof(Taxe));
                }
            } 
        }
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

                bool modif = false;

                    if (double.TryParse(value, out price))
                    {
                        if (EntréeTTC)
                        {
                            if (price != _cTaxe.PrixTTC)
                            {
                                modif = true;
                                _cTaxe.PrixTTC = price;
                            }
                            
                        }
                        else
                        {   if (price != _cTaxe.PrixHT)
                            {
                                modif = true;
                                _cTaxe.PrixHT = price;
                            }
                           
                        }
                    }
                    else
                    {
                    if (EntréeTTC)
                        {
                        if (_cTaxe.PrixHT != 0)
                        {
                            _cTaxe.PrixHT = 0.0;
                            modif = true;

                        }
                        }
                        else
                        {
                        if (_cTaxe.PrixTTC != 0)
                        {
                            _cTaxe.PrixTTC = 0.0;
                            modif = true;
                        }

                        }
                    }
                    if (modif)
                    {
                        NotifyPropertyChanged(nameof(PrixAffiché));
                        NotifyPropertyChanged(nameof(Taxe));
                        NotifyPropertyChanged(nameof(PrixEntré));
                    }
                    
                
                
               

            }
        }

        public double TauxTaxe 
        { 
            get { 
                return _cTaxe.TauxTaxe * 100;  
            } 
            set {
                if (TauxTaxe != value )
                {
                    double priceTTC=_cTaxe.PrixTTC;
                    _cTaxe.TauxTaxe = value / 100;
                    if(EntréeTTC)
                    {
                        _cTaxe.PrixTTC= priceTTC;
                    }
                    
                    NotifyPropertyChanged(nameof(TauxTaxeAffiché));
                    NotifyPropertyChanged(nameof(PrixAffiché));
                    NotifyPropertyChanged(nameof(Taxe));
                    NotifyPropertyChanged(nameof(TauxTaxe));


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

        public VMCalculTaxe()
        {
            SetTauxTaxe = new CommandTaxe(this);
        }
    }
}
