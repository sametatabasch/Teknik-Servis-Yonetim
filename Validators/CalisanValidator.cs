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

        private static readonly CalisanRepository Repo = new CalisanRepository();

        private static readonly Regex KullaniciAdiRegex = new(@"^[A-Za-z0-9._]+$", RegexOptions.Compiled);

        // Harf, boşluk, tire ve kesme işareti (Türkçe karakterler dahil)
        private static readonly Regex IsimRegex = new(@"^[\p{L}]+([ '\-][\p{L}]+)*$", RegexOptions.Compiled);

        /// <summary>
        /// Çalışan bilgilerini doğrular. Hata yoksa boş liste döner.
        /// T.C., e-posta, telefon ve kullanıcı adının başka çalışanda kayıtlı olup olmadığına da bakar
        /// (c.Id doluysa, yani düzenlemede, çalışanın kendi kaydı yok sayılır).
        /// </summary>
        /// <param name="sifreZorunlu">Eklemede true; düzenlemede şifre boşsa mevcut şifre korunacağı için false.</param>
        public static List<string> Dogrula(Calisan c, bool sifreZorunlu = true)
        {
            var hatalar = new List<string>();

            IsimDogrula(hatalar, c.Ad, "Ad");
            IsimDogrula(hatalar, c.Soyad, "Soyad");
            CinsiyetDogrula(hatalar, c.Cinsiyet);
            DogumTarihiDogrula(hatalar, c.DTarihi);
            TcDogrula(hatalar, c.Tc, c.Id);
            TelefonDogrula(hatalar, c.Telefon, c.Id);
            EmailDogrula(hatalar, c.Email, c.Id);
            KullaniciAdiDogrula(hatalar, c.KullaniciAdi, c.Id);
            SifreDogrula(hatalar, c.Sifre, sifreZorunlu);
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

        private static void TcDogrula(List<string> hatalar, string? tc, int id)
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
            else if (Repo.TCVarmi(tc, id))
                hatalar.Add("Bu T.C. kimlik numarası başka bir çalışanda kayıtlı.");
        }

        private static void TelefonDogrula(List<string> hatalar, string? telefon, int id)
        {
            // Maskeli metindeki ( ) - ve boşlukları yok sayıp sadece rakamları sayıyoruz
            string rakamlar = new string((telefon ?? "").Where(RakamMi).ToArray());
            if (rakamlar.Length == 0)
                hatalar.Add("Cep telefonu boş olamaz.");
            else if (rakamlar.Length != 10)
                hatalar.Add("Cep telefonu 10 haneli olmalıdır.");
            else if (rakamlar[0] != '5')
                hatalar.Add("Cep telefonu 5 ile başlamalıdır.");
            else if (Repo.TelefonVarMi(rakamlar, id))
                hatalar.Add("Bu cep telefonu başka bir çalışanda kayıtlı.");
        }

        private static void EmailDogrula(List<string> hatalar, string? email, int id)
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
            else if (Repo.EmailVarMi(email, id))
                hatalar.Add("Bu e-posta adresi başka bir çalışanda kayıtlı.");
        }

        private static void KullaniciAdiDogrula(List<string> hatalar, string? kullaniciAdi, int id)
        {
            kullaniciAdi = kullaniciAdi?.Trim() ?? "";
            if (kullaniciAdi.Length == 0)
                hatalar.Add("Kullanıcı adı boş olamaz.");
            else if (kullaniciAdi.Length < 3 || kullaniciAdi.Length > 50)
                hatalar.Add("Kullanıcı adı 3 ile 50 karakter arasında olmalıdır.");
            else if (!KullaniciAdiRegex.IsMatch(kullaniciAdi))
                hatalar.Add("Kullanıcı adı yalnızca harf, rakam, nokta ve alt çizgi içerebilir.");
            else if (Repo.KullaniciAdiVarMi(kullaniciAdi, id))
                hatalar.Add("Bu kullanıcı adı başka bir çalışanda kayıtlı.");
        }

        private static void SifreDogrula(List<string> hatalar, string? sifre, bool zorunlu)
        {
            if (string.IsNullOrEmpty(sifre))
            {
                if (zorunlu)
                    hatalar.Add("Şifre boş olamaz.");
                return;
            }
            if (sifre.Length < 6 || sifre.Length > 100)
                hatalar.Add("Şifre 6 ile 100 karakter arasında olmalıdır.");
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
