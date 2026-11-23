using System;
using System.Windows.Forms;
using Teknik_Servis_Yönetim.Models;
using Teknik_Servis_Yönetim.Repositories;
using Teknik_Servis_Yönetim.Security;
namespace Teknik_Servis_Yönetim
{
    public partial class form_giris : Form
    {
        public form_giris()
        {
            InitializeComponent();
        }

        private void btn_giris_Click(object sender, EventArgs e)
        {
            var kullaniciAdi = txt_kullanici_adi.Text;
            var parola = txt_parola.Text;

            var calisanRepo = new CalisanRepository();
            var kullanici = calisanRepo.KullaniciAdinaGoreCalisanGetir(kullaniciAdi);

            if (kullanici != null && SifreYardimcisi.Dogrula(parola, kullanici.Sifre))
            {
                // Eski (düz metin) şifreler ilk başarılı girişte hashlenir
                if (!SifreYardimcisi.HashliMi(kullanici.Sifre))
                {
                    kullanici.Sifre = SifreYardimcisi.Hashle(parola);
                    calisanRepo.SifreGuncelle(kullanici.Id, kullanici.Sifre);
                }

                // Kullanıcı bulundu, giriş başarılı
                Oturum.GirisYap(kullanici);

                MessageBox.Show(Oturum.AktifKullnici?.KarsilamaMesaji, Oturum.AktifKullnici?.Yetki);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                // Kullanıcı bulunamadı veya şifre yanlış, giriş başarısız
                MessageBox.Show("Kullanıcı adı veya parola hatalı");
                this.DialogResult = DialogResult.No;
            }
        }

        private void btn_vacgec_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
