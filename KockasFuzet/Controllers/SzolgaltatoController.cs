using KockasFuzet.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
