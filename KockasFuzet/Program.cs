using KockasFuzet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KockasFuzet.Views;
using KockasFuzet.Controllers;
using KockasFuzet.Models;

namespace KockasFuzet
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Szolgaltato> szolgaltatok = new SzolgaltatoController().GetSzolgaltatoList();
            List<Szolgaltatas> szolgaltatasok = new SzolgaltatasController().GetSzolgaltatasList();
            List<Szamla> szamlak = new SzamlaController().GetSzamlaList();

            #region yis
            //List<Szolgaltato> szolgaltatok = new List<Szolgaltato>()
            //{
            //    new Szolgaltato("abc", "Abc Kft.", "1234 Budapest, Fő utca 1."),
            //    new Szolgaltato("xyz", "Xyz Zrt.", "5678 Budapest, Kossuth Lajos utca 2."),
            //    new Szolgaltato("def", "Def Bt.", "9101 Budapest, Petőfi Sándor utca 3.")
            //};
            #endregion
            Console.WriteLine();
            // new SzolgaltatoView().ShowSzolgaltato(szolgaltatok[0]);
            new SzolgaltatoView().ShowSzolgaltatoList(szolgaltatok);
            Console.WriteLine();

            // new SzolgaltatasView().ShowSzolgaltatas(szolgaltatasok[0]);
            new SzolgaltatasView().ShowSzolgaltatasList(szolgaltatasok);
            Console.WriteLine();
            // new SzamlaView().ShowSzamla(szamlak[0]);
            new SzamlaView().ShowSzamlaList(szamlak);

        }
    }
}
