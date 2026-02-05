using KockasFuzet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KockasFuzet.Views
{
    internal class SzamlaView
    {
        public void ShowSzamla(Szamla szamla)
        {
            Console.WriteLine($"Id: {szamla.Id}");
            Console.WriteLine($"Szolgáltatás Azonosító: {szamla.SzolgaltatasAzon}");
            Console.WriteLine($"Szolgáltatás Rövid Név: {szamla.SzolgaltatasRovid}");
            Console.WriteLine($"Tól: {szamla.Tol.ToString("yyyy-MM-dd")}");
            Console.WriteLine($"Ig: {szamla.Ig.ToString("yyyy-MM-dd")}");
            Console.WriteLine($"Összeg: {szamla.Osszeg}");
            Console.WriteLine($"Határidő: {szamla.Hataridio.ToString("yyyy-MM-dd")}");
            Console.WriteLine($"Befizetve: {szamla.Befizetve.ToString("yyyy-MM-dd")}");
            Console.WriteLine($"Megjegyzés: {szamla.Megjegyzes}");
            Console.WriteLine();

            Console.ReadLine();
            Program.Szamlak();
        }

        public void ShowSzamlaList(List<Szamla> szamlak)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("┌────┬─────────────────────────┬─────────────────────┬────────────┬────────────┬──────┬──────────┬──────────┬────────────┐");
            Console.WriteLine("│ Id │    Szolg. Azonosító     │   Szolg. Röv. Név   │    Tól     │     Ig     │Összeg│ Határidő │Befizetve │ Megjegyzés │");
            Console.WriteLine("│    │                         │                     │            │            │      │          │          │            │");
            Console.WriteLine("├────┼─────────────────────────┼─────────────────────┼────────────┼────────────┼──────┼──────────┼──────────┼────────────┤");

            bool first = true;
            foreach (var szamla in szamlak)
            {
                if (!first)
                {
                    Console.WriteLine("├────┼─────────────────────────┼─────────────────────┼────────────┼────────────┼──────┼──────────┼──────────┼────────────┤");
                }

                Console.WriteLine($"│{szamla.Id,-4}│{szamla.SzolgaltatasAzon,-25}│{szamla.SzolgaltatasRovid,-21}│{szamla.Tol.ToString("yyyy-MM-dd"),-12}│{szamla.Ig.ToString("yyyy-MM-dd"),-12}│{szamla.Osszeg,-6}│{szamla.Hataridio.ToString("yyyy-MM-dd"),-10}│{szamla.Befizetve.ToString("yyyy-MM-dd"),-10}│{szamla.Megjegyzes,-12}│");
                first = false;
            }

            Console.WriteLine("└────┴─────────────────────────┴─────────────────────┴────────────┴────────────┴──────┴──────────┴──────────┴────────────┘");


        }
    }
}
