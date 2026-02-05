using KockasFuzet.Controllers;
using KockasFuzet.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KockasFuzet.Views
{
    internal class SzolgaltatasController
    {
        public List<Szolgaltatas> GetSzolgaltatasList()
        {
            MySqlConnection conn = new MySqlConnection();
            conn.ConnectionString = "server=localhost;user=root;password=;database=kockasfuzet;";
            conn.Open();
            string comd = "SELECT * FROM szolgaltatas;";
            MySqlCommand cmd = new MySqlCommand(comd, conn);
            List<Szolgaltatas> szolgaltatasok = new List<Szolgaltatas>();
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    szolgaltatasok.Add(new Szolgaltatas()
                    {
                        Id = reader.GetInt32("id"),
                        Nev = reader.GetString("nev")
                    });
                }
                conn.Close();
                return szolgaltatasok;
            }
        }

        public static void NewSzolgaltatas()
        {
            Console.Clear();
            List<Szolgaltatas> szolgaltatasok = new SzolgaltatasController().GetSzolgaltatasList();
            new SzolgaltatasView().ShowSzolgaltatasList(szolgaltatasok);
            Console.WriteLine();

            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=kockasfuzet;");

            Console.WriteLine("Név:");
            string nev = Console.ReadLine();

            conn.Open();
            string insertSql = "INSERT INTO szolgaltatas VALUES (@Id,@Nev)";
            MySqlCommand insertcmd = new MySqlCommand(insertSql, conn);
            insertcmd.Parameters.AddWithValue("@Id", null);
            insertcmd.Parameters.AddWithValue("@Nev", nev);

            int sorok = insertcmd.ExecuteNonQuery();
            string valasz = sorok > 0 ? "Sikeres" : "Sikertelen";
            Console.WriteLine(valasz);

            Program.Main();

        }

        public static void UpdateSzolgaltatas()
        {

            Console.Clear();
            List<Szolgaltatas> szolgaltatasok = new SzolgaltatasController().GetSzolgaltatasList();
            new SzolgaltatasView().ShowSzolgaltatasList(szolgaltatasok);
            Console.WriteLine();

            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=kockasfuzet;");

            string id;
            while (true)
            {
                Console.WriteLine("Add meg a szolgáltatás Id-jét, amit módosítani szeretnél:");
                id = Console.ReadLine();
                try
                {
                    int.Parse(id);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ide számot kell írni! ");
                }
            }


            conn.Open();

            string selectSql = "SELECT 'Nev' FROM szolgaltatas WHERE Id = @Id";
            MySqlCommand selectCmd = new MySqlCommand(selectSql, conn);
            selectCmd.Parameters.AddWithValue("@Id", id);

            MySqlDataReader reader = selectCmd.ExecuteReader();

            if (!reader.Read())
            {
                Console.WriteLine("Nincs ilyen szolgáltatás!");
                reader.Close();
                conn.Close();
                return;
            }

            string currentNev = reader.GetString("nev");

            reader.Close();

            Console.WriteLine($"Új név:");
            string nev = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nev))
                nev = currentNev;

            string updateSql = @"UPDATE szolgaltatas SET nev = @Nev WHERE Id = @Id";

            MySqlCommand updatecmd = new MySqlCommand(updateSql, conn);
            updatecmd.Parameters.AddWithValue("@Id", id);
            updatecmd.Parameters.AddWithValue("@Nev", nev);


            int sorok = updatecmd.ExecuteNonQuery();

            Console.WriteLine(sorok > 0 ? "Sikeres módosítás" : "Sikertelen módosítás");

            conn.Close();

            Program.Main();


        }

        public static void DeleteSzolgaltatas()
        {
            Console.Clear();
            List<Szolgaltatas> szolgaltatasok = new SzolgaltatasController().GetSzolgaltatasList();
            new SzolgaltatasView().ShowSzolgaltatasList(szolgaltatasok);
            Console.WriteLine();

            MySqlConnection conn = new MySqlConnection();
            conn.ConnectionString = "server=localhost;user=root;password=;database=kockasfuzet; ";

            string id;
            while (true)
            {
                Console.WriteLine("Add meg a szolgáltatás Id-jét, amit módosítani szeretnél:");
                id = Console.ReadLine();
                try
                {
                    int.Parse(id);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ide számot kell írni! ");
                }
            }

            conn.Open();
            string deleteSql = "DELETE FROM szolgaltatas WHERE Id=@Id";
            MySqlCommand deletecmd = new MySqlCommand(deleteSql, conn);
            deletecmd.Parameters.AddWithValue("@Id", id);

            int sorok = deletecmd.ExecuteNonQuery();
            string valasz = sorok > 0 ? "Sikeres törlés" : "Sikertelen törlés";
            Console.WriteLine(valasz);

            Program.Main();
        }
    }
}
