using KockasFuzet.Controllers;
using KockasFuzet.Models;
using KockasFuzet.Views;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace KockasFuzet
{
    internal class Program
    {
        public static void Main()
        {
            Console.Clear();
            MySqlConnection conn = new MySqlConnection();
            conn.ConnectionString = "server=localhost;user=root;password=;database=kockasfuzet;";

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Szolgaltato> szolgaltatok = new SzolgaltatoController().GetSzolgaltatoList();
            List<Szolgaltatas> szolgaltatasok = new SzolgaltatasController().GetSzolgaltatasList();


            Console.WriteLine("----------Kockás füzet---------");
            Console.WriteLine();
            Console.WriteLine("1: Számlák");
            Console.WriteLine("2: Szolgáltatók");
            Console.WriteLine("3: Szolgáltatások");
            Console.WriteLine("999: Kilépés");
            Console.WriteLine();

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Szamlak();
                    break;
                case "2":
                    Szolgaltatok();
                    break;
                case "3":
                    Szolgaltatasok();
                    break;
                case "999":
                    Environment.Exit(0);
                    break;
                case "696713":
                    Lorem();
                    break;
            }

            #region yis
            //List<Szolgaltato> szolgaltatok = new List<Szolgaltato>()
            //{
            //    new Szolgaltato("abc", "Abc Kft.", "1234 Budapest, Fő utca 1."),
            //    new Szolgaltato("xyz", "Xyz Zrt.", "5678 Budapest, Kossuth Lajos utca 2."),
            //    new Szolgaltato("def", "Def Bt.", "9101 Budapest, Petőfi Sándor utca 3.")
            //};
            #endregion

        }
        public static void Szamlak()
        {
            Console.Clear();
            List<Szamla> szamlak = new SzamlaController().GetSzamlaList();
            new SzamlaView().ShowSzamlaList(szamlak);
            Console.WriteLine();


            Console.WriteLine();
            Console.WriteLine("1: Új Számla");
            Console.WriteLine("2: Számla Módosítása");
            Console.WriteLine("3: Számla Törlése");
            Console.WriteLine("4: Számla By Id");
            Console.WriteLine("999: Kilépés");
            Console.WriteLine();

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    new SzamlaController().NewSzamla();
                    break;
                case "2":
                    new SzamlaController().UpdateSzamla();
                    break;
                case "3":
                    new SzamlaController().DeleteSzamla();
                    break;
                case "4":
                    Console.WriteLine("Adja meg a keresett számla Id-jét: ");
                    int id = int.Parse(Console.ReadLine());
                    new SzamlaView().ShowSzamla(new SzamlaController().GetSzamlaById(id));
                    break;
                case "999":
                    Main();
                    break;
                case "696713":
                    Lorem();
                    break;

            }
        }

        public static void Szolgaltatok()
        {
            Console.Clear();
            List<Szolgaltato> szolgaltatok = new SzolgaltatoController().GetSzolgaltatoList();
            new SzolgaltatoView().ShowSzolgaltatoList(szolgaltatok);
            Console.WriteLine();

            Console.WriteLine();
            Console.WriteLine("1: Új Szolgáltató");
            Console.WriteLine("2: Szolgáltató Módosítása");
            Console.WriteLine("3: Szolgáltató Törlése");
            Console.WriteLine("999: Kilépés");
            Console.WriteLine();

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    SzolgaltatoController.NewSzolgaltato();
                    break;
                case "2":
                    SzolgaltatoController.UpdateSzolgaltato();
                    break;
                case "3":
                    SzolgaltatoController.DeleteSzolgaltato();
                    break;
                case "999":
                    Main();
                    break;
                case "696713":
                    Lorem();
                    break;

            }
        }

        public static void Szolgaltatasok()
        {
            Console.Clear();
            List<Szolgaltatas> szolgaltatasok = new SzolgaltatasController().GetSzolgaltatasList();
            new SzolgaltatasView().ShowSzolgaltatasList(szolgaltatasok);
            Console.WriteLine();


            Console.WriteLine();
            Console.WriteLine("1: Új Szolgáltatás");
            Console.WriteLine("2: Szolgáltatás Módosítása");
            Console.WriteLine("3: Szolgáltatás Törlése");
            Console.WriteLine("999: Kilépés");
            Console.WriteLine();

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    SzolgaltatasController.NewSzolgaltatas();
                    break;
                case "2":
                    SzolgaltatasController.UpdateSzolgaltatas();
                    break;
                case "3":
                    SzolgaltatasController.DeleteSzolgaltatas();
                    break;
                case "999":
                    Main();
                    break;
                case "696713":
                    Lorem();
                    break;

            }
        }

        public static void Lorem()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Lorem ipsum dolor sit amet, consectetur adipiscing elit. ");
            Console.WriteLine("Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. ");
            Console.WriteLine("Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. ");
            Console.WriteLine("Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. ");
            Console.WriteLine("Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. ");
            Console.WriteLine("Curabitur pretium tincidunt lacus. Nulla gravida orci a odio. ");
            Console.WriteLine("Nullam varius, turpis et commodo pharetra, est eros bibendum elit, nec luctus magna felis sollicitudin mauris. ");
            Console.WriteLine("Integer in mauris eu nibh euismod gravida. ");
            Console.WriteLine("Duis ac tellus et risus vulputate vehicula. ");
            Console.WriteLine("Donec lobortis risus a elit. ");
            Console.WriteLine("Etiam tempor. Ut ullamcorper, ligula eu tempor congue, eros est euismod turpis, id tincidunt sapien risus a quam. ");
            Console.WriteLine("Maecenas fermentum consequat mi. ");
            Console.WriteLine("Donec fermentum. Pellentesque malesuada nulla a mi. ");
            Console.WriteLine("Duis sapien sem, aliquet nec, commodo eget, consequat quis, neque. ");
            Console.WriteLine("Aliquam faucibus, elit ut dictum aliquet, felis nisl adipiscing sapien, sed malesuada diam lacus eget erat. ");
            Environment.Exit(0);
            //throw new Exception("Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.");
        }
    }
}
