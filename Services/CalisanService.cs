using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;
using Teknik_Servis_Yönetim.Models;
using Teknik_Servis_Yönetim.Repositories;
using Teknik_Servis_Yönetim.Security;
using Teknik_Servis_Yönetim.Validators;

namespace Teknik_Servis_Yönetim.Services
{
    /// <summary>
    /// Çalışan işlemlerinin iş kuralları: temizleme, doğrulama ve kayıt akışı.
    /// Metotlar hata mesajlarının listesini döner; liste boşsa işlem başarılıdır.
    /// </summary>
    internal class CalisanService
    {
        private readonly CalisanRepository _repo = new CalisanRepository();

        public List<string> CalisanEkle(Calisan calisan)
        {
            Temizle(calisan);
            calisan.Id = 0;

            var hatalar = CalisanValidator.Dogrula(calisan, sifreZorunlu: true);
            if (hatalar.Count > 0)
                return hatalar;

            // Şifre doğrulandıktan sonra, kayda gitmeden hemen önce hashlenir
            calisan.Sifre = SifreYardimcisi.Hashle(calisan.Sifre);

            try
            {
                _repo.CalisanEkle(calisan);
            }
            catch (MySqlException ex)
            {
                hatalar.Add("Çalışan kaydedilemedi: " + ex.Message);
            }
            return hatalar;
        }

        /// <summary>
        /// Çalışanı günceller. calisan.Sifre boşsa mevcut şifre korunur.
        /// </summary>
        public List<string> CalisanGuncelle(Calisan calisan)
        {
            Temizle(calisan);

            var hatalar = CalisanValidator.Dogrula(calisan, sifreZorunlu: false);
            if (hatalar.Count > 0)
                return hatalar;

            // Boş şifre "değiştirme" demektir (repository şifreyi güncellemez)
            if (calisan.Sifre.Length > 0)
                calisan.Sifre = SifreYardimcisi.Hashle(calisan.Sifre);

            try
            {
                _repo.CalisanGuncelle(calisan);
            }
            catch (MySqlException ex)
            {
                hatalar.Add("Çalışan güncellenemedi: " + ex.Message);
            }
            return hatalar;
        }

        // Kayda gitmeden önce metinleri düzenler; telefon (555) 123-4567 biçiminde saklanır
        private static void Temizle(Calisan c)
        {
            c.Ad = c.Ad.Trim();
            c.Soyad = c.Soyad.Trim();
            c.KullaniciAdi = c.KullaniciAdi.Trim();
            c.Email = c.Email.Trim();
            c.Tc = c.Tc.Trim();
            c.Adres = string.IsNullOrWhiteSpace(c.Adres) ? null : c.Adres.Trim();
            c.Foto = string.IsNullOrWhiteSpace(c.Foto) ? null : c.Foto;

            string rakamlar = new string(c.Telefon.Where(ch => ch >= '0' && ch <= '9').ToArray());
            if (rakamlar.Length == 11 && rakamlar[0] == '0')
                rakamlar = rakamlar.Substring(1);
            c.Telefon = rakamlar.Length == 10
                ? $"({rakamlar.Substring(0, 3)}) {rakamlar.Substring(3, 3)}-{rakamlar.Substring(6)}"
                : c.Telefon;
        }
    }
}
