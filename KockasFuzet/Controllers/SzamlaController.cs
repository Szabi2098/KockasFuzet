using KockasFuzet.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KockasFuzet.Controllers
{
    internal class SzamlaController
    {
        public List<Szamla> GetSzamlaList()
        {
            MySqlConnection conn = new MySqlConnection();
            conn.ConnectionString = "server=localhost;user=root;password=;database=kockasfuzet;";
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
    }
}
