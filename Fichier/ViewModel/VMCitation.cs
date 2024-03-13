using Fichier.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fichier.ViewModel
{
    public class VMCitation
    {
        private readonly Citation citation = new Citation();
        public string Auteur
        {
            get
            {
                return citation.Auteur;
            }
            set
            {
                if (citation.Auteur != value) { citation.Auteur = value; }
            }
        }
        public string Texte 
        {
            get 
            { 
                return citation.Texte;
            }
            set
            { 
                if(citation.Texte != value) { citation.Texte = value; }
            }
        }

        public VMCitation() { }

        public VMCitation(Citation quote)
        {
            citation = quote;
        }
    }
}
