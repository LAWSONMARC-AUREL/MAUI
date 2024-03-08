using CalculatriceLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Calc = CalculatriceLibrary.Calculatrice;

namespace Calculatrice.ViewModel
{
    public class VMCalculatrice : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private Calc _calc = new Calc();
        public double Résultat 
        {
            get
            {
                return _calc.Résultat;
            }
        }
        public string Opérations 
        {
            get
            {
                return _calc.Opérations;
            } 
        }

        public ICommand AddDigitCommand { get; set; }
        public ICommand AddOperateurCommand {  get; set; }

        public ICommand ResetCommand { get; set; }
        public ICommand CurrentCommand { get; set; }



        private void NotifyPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }

        private void AddDigit(int digit)
        {
            if(_calc.AddDigit(digit))
            {
                NotifyPropertyChanged(nameof(Opérations));
                NotifyPropertyChanged(nameof(Résultat));
            }
        }

        private void addOperator(string @operator)
        {
            Opération opération=Opération.ADDITIONNER;
            switch (@operator)
            {
                case "+":
                    break;
                case "-":
                    opération=Opération.SOUSTRAIRE; 
                    break;
                case "*":
                    opération = Opération.MULTIPLIER;
                    break;
                case "/":
                    opération = Opération.DIVISER;
                    break;

            }
            _calc.AddOpérateur(opération);
            NotifyPropertyChanged(nameof(Opérations));
        }

        private void reset()
        {
            _calc.Reset();
            NotifyPropertyChanged(nameof(Opérations));
            NotifyPropertyChanged(nameof(Résultat));

        }

        private void current()
        {
            _calc.currentCalcul();
            NotifyPropertyChanged(nameof(Opérations));
            NotifyPropertyChanged(nameof(Résultat));


        }

        public VMCalculatrice()
        {
            AddDigitCommand = new Command<int>(AddDigit);
            AddOperateurCommand = new Command<string>(addOperator);
            ResetCommand = new Command(reset);
            CurrentCommand = new Command(current);
        }


        

    }
    public class ConvertStringToInt : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string str && int.TryParse(str, culture, out int res))
            {
                return res;
            }
            return null;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int res)
            {
                return res.ToString(culture);
            }
            return null;
        }
    }
}
