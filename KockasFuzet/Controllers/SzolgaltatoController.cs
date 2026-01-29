using KockasFuzet.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KockasFuzet;

namespace KockasFuzet.Controllers
{
    internal class SzolgaltatoController
    {
        public List<Szolgaltato> GetSzolgaltatoList()
        {
            MySqlConnection conn = new MySqlConnection();
            conn.ConnectionString = "server=localhost;user=root;password=;database=kockasfuzet;";
            conn.Open();
            string comd = "SELECT * FROM szolgaltato;";
            MySqlCommand cmd = new MySqlCommand(comd, conn);
            List<Szolgaltato> szolgaltatok = new List<Szolgaltato>();
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    szolgaltatok.Add(new Szolgaltato()
                    {
                        RovidNev = reader.GetString("rovidnev"),
                        Nev = reader.GetString("nev"),
                        Ugyfelszolgalat = reader.GetString("ugyfelszolgalat")
                    });
                }
                conn.Close();
                return szolgaltatok;
            }

        }

        public void NewSzolgaltato()
        {
            MySqlConnection conn = new MySqlConnection();
            conn.ConnectionString = "server=localhost;user=root;password=;database=kockasfuzet;";

            Console.WriteLine("Rövid név:");
            string rovidnev = Console.ReadLine();
            Console.WriteLine("Név:");
            string nev = Console.ReadLine();
            Console.WriteLine("Ügyfélszolgálat:");
            string ugyfelsz = Console.ReadLine();

            conn.Open();
            string insertSql = "INSERT INTO szolgaltaok VALUES (@RovidNev,@Nev,@Ugyfelszolgalat)";
            MySqlCommand insertcmd = new MySqlCommand(insertSql, conn);
            insertcmd.Parameters.AddWithValue("@RovidNev", rovidnev);
            insertcmd.Parameters.AddWithValue("@Nev", nev);
            insertcmd.Parameters.AddWithValue("@Ugyfelszolgalat", ugyfelsz);

            int sorok = insertcmd.ExecuteNonQuery();
            string valasz = sorok > 0 ? "Sikeres" : "Sikertelen";
            Console.WriteLine(valasz);

            Program.Main();

        }

        public void UpdateSzolgaltato()
        {
            //MySqlConnection conn = new MySqlConnection();
            //conn.ConnectionString = "server=localhost;user=root;password=;database=kockasfuzet;";

            //Console.WriteLine("Add meg a szolgáltató rövid nevét, akit módosítani szeretnél:");
            //string rovidnev = Console.ReadLine();

            //Console.WriteLine("Új Rövid név: ");
            //string ujrovidnev = Console.ReadLine();

            //Console.WriteLine("Új név: ");
            //string nev = Console.ReadLine();

            //Console.WriteLine("Új ügyfélszolgálat: ");
            //string ugyfelsz = Console.ReadLine();

            //conn.Open();
            //string updateSql = "UPDATE szolgaltato SET rovidnev= nev=@Nev, ugyfelszolgalat=@Ugyfelszolgalat WHERE rovidnev=@RovidNev";
            //MySqlCommand updatecmd = new MySqlCommand(updateSql, conn);

            //updatecmd.Parameters.AddWithValue("@RovidNev", rovidnev);
            //updatecmd.Parameters.AddWithValue("@UjRovidNev", ujrovidnev);
            //updatecmd.Parameters.AddWithValue("@Nev", nev);
            //updatecmd.Parameters.AddWithValue("@Ugyfelszolgalat", ugyfelsz);

            //int sorok = updatecmd.ExecuteNonQuery();

            //string valasz = sorok > 0 ? "Sikeres módosítás" : "Sikertelen módosítás";
            //Console.WriteLine(valasz);

            //Program.Main();



            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=kockasfuzet;");

            Console.WriteLine("Add meg a szolgáltató rövid nevét, akit módosítani szeretnél:");
            string rovidnev = Console.ReadLine();

            conn.Open();

            string selectSql = "SELECT rovidnev, nev, ugyfelszolgalat FROM szolgaltato WHERE rovidnev = @RovidNev";
            MySqlCommand selectCmd = new MySqlCommand(selectSql, conn);
            selectCmd.Parameters.AddWithValue("@RovidNev", rovidnev);

            MySqlDataReader reader = selectCmd.ExecuteReader();

            if (!reader.Read())
            {
                Console.WriteLine("Nincs ilyen szolgáltató!");
                reader.Close();
                conn.Close();
                return;
            }

            string currentRovidNev = reader.GetString("rovidnev");
            string currentNev = reader.GetString("nev");
            string currentUgyfelsz = reader.GetString("ugyfelszolgalat");

            reader.Close();

            Console.WriteLine($"Új rövid név:");
            string ujrovidnev = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ujrovidnev))
                ujrovidnev = currentRovidNev;

            Console.WriteLine($"Új név:");
            string nev = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nev))
                nev = currentNev;

            Console.WriteLine($"Új ügyfélszolgálat:");
            string ugyfelsz = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ugyfelsz))
                ugyfelsz = currentUgyfelsz;

            string updateSql = @"UPDATE szolgaltato SET rovidnev = @UjRovidNev, nev = @Nev, ugyfelszolgalat = @Ugyfelszolgalat WHERE rovidnev = @RovidNev";

            MySqlCommand updatecmd = new MySqlCommand(updateSql, conn);
            updatecmd.Parameters.AddWithValue("@RovidNev", rovidnev);
            updatecmd.Parameters.AddWithValue("@UjRovidNev", ujrovidnev);
            updatecmd.Parameters.AddWithValue("@Nev", nev);
            updatecmd.Parameters.AddWithValue("@Ugyfelszolgalat", ugyfelsz);

            int sorok = updatecmd.ExecuteNonQuery();

            Console.WriteLine(sorok > 0 ? "Sikeres módosítás" : "Sikertelen módosítás");

            conn.Close();

            Program.Main();


        }

        public void DeleteSzolgaltato()
        {
            MySqlConnection conn = new MySqlConnection();
            conn.ConnectionString = "server=localhost;user=root;password=;database=kockasfuzet; ";

            Console.WriteLine("Add meg a szolgáltató rövid nevét, akit törölni szeretnél:");
            string rovidnev = Console.ReadLine();

            conn.Open();
            string deleteSql = "DELETE FROM szolgaltato WHERE rovidnev=@RovidNev";
            MySqlCommand deletecmd = new MySqlCommand(deleteSql, conn);
            deletecmd.Parameters.AddWithValue("@RovidNev", rovidnev);

            int sorok = deletecmd.ExecuteNonQuery();
            string valasz = sorok > 0 ? "Sikeres törlés" : "Sikertelen törlés";
            Console.WriteLine(valasz);

            Program.Main();
        }
    }
}
