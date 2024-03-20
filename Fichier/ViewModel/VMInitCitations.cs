using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fichier.ViewModel
{
    public class VMInitCitations
    {
        private MainPage? mainPage = null;
        private IList<VMCitation>? liste= null;
        public string Count { get; }
        public string ButtonText { get; }

    }
}
