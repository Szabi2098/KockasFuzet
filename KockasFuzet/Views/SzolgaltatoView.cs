using KockasFuzet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KockasFuzet.Views
{
    internal class SzolgaltatoView
    {

        public void ShowSzolgaltato(Szolgaltato szolgaltato)
        {
            Console.WriteLine($"Rövid név: {szolgaltato.RovidNev}");
            Console.WriteLine($"Név: {szolgaltato.Nev}");
            Console.WriteLine("Ügyfélszolgálat:");
            Console.WriteLine($"\tCím: {szolgaltato.Ugyfelszolgalat}");
            Console.WriteLine();
        }

        public void ShowSzolgaltatoList(List<Szolgaltato> szolgaltatok)
        {
            //Console.WriteLine("|----------|--------------------------------------------------|----------------------------------------|");
            //Console.WriteLine("| RövidNév |                       Név                        |            Ügyfélszolgálat             |");
            //Console.WriteLine("|          |                                                  |                                        |");
            //Console.WriteLine("|----------|--------------------------------------------------|----------------------------------------|");

            //foreach (var szolgaltato in szolgaltatok)
            //{
            //    Console.WriteLine($"| {szolgaltato.RovidNev,-8} | {szolgaltato.Nev,-48} | {szolgaltato.Ugyfelszolgalat,-38} |");
            //    Console.WriteLine("|----------|--------------------------------------------------|----------------------------------------|");
            //}
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("┌──────────┬──────────────────────────────────────────────────┬──────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ RövidNév │                       Név                        │            Ügyfélszolgálat                                   │");
            Console.WriteLine("│          │                                                  │                  Cím                   |       Telefon       │");
            Console.WriteLine("├──────────┼──────────────────────────────────────────────────┼────────────────────────────────────────┬─────────────────────┤");

            bool first = true;
            foreach (var szolgaltato in szolgaltatok)
            {
                if (!first)
                {
                    Console.WriteLine("├──────────┼──────────────────────────────────────────────────┼────────────────────────────────────────┼─────────────────────┤");
                }

                Console.WriteLine($"│ {szolgaltato.RovidNev,-8} │ {szolgaltato.Nev,-48} │ {szolgaltato.Ugyfelszolgalat,-38} │{" ",-21}│");
                first = false;
            }

            Console.WriteLine("└──────────┴──────────────────────────────────────────────────┴────────────────────────────────────────┴─────────────────────┘");


        }
    }
}
