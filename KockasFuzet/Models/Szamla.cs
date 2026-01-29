using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace KockasFuzet.Models
{
    internal class Szamla
    {
        private int id;
        private int szolgaltatasAzon;
        private string szolgaltatasRovid;
        private DateTime tol;
        private DateTime ig;
        private int osszeg;
        private DateTime hataridio;
        private DateTime befizetve;
        private string megjegyzes;

        public Szamla() { }

        public Szamla(int id, int szolgaltatasAzon, string szolgaltatasRovid, DateTime tol, DateTime ig, int osszeg, DateTime hataridio, DateTime befizetve, string megjegyzes)
        {
            this.Id = id;
            this.SzolgaltatasAzon = szolgaltatasAzon;
            this.SzolgaltatasRovid = szolgaltatasRovid;
            this.Tol = tol;
            this.Ig = ig;
            this.Osszeg = osszeg;
            this.Hataridio = hataridio;
            this.Befizetve = befizetve;
            this.Megjegyzes = megjegyzes;
        }

        public int Id { get { return id; } set { id = value; } }
        public int SzolgaltatasAzon { get { return szolgaltatasAzon; } set { szolgaltatasAzon = value; } }
        public string SzolgaltatasRovid { get => szolgaltatasRovid; set { szolgaltatasRovid = value; } }
        public DateTime Tol { get { return tol; } set { tol = value; } }
        public DateTime Ig { get { return ig; } set { ig = value; } }
        public int Osszeg { get { return osszeg; } set { osszeg = value; } }
        public DateTime Hataridio { get { return hataridio; } set { hataridio = value; } }
        public DateTime Befizetve { get { return befizetve; } set { befizetve = value; } }
        public string Megjegyzes { get { return megjegyzes; } set { megjegyzes = value; } }
    }
}
