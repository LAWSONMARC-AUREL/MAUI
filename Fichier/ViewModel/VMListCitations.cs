using Fichier.Model;
using Java.Net;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fichier.ViewModel
{
    public class VMListCitations
    {
        private const string FILENAME= "citations.json";
        private readonly string filenamePath;
        private readonly ListCitations listCitations = new ListCitations();
        private ObservableCollection<VMCitation>? vmList = null;
        public IList<VMCitation > ListCitations 
        {
            get
            {
                if (vmList == null) 
                {
                    vmList = new ObservableCollection<VMCitation>();
                    foreach (Citation quote in listCitations.Citations)
                    {
                        vmList.Add(new VMCitation(quote));
                    }    
                }
                return vmList;
            }

        }

        public VMListCitations(string filenamePath)
        {
            this.filenamePath = Path.Combine(filenamePath, FILENAME);
        }

        public void Save()
        {
            File.WriteAllText(filenamePath,listCitations.SaveToJson());
        }

        public void Load()
        {

        }
    }
}
