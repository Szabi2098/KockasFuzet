using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KockasFuzet.Models
{
    internal class Szolgaltatas
    {
        private int id;
        private string nev;

        public Szolgaltatas() { }

        public Szolgaltatas(int id, string nev)
        {
            this.Id = id;
            this.Nev = nev;
        }

        public int Id { get { return id; } set { id = value; } }
        public string Nev { get { return nev; } set { nev = value; } }
    }
}
