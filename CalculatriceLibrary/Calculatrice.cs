using System.Data;
using System.Reflection.Emit;
using System.Reflection.Metadata;

namespace CalculatriceLibrary
{
    public class Calculatrice
    {
        public string Opérations { get; private set; }
        public double Résultat {  get; private set; }

        private Dictionary<Opération, string> dictionary;
        private bool _opérateur= false;
        private bool _unique_0 = true;



        public Calculatrice()
        {
            dictionary = new Dictionary<Opération, string>
            {
                { Opération.ADDITIONNER, "+"},
                { Opération.SOUSTRAIRE, "-"},
                { Opération.MULTIPLIER, "*"},
                { Opération.DIVISER, "/"}
            };
            Opérations = "0";
        }

        public bool AddDigit(int digit)
        {
            if (digit < 0 || digit > 9)
            {
                throw new ArgumentOutOfRangeException($"Calculatrice.AddDigit : Le paramètre {digit} doit être compris entre 0 et 9");
            }
            else if (digit == 0)
            {
                if (_opérateur)
                {
                    Opérations += digit;
                    _unique_0 = true;
                }
                else if (_unique_0)
                {
                    return false;
                }
                else
                {

                    Opérations += digit;
                }
            }
            else
            {
                if (_unique_0)
                {
                   Opérations= Opérations.Remove(Opérations.Length - 1);
                }
                Opérations += digit;
                _unique_0 = false;
            }
            _opérateur = false;

            DataTable dt = new DataTable();
            string? result =dt.Compute(Opérations, null).ToString();
            Résultat =
                double.Parse(result);

            return true;
    
        }

        public void Reset()
        {
            Opérations = "0";
            Résultat = 0;
            _opérateur = false;
            _unique_0 = true;
        }

        public void AddOpérateur(Opération opération)
        {
            _unique_0 = false;
            if (_opérateur)
            {
                Opérations = Opérations.Remove(Opérations.Length - 1);

            }
            Opérations += dictionary[opération];
            _opérateur = true;
            
        }

        public void currentCalcul()
        {
            Opérations = Résultat.ToString();
            Opérations= Opérations.Replace(",", ".");
            if (Résultat==0)
            {
                _unique_0 = true;
            }
        }


        
    }

    public enum Opération
    {
        ADDITIONNER,
        SOUSTRAIRE,
        MULTIPLIER,
        DIVISER
    }
}
