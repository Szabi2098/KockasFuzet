using KockasFuzet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KockasFuzet.Views
{
    internal class SzolgaltatasView
    {

        public void ShowSzolgaltatas(Szolgaltatas szolgaltatas)
        {
            Console.WriteLine($"Id: {szolgaltatas.Id}");
            Console.WriteLine($"Név: {szolgaltatas.Nev}");
            Console.WriteLine();
        }

        public void ShowSzolgaltatasList(List<Szolgaltatas> szolgaltatasok)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("┌──────────┬───────────────────────────────┐");
            Console.WriteLine("│    Id    │               Név             │");
            Console.WriteLine("├──────────┼───────────────────────────────┤");

            bool first = true;
            foreach (var szolgaltatas in szolgaltatasok)
            {
                if (!first)
                {
                    Console.WriteLine("├──────────┼───────────────────────────────┤");
                }

                Console.WriteLine($"│ {szolgaltatas.Id,-8} │ {szolgaltatas.Nev,-29} │");
                first = false;
            }

            Console.WriteLine("└──────────┴───────────────────────────────┘");


        }
    }
}
