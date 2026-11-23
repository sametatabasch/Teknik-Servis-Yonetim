using System;
using System.Security.Cryptography;

namespace Teknik_Servis_Yönetim.Security
{
    /// <summary>
    /// Şifreleri PBKDF2-SHA256 ile hashler. Saklanan biçim: pbkdf2$&lt;tuz (base64)&gt;$&lt;hash (base64)&gt; (76 karakter)
    /// </summary>
    internal static class SifreYardimcisi
    {
        private const string Onek = "pbkdf2$";
        private const int TuzBayt = 16;
        private const int HashBayt = 32;
        private const int Iterasyon = 100000;

        public static string Hashle(string sifre)
        {
            byte[] tuz = new byte[TuzBayt];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(tuz);

            byte[] hash = HashHesapla(sifre, tuz);
            return Onek + Convert.ToBase64String(tuz) + "$" + Convert.ToBase64String(hash);
        }

        public static bool HashliMi(string? saklanan)
        {
            return saklanan != null && saklanan.StartsWith(Onek, StringComparison.Ordinal);
        }

        /// <summary>
        /// Girilen şifreyi saklanan değerle karşılaştırır.
        /// Henüz hashlenmemiş (eski, düz metin) kayıtlar da kabul edilir; çağıran taraf başarılı girişten sonra hashleyip kaydetmelidir.
        /// </summary>
        public static bool Dogrula(string girilen, string saklanan)
        {
            if (!HashliMi(saklanan))
                return girilen == saklanan;

            string[] parcalar = saklanan.Split('$');
            if (parcalar.Length != 3)
                return false;

            try
            {
                byte[] tuz = Convert.FromBase64String(parcalar[1]);
                byte[] beklenen = Convert.FromBase64String(parcalar[2]);
                byte[] hesaplanan = HashHesapla(girilen, tuz, beklenen.Length);
                return SabitSureliEsitMi(beklenen, hesaplanan);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] HashHesapla(string sifre, byte[] tuz, int uzunluk = HashBayt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(sifre, tuz, Iterasyon, HashAlgorithmName.SHA256))
                return pbkdf2.GetBytes(uzunluk);
        }

        // Zamanlama farkından bilgi sızmaması için tüm baytlar karşılaştırılır
        private static bool SabitSureliEsitMi(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int fark = 0;
            for (int i = 0; i < a.Length; i++)
                fark |= a[i] ^ b[i];
            return fark == 0;
        }
    }
}
