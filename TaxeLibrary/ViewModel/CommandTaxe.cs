using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace TaxeLibrary.ViewModel
{
    public class CommandTaxe : ICommand 
    {
        private VMCalculTaxe _vmCalculTaxe;

        public CommandTaxe(VMCalculTaxe vMCalcul) 
        {
            _vmCalculTaxe = vMCalcul;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public  void Execute(object parameter)
        {
            if( parameter.GetType()==typeof(string) ) 
            {
                double tauxtaxe;
                if(double.TryParse(parameter.ToString(), out tauxtaxe))
                {
                    _vmCalculTaxe.TauxTaxe =tauxtaxe ;
                }
            }
        }


    }
}
