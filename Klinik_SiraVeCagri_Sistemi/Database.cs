using System;
using System.Data.SQLite;
using System.IO;

namespace HastaKayitSistemi
{
    public static class Database
    {
        public static SQLiteConnection Baglan()
        {
            string yol = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "hastalar.db"
            );

            return new SQLiteConnection($"Data Source={yol};Version=3;");
        }
    }
}



