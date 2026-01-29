using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KockasFuzet.Models
{
    internal class Szolgaltato
    {
        private string rovidNev;
        private string nev;
        private string ugyfelszolgalat;

        public Szolgaltato() { }

        public Szolgaltato(string rovidNev, string nev, string ugyfelszolgalat)
        {
            this.RovidNev = rovidNev;
            this.Nev = nev;
            this.Ugyfelszolgalat = ugyfelszolgalat;
        }

        public string RovidNev { get { return rovidNev; } set { rovidNev = value; } }
        public string Nev { get { return nev; } set { nev = value; } }
        public string Ugyfelszolgalat { get { return ugyfelszolgalat; } set { ugyfelszolgalat = value; } }
    }
}
