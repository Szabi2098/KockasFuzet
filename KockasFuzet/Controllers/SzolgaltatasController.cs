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
    }
}
