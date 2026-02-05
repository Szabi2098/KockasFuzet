using KockasFuzet.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KockasFuzet.Views;

namespace KockasFuzet.Controllers
{
    internal class SzamlaController
    {
        public List<Szamla> GetSzamlaList()
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=kockasfuzet;");
            conn.Open();
            string comd = "SELECT * FROM szamla;";
            MySqlCommand cmd = new MySqlCommand(comd, conn);
            List<Szamla> szamlak = new List<Szamla>();
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    szamlak.Add(new Szamla()
                    {
                        Id = reader.GetInt32("id"),
                        SzolgaltatasAzon = reader.GetInt32("szolgaltatasazon"),
                        SzolgaltatasRovid = reader.GetString("szolgaltatasrovid"),
                        Tol = reader.GetDateTime("tol"),
                        Ig = reader.GetDateTime("ig"),
                        Osszeg = reader.GetInt32("osszeg"),
                        Hataridio = reader.GetDateTime("Hatarido"),
                        Befizetve = reader.GetDateTime("Befizetve"),
                        Megjegyzes = reader.GetString("megjegyzes")
                    });
                }

                conn.Close();
                return szamlak;
            }
        }

        public Szamla GetSzamlaById(int id)
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=kockasfuzet;");

            conn.Open();

            string selectSql = @"SELECT szolgaltatasazon,szolgaltatasrovid,tol,ig,osszeg,hatarido,befizetve,megjegyzes FROM szamla WHERE id = @Id";

            MySqlCommand selectCmd = new MySqlCommand(selectSql, conn);
            selectCmd.Parameters.AddWithValue("@Id", id);

            MySqlDataReader reader = selectCmd.ExecuteReader();

            reader.Read();
            int szolgaltatasAzon = reader.GetInt32("szolgaltatasazon");
            string szolgaltatasRovid = reader.GetString("szolgaltatasrovid");
            DateTime Tol = reader.GetDateTime("tol");
            DateTime Ig = reader.GetDateTime("ig");
            int Osszeg = reader.GetInt32("osszeg");
            DateTime Hatarido = reader.GetDateTime("hatarido");
            DateTime Befizetve = reader.GetDateTime("befizetve");
            string Megjegyzes = reader.GetString("megjegyzes");

            

            Szamla eredmeny = new Szamla
            {
                Id = id,
                SzolgaltatasAzon = reader.GetInt32("szolgaltatasazon"),
                SzolgaltatasRovid = reader.GetString("szolgaltatasrovid"),
                Tol = reader.GetDateTime("tol"),
                Ig = reader.GetDateTime("ig"),
                Osszeg = reader.GetInt32("osszeg"),
                Hataridio = reader.GetDateTime("hatarido"),
                Befizetve = reader.GetDateTime("befizetve"),
                Megjegyzes = reader.GetString("megjegyzes")
            };
            reader.Close();
            return eredmeny;

        }

        public void NewSzamla()
        {
            Console.Clear();
            List<Szamla> szamlak = new SzamlaController().GetSzamlaList();
            new SzamlaView().ShowSzamlaList(szamlak);
            Console.WriteLine();

            List<Szolgaltatas> szolgaltatasok = new SzolgaltatasController().GetSzolgaltatasList();
            List<Szolgaltato> szolgaltatok = new SzolgaltatoController().GetSzolgaltatoList();

            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=kockasfuzet;");

            //Bekérések
            new SzolgaltatasView().ShowSzolgaltatasList(szolgaltatasok);
            Console.WriteLine("Szoláltatás azonosító (táblázatból válasszon):");
            string szolgaltatasazon = Console.ReadLine();

            foreach (var szolgaltato in szolgaltatok)
            {
                Console.Write($"{szolgaltato.RovidNev} ");
            }
            Console.WriteLine("\nSzolgáltató rövid neve (felsorolásból válasszon):");
            string szolgaltatasrovid = Console.ReadLine();

            string tol;
            while (true)
            {
                Console.WriteLine("Tól (éééé-hh-nn):");
                tol = Console.ReadLine();
                try
                {
                    DateTime.Parse(tol);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Érvénytelen formátum! A helyes formátum: ÉÉÉÉ-HH-NN");
                }
            }

            string ig;
            while (true)
            {
                Console.WriteLine("Ig (éééé-hh-nn):");
                ig = Console.ReadLine();
                try
                {
                    DateTime.Parse(ig);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Érvénytelen formátum! A helyes formátum: ÉÉÉÉ-HH-NN");
                }
            }

            string osszeg;
            while (true)
            {
                Console.WriteLine("Összeg:");
                osszeg = Console.ReadLine();
                try
                {
                    int.Parse(osszeg);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ide számot kell írni! ");
                }
            }

            string hataridio;
            while (true)
            {
                Console.WriteLine("Határidő (éééé-hh-nn):");
                hataridio = Console.ReadLine();
                try
                {
                    DateTime.Parse(hataridio);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Érvénytelen formátum! A helyes formátum: ÉÉÉÉ-HH-NN");
                }
            }

            string befizetve;
            while (true)
            {
                Console.WriteLine("Befizetve (éééé-hh-nn):");
                befizetve = Console.ReadLine();
                try
                {
                    DateTime.Parse(befizetve);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Érvénytelen formátum! A helyes formátum: ÉÉÉÉ-HH-NN");
                }
            }

            Console.WriteLine("");
            string megjegyzes = Console.ReadLine();

            //Beillesztés
            conn.Open();
            string insertSql = "INSERT INTO szamla VALUES (@Id,@SzolgaltatasAzon,@SzolgaltatasRovid,@Tol,@Ig,@Osszeg,@Hatarido,@Befizetve,@Megjegyzes)";
            MySqlCommand insertcmd = new MySqlCommand(insertSql, conn);
            insertcmd.Parameters.AddWithValue("@Id", null);
            insertcmd.Parameters.AddWithValue("@SzolgaltatasAzon", szolgaltatasazon);
            insertcmd.Parameters.AddWithValue("@SzolgaltatasRovid", szolgaltatasrovid);
            insertcmd.Parameters.AddWithValue("@Tol", tol);
            insertcmd.Parameters.AddWithValue("@Ig", ig);
            insertcmd.Parameters.AddWithValue("@Osszeg", osszeg);
            insertcmd.Parameters.AddWithValue("@Hatarido", hataridio);
            insertcmd.Parameters.AddWithValue("@Befizetve", befizetve);
            insertcmd.Parameters.AddWithValue("@Megjegyzes", megjegyzes);


            int sorok = insertcmd.ExecuteNonQuery();
            string valasz = sorok > 0 ? "Sikeres" : "Sikertelen";
            Console.WriteLine(valasz);

            Program.Main();

        }

        public void UpdateSzamla()
        {
            Console.Clear();
            List<Szamla> szamlak = new SzamlaController().GetSzamlaList();
            new SzamlaView().ShowSzamlaList(szamlak);
            Console.WriteLine();

            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=kockasfuzet;");

            conn.Open();

            Console.WriteLine("\nAdd meg a módosítandó számla ID-ját:");
            int id = int.Parse(Console.ReadLine());

            // Aktuális adatok lekérése
            string selectSql = @"SELECT szolgaltatasazon,szolgaltatasrovid,tol,ig,osszeg,hatarido,befizetve,megjegyzes FROM szamla WHERE id = @Id";

            MySqlCommand selectCmd = new MySqlCommand(selectSql, conn);
            selectCmd.Parameters.AddWithValue("@Id", id);

            MySqlDataReader reader = selectCmd.ExecuteReader();

            if (!reader.Read())
            {
                Console.WriteLine("Nincs ilyen számla!");
                reader.Close();
                conn.Close();
                return;
            }

            int currAzon = reader.GetInt32("szolgaltatasazon");
            string currRovid = reader.GetString("szolgaltatasrovid");
            DateTime currTol = reader.GetDateTime("tol");
            DateTime currIg = reader.GetDateTime("ig");
            int currOsszeg = reader.GetInt32("osszeg");
            DateTime currHatarido = reader.GetDateTime("hatarido");
            DateTime currBefizetve = reader.GetDateTime("befizetve");
            string currMegjegyzes = reader.GetString("megjegyzes");

            reader.Close();

            // Új értékek bekérése
            Console.WriteLine($"Új szolgáltatás azonosító ({currAzon}):");
            string szolgaltatasazonInp = Console.ReadLine();
            int szolgaltatasazon = string.IsNullOrWhiteSpace(szolgaltatasazonInp) ? currAzon : int.Parse(szolgaltatasazonInp);

            Console.WriteLine($"Új szolgáltatás rövid név ({currRovid}):");
            string szolgaltatasrovid = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(szolgaltatasrovid))
                szolgaltatasrovid = currRovid;

            Console.WriteLine($"Új időszak kezdete ({currTol:yyyy-MM-dd}):");
            string tolInput = Console.ReadLine();
            DateTime tol = string.IsNullOrWhiteSpace(tolInput) ? currTol : DateTime.Parse(tolInput);

            Console.WriteLine($"Új időszak vége ({currIg:yyyy-MM-dd}):");
            string igInput = Console.ReadLine();
            DateTime ig = string.IsNullOrWhiteSpace(igInput) ? currIg : DateTime.Parse(igInput);

            Console.WriteLine($"Új összeg ({currOsszeg}):");
            string osszegInput = Console.ReadLine();
            int osszeg = string.IsNullOrWhiteSpace(osszegInput) ? currOsszeg : int.Parse(osszegInput);

            Console.WriteLine($"Új határidő ({currHatarido:yyyy-MM-dd}):");
            string hataridoInput = Console.ReadLine();
            DateTime hataridio = string.IsNullOrWhiteSpace(hataridoInput) ? currHatarido : DateTime.Parse(hataridoInput);

            Console.WriteLine($"Befizetve? ({currBefizetve:yyyy-MM-dd}):");
            string befInput = Console.ReadLine();
            DateTime befizetve = string.IsNullOrWhiteSpace(befInput) ? currBefizetve : DateTime.Parse(befInput);

            Console.WriteLine($"Megjegyzés ({currMegjegyzes}):");
            string megjegyzes = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(megjegyzes))
                megjegyzes = currMegjegyzes;

            // UPDATE
            string updateSql = @"UPDATE szamla SET szolgaltatasazon = @SzolgaltatasAzon,szolgaltatasrovid = @SzolgaltatasRovid,tol = @Tol,ig = @Ig,osszeg = @Osszeg,hatarido = @Hatarido,befizetve = @Befizetve,megjegyzes = @MegjegyzesWHERE id = @Id";

            MySqlCommand updateCmd = new MySqlCommand(updateSql, conn);
            updateCmd.Parameters.AddWithValue("@Id", id);
            updateCmd.Parameters.AddWithValue("@SzolgaltatasAzon", szolgaltatasazon);
            updateCmd.Parameters.AddWithValue("@SzolgaltatasRovid", szolgaltatasrovid);
            updateCmd.Parameters.AddWithValue("@Tol", tol);
            updateCmd.Parameters.AddWithValue("@Ig", ig);
            updateCmd.Parameters.AddWithValue("@Osszeg", osszeg);
            updateCmd.Parameters.AddWithValue("@Hatarido", hataridio);
            updateCmd.Parameters.AddWithValue("@Befizetve", befizetve);
            updateCmd.Parameters.AddWithValue("@Megjegyzes", megjegyzes);

            int sorok = updateCmd.ExecuteNonQuery();

            Console.WriteLine(sorok > 0 ? "Sikeres módosítás" : "Sikertelen módosítás");

            conn.Close();

            Program.Main();
        }

        public void DeleteSzamla()
        {
            Console.Clear();
            List<Szamla> szamlak = new SzamlaController().GetSzamlaList();
            new SzamlaView().ShowSzamlaList(szamlak);
            Console.WriteLine();

            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=kockasfuzet;");

            Console.WriteLine("Add meg a számla ID-jét, amit törölni szeretnél:");
            string id = Console.ReadLine();

            conn.Open();
            string deleteSql = "DELETE FROM szamla WHERE Id=@Id";
            MySqlCommand deletecmd = new MySqlCommand(deleteSql, conn);
            deletecmd.Parameters.AddWithValue("@Id", id);

            int sorok = deletecmd.ExecuteNonQuery();
            string valasz = sorok > 0 ? "Sikeres törlés" : "Sikertelen törlés";
            Console.WriteLine(valasz);

            Program.Main();
        }
    }
}
