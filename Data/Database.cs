using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using System.Configuration;

namespace Teknik_Servis_Yönetim.Data
{
    internal static class Database
    {
        /**
         * Veri tabanı bağlantısı için bir MySqlConnection nesnesi döndüren statik bir yöntemdir. Bu yöntem, veri tabanına bağlanmak için gerekli olan bağlantı metnini kullanır ve bir MySqlConnection nesnesi oluşturur.
         * Bu nesne, veri tabanı işlemleri yapmak için kullanılabilir.
         */
        public static MySqlConnection GetConnection()
        {

            string server = ConfigurationManager.AppSettings["DbServer"];
            string port = ConfigurationManager.AppSettings["DbPort"];
            string dbName = ConfigurationManager.AppSettings["DbName"];
            string user = ConfigurationManager.AppSettings["DbUser"];
            string password = ConfigurationManager.AppSettings["DbPassword"];

            string baglantiCumlesi = $"Server={server};Port={port};Database={dbName};Uid={user};Pwd={password};";

            return new MySqlConnection(baglantiCumlesi);
        }
    }
}
