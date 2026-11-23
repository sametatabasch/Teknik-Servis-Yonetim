using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Teknik_Servis_Yönetim.Models;
using Teknik_Servis_Yönetim.Repositories;

namespace Teknik_Servis_Yönetim.Validators
{
    internal static class CalisanValidator
    {
        public const int MinYas = 18;
        public const int MaxYas = 65;

        private static readonly string[] GecerliYetkiler = { "Sekreter", "Teknisyen", "Yönetici" };
        private static readonly string[] GecerliCinsiyetler = { "Erkek", "Kadın" };
        private static readonly string[] GecerliFotoUzantilari = { ".jpg", ".jpeg", ".png", ".bmp" };

        // Harf, boşluk, tire ve kesme işareti (Türkçe karakterler dahil)
        private static readonly Regex IsimRegex = new(@"^[\p{L}]+([ '\-][\p{L}]+)*$", RegexOptions.Compiled);

        /// <summary>
        /// Çalışan bilgilerini doğrular. Hata yoksa boş liste döner.
        /// </summary>
        public static List<string> Dogrula(Calisan c)
        {
            var hatalar = new List<string>();

            IsimDogrula(hatalar, c.Ad, "Ad");
            IsimDogrula(hatalar, c.Soyad, "Soyad");
            CinsiyetDogrula(hatalar, c.Cinsiyet);
            DogumTarihiDogrula(hatalar, c.DTarihi);
            TcDogrula(hatalar, c.Tc);
            TelefonDogrula(hatalar, c.Telefon);
            EmailDogrula(hatalar, c.Email);
            AdresDogrula(hatalar, c.Adres);
            YetkiDogrula(hatalar, c.Yetki);
            MaasDogrula(hatalar, c.Maas);
            BaslamaTarihiDogrula(hatalar, c.BaslamaTarihi, c.DTarihi);
            FotoDogrula(hatalar, c.Foto);

            return hatalar;
        }

        private static void IsimDogrula(List<string> hatalar, string? deger, string alan)
        {
            deger = deger?.Trim() ?? "";
            if (deger.Length == 0)
                hatalar.Add($"{alan} boş olamaz.");
            else if (deger.Length < 2 || deger.Length > 50)
                hatalar.Add($"{alan} 2 ile 50 karakter arasında olmalıdır.");
            else if (!IsimRegex.IsMatch(deger))
                hatalar.Add($"{alan} yalnızca harf içermelidir.");
        }

        private static void CinsiyetDogrula(List<string> hatalar, string? cinsiyet)
        {
            if (!GecerliCinsiyetler.Contains(cinsiyet))
                hatalar.Add("Lütfen bir cinsiyet seçiniz.");
        }

        private static void DogumTarihiDogrula(List<string> hatalar, DateTime dogumTarihi)
        {
            var bugun = DateTime.Today;
            if (dogumTarihi == DateTime.MinValue)
            {
                hatalar.Add("Doğum tarihi seçiniz.");
                return;
            }
            if (dogumTarihi.Date > bugun.AddYears(-MinYas))
                hatalar.Add($"Çalışan en az {MinYas} yaşında olmalıdır.");
            else if (dogumTarihi.Date < bugun.AddYears(-MaxYas))
                hatalar.Add($"Çalışan en fazla {MaxYas} yaşında olmalıdır.");
        }

        private static void TcDogrula(List<string> hatalar, string? tc)
        {
            tc = tc?.Trim() ?? "";
            if (tc.Length == 0)
            {
                hatalar.Add("T.C. kimlik numarası boş olamaz.");
                return;
            }
            if (tc.Length != 11 || !tc.All(RakamMi))
            {
                hatalar.Add("T.C. kimlik numarası 11 haneli rakamlardan oluşmalıdır.");
                return;
            }

            // T.C. kimlik numarası algoritması
            int[] d = tc.Select(ch => ch - '0').ToArray();
            int tekler = d[0] + d[2] + d[4] + d[6] + d[8];
            int ciftler = d[1] + d[3] + d[5] + d[7];
            int onuncu = (((tekler * 7) - ciftler) % 10 + 10) % 10;
            int onbirinci = d.Take(10).Sum() % 10;

            if (d[0] == 0 || d[9] != onuncu || d[10] != onbirinci)
                hatalar.Add("T.C. kimlik numarası geçersiz.");

            if (CalisanRepository.TCVarmi(tc))
                hatalar.Add("Bu T.C. kimlik numarası zaten kayıtlı.");
        }

        private static void TelefonDogrula(List<string> hatalar, string? telefon)
        {
            // Maskeli metindeki ( ) - ve boşlukları yok sayıp sadece rakamları sayıyoruz
            string rakamlar = new string((telefon ?? "").Where(RakamMi).ToArray());
            if (rakamlar.Length == 0)
                hatalar.Add("Cep telefonu boş olamaz.");
            else if (rakamlar.Length != 10)
                hatalar.Add("Cep telefonu 10 haneli olmalıdır.");
            else if (rakamlar[0] != '5')
                hatalar.Add("Cep telefonu 5 ile başlamalıdır.");
        }

        private static void EmailDogrula(List<string> hatalar, string? email)
        {
            email = email?.Trim() ?? "";
            if (email.Length == 0)
            {
                hatalar.Add("E-posta boş olamaz.");
                return;
            }
            if (email.Length > 100)
            {
                hatalar.Add("E-posta en fazla 100 karakter olabilir.");
                return;
            }

            bool gecerli;
            try
            {
                var adres = new MailAddress(email);
                // MailAddress "Ad <x@y.com>" gibi biçimleri de kabul eder; yalnızca düz adresi kabul ediyoruz
                gecerli = adres.Address == email && adres.Host.Contains('.');
            }
            catch (FormatException)
            {
                gecerli = false;
            }

            if (!gecerli)
                hatalar.Add("E-posta adresi geçerli değil.");
        }

        private static void AdresDogrula(List<string> hatalar, string? adres)
        {
            if (adres != null && adres.Trim().Length > 255)
                hatalar.Add("Adres en fazla 255 karakter olabilir.");
        }

        private static void YetkiDogrula(List<string> hatalar, string? yetki)
        {
            if (!GecerliYetkiler.Contains(yetki))
                hatalar.Add("Lütfen geçerli bir yetki seçiniz.");
        }

        private static void MaasDogrula(List<string> hatalar, decimal maas)
        {
            // Veritabanı: DECIMAL(10,2)
            if (maas <= 0)
                hatalar.Add("Maaş sıfırdan büyük olmalıdır.");
            else if (maas > 99999999.99m)
                hatalar.Add("Maaş çok büyük.");
            else if (decimal.Round(maas, 2) != maas)
                hatalar.Add("Maaş en fazla 2 ondalık basamak içerebilir.");
        }

        private static void BaslamaTarihiDogrula(List<string> hatalar, DateTime baslama, DateTime dogum)
        {
            if (baslama == DateTime.MinValue)
            {
                hatalar.Add("Başlama tarihi seçiniz.");
                return;
            }
            if (baslama.Date > DateTime.Today)
                hatalar.Add("Başlama tarihi gelecekte olamaz.");
            if (dogum != DateTime.MinValue && baslama.Date < dogum.Date.AddYears(MinYas))
                hatalar.Add($"Başlama tarihi, doğum tarihinden en az {MinYas} yıl sonra olmalıdır.");
        }

        private static void FotoDogrula(List<string> hatalar, string? foto)
        {
            if (string.IsNullOrWhiteSpace(foto))
                return; // Fotoğraf isteğe bağlı

            if (foto.Length > 255)
                hatalar.Add("Fotoğraf yolu en fazla 255 karakter olabilir.");
            else if (!GecerliFotoUzantilari.Contains(Path.GetExtension(foto).ToLowerInvariant()))
                hatalar.Add("Fotoğraf .jpg, .jpeg, .png veya .bmp olmalıdır.");
        }

        private static bool RakamMi(char ch) => ch >= '0' && ch <= '9';
    }
}
