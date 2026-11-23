using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Teknik_Servis_Yönetim.Models;
using Teknik_Servis_Yönetim.Data;

namespace Teknik_Servis_Yönetim.Repositories
{
    internal  class CalisanRepository
    {

        public  Calisan IdyeGoreCalisanGetir(int calisanId)
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM calisanlar WHERE id = @id";
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", calisanId);
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    var calisan = new Calisan();
                    calisan.Fill(reader);
                    return calisan;
                }
            }
            return null;
        }

        public List<Calisan> TumCalisanlariGetir()
        {
            var calisanlar = new List<Calisan>();
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM calisanlar";
                using var command = new MySqlCommand(sql, connection);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var calisan = new Calisan();
                    calisan.Fill(reader);
                    calisanlar.Add(calisan);
                }
            }
            return calisanlar;
        }
        public void CalisanSil(int calisanId)
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string sql = "DELETE FROM calisanlar WHERE id = @id";
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", calisanId);
                command.ExecuteNonQuery();
            }
        }

        public Calisan? KullaniciAdinaGoreCalisanGetir(string kullaniciAdi)
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM calisanlar WHERE kullanici_adi = @kullanici_adi";
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@kullanici_adi", kullaniciAdi);
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    var calisan = new Calisan();
                    calisan.Fill(reader);
                    return calisan;
                }
            }
            return null;
        }

        public void SifreGuncelle(int calisanId, string sifre)
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string sql = "UPDATE calisanlar SET sifre = @sifre WHERE id = @id";
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@sifre", sifre);
                command.Parameters.AddWithValue("@id", calisanId);
                command.ExecuteNonQuery();
            }
        }

        public int CalisanEkle(Calisan c)
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string sql = @"INSERT INTO calisanlar
                    (ad, soyad, kullanici_adi, sifre, yetki, email, telefon, tc, maas, cinsiyet, d_tarihi, baslama_tarihi, foto, adres)
                    VALUES
                    (@ad, @soyad, @kullanici_adi, @sifre, @yetki, @email, @telefon, @tc, @maas, @cinsiyet, @d_tarihi, @baslama_tarihi, @foto, @adres);
                    SELECT LAST_INSERT_ID();";
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@ad", c.Ad);
                command.Parameters.AddWithValue("@soyad", c.Soyad);
                command.Parameters.AddWithValue("@kullanici_adi", c.KullaniciAdi);
                command.Parameters.AddWithValue("@sifre", c.Sifre);
                command.Parameters.AddWithValue("@yetki", c.Yetki);
                command.Parameters.AddWithValue("@email", c.Email);
                command.Parameters.AddWithValue("@telefon", c.Telefon);
                command.Parameters.AddWithValue("@tc", c.Tc);
                command.Parameters.AddWithValue("@maas", c.Maas);
                command.Parameters.AddWithValue("@cinsiyet", c.Cinsiyet);
                command.Parameters.AddWithValue("@d_tarihi", c.DTarihi.Date);
                command.Parameters.AddWithValue("@baslama_tarihi", c.BaslamaTarihi.Date);
                command.Parameters.AddWithValue("@foto", (object?)c.Foto ?? DBNull.Value);
                command.Parameters.AddWithValue("@adres", (object?)c.Adres ?? DBNull.Value);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        /// <summary>
        /// Çalışanı günceller. Şifre boşsa mevcut şifre değiştirilmez.
        /// </summary>
        public void CalisanGuncelle(Calisan c)
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string sifreSql = string.IsNullOrEmpty(c.Sifre) ? "" : ", sifre = @sifre";
                string sql = $@"UPDATE calisanlar SET
                    ad = @ad, soyad = @soyad, kullanici_adi = @kullanici_adi, yetki = @yetki,
                    email = @email, telefon = @telefon, tc = @tc, maas = @maas, cinsiyet = @cinsiyet,
                    d_tarihi = @d_tarihi, baslama_tarihi = @baslama_tarihi, foto = @foto, adres = @adres
                    {sifreSql}
                    WHERE id = @id";
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", c.Id);
                command.Parameters.AddWithValue("@ad", c.Ad);
                command.Parameters.AddWithValue("@soyad", c.Soyad);
                command.Parameters.AddWithValue("@kullanici_adi", c.KullaniciAdi);
                if (sifreSql.Length > 0)
                    command.Parameters.AddWithValue("@sifre", c.Sifre);
                command.Parameters.AddWithValue("@yetki", c.Yetki);
                command.Parameters.AddWithValue("@email", c.Email);
                command.Parameters.AddWithValue("@telefon", c.Telefon);
                command.Parameters.AddWithValue("@tc", c.Tc);
                command.Parameters.AddWithValue("@maas", c.Maas);
                command.Parameters.AddWithValue("@cinsiyet", c.Cinsiyet);
                command.Parameters.AddWithValue("@d_tarihi", c.DTarihi.Date);
                command.Parameters.AddWithValue("@baslama_tarihi", c.BaslamaTarihi.Date);
                command.Parameters.AddWithValue("@foto", (object?)c.Foto ?? DBNull.Value);
                command.Parameters.AddWithValue("@adres", (object?)c.Adres ?? DBNull.Value);
                command.ExecuteNonQuery();
            }
        }

        // haricId: düzenleme sırasında çalışanın kendi kaydı "zaten kayıtlı" sayılmasın diye yok sayılır (ekleme için 0)
        public bool TCVarmi(string tc, int haricId = 0)
        {
            return AlanVarMi("tc", tc, haricId);
        }

        public bool EmailVarMi(string email, int haricId = 0)
        {
            return AlanVarMi("email", email, haricId);
        }

        public bool KullaniciAdiVarMi(string kullaniciAdi, int haricId = 0)
        {
            return AlanVarMi("kullanici_adi", kullaniciAdi, haricId);
        }

        // Telefonlar farklı biçimlerde saklanmış olabilir (05551234567, (555) 123-4567),
        // bu yüzden sadece rakamların son 10 hanesi karşılaştırılır.
        public bool TelefonVarMi(string telefon, int haricId = 0)
        {
            string aranan = SonOnHane(telefon);
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string sql = "SELECT telefon FROM calisanlar WHERE id <> @id";
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", haricId);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    if (SonOnHane(reader.GetString(0)) == aranan)
                        return true;
                }
            }
            return false;
        }

        private static string SonOnHane(string telefon)
        {
            string rakamlar = new string((telefon ?? "").Where(ch => ch >= '0' && ch <= '9').ToArray());
            return rakamlar.Length > 10 ? rakamlar.Substring(rakamlar.Length - 10) : rakamlar;
        }

        // Alan adı kullanıcıdan gelmez, sadece yukarıdaki sabit metotlardan verilir
        private bool AlanVarMi(string alan, string deger, int haricId)
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string sql = $"SELECT COUNT(*) FROM calisanlar WHERE {alan} = @deger AND id <> @id";
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@deger", deger);
                command.Parameters.AddWithValue("@id", haricId);
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

    }
}
