using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Teknik_Servis_Yönetim.Models;
using Teknik_Servis_Yönetim.Repositories;
using Teknik_Servis_Yönetim.Services;

namespace Teknik_Servis_Yönetim.UserControls
{
    public partial class UcCalisanDuzenle : UserControl
    {
        public int SecilenCalisanId;
        private string secilenFotoYolu = "";
        private readonly CalisanService _calisanService = new CalisanService();

        public UcCalisanDuzenle()
        {
            InitializeComponent();
        }

        private void UcCalisanDuzenle_Load(object sender, EventArgs e)
        {
            // Yetki ComboBox listesi
            cmb_calisan_yetki.Items.Clear();
            cmb_calisan_yetki.Items.AddRange(new object[] { "Teknisyen", "Sekreter", "Yönetici" });

            // Calışanlar üzerinde yapıalcak sql işlemlerini yapan sınıfı çağırdık
            var calisanRepo = new CalisanRepository();
            // Seçilen çalışan id'sine göre çalışan bilgilerini getirdik
            var DuzenlenecekCalisan = calisanRepo.IdyeGoreCalisanGetir(SecilenCalisanId);
            if (DuzenlenecekCalisan == null)
            {
                MessageBox.Show("Çalışan bulunamadı.");
                return;
            }

            txt_calisan_adi.Text = DuzenlenecekCalisan.Ad;
            txt_calisan_soyadi.Text = DuzenlenecekCalisan.Soyad;
            radio_calisan_cinsiyet_erkek.Checked = DuzenlenecekCalisan.Cinsiyet == "Erkek";
            radio_calisan_cinsiyet_kadin.Checked = DuzenlenecekCalisan.Cinsiyet == "Kadın";
            txt_calisan_tc.Text = DuzenlenecekCalisan.Tc;
            DateTimePickerDegeriAta(dtp_calisan_d_tarihi, DuzenlenecekCalisan.DTarihi);

            // Eski kayıtlarda telefon 05551234567 biçiminde olabilir; maske 10 hane beklediği için baştaki 0 atılır
            string telefon = new string(DuzenlenecekCalisan.Telefon.Where(char.IsDigit).ToArray());
            if (telefon.Length == 11 && telefon[0] == '0')
                telefon = telefon.Substring(1);
            mtxt_calisan_gsm.Text = telefon;
            txt_calisan_email.Text = DuzenlenecekCalisan.Email;
            txt_calisan_adres.Text = DuzenlenecekCalisan.Adres;

            txt_calisan_kullanici_adi.Text = DuzenlenecekCalisan.KullaniciAdi;
            cmb_calisan_yetki.SelectedItem = DuzenlenecekCalisan.Yetki;
            nud_calisan_maas.Value = Math.Min(DuzenlenecekCalisan.Maas, nud_calisan_maas.Maximum);
            DateTimePickerDegeriAta(dtp_calisan_baslama_tarihi, DuzenlenecekCalisan.BaslamaTarihi);

            if (!string.IsNullOrEmpty(DuzenlenecekCalisan.Foto))
            {
                secilenFotoYolu = DuzenlenecekCalisan.Foto;
                pcb_calisan_foto.ImageLocation = secilenFotoYolu;
            }
        }

        // DateTimePicker'ın Min/Max aralığı dışında kalan değerler hata vereceğinden değer aralığa çekilir
        private static void DateTimePickerDegeriAta(DateTimePicker dtp, DateTime deger)
        {
            if (deger < dtp.MinDate) deger = dtp.MinDate;
            if (deger > dtp.MaxDate) deger = dtp.MaxDate;
            dtp.Value = deger;
        }

        private void btn_calisan_foto_ekle_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog1.Title = "Çalışan Fotoğrafı Seç";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                secilenFotoYolu = openFileDialog1.FileName;
                pcb_calisan_foto.ImageLocation = secilenFotoYolu;
            }
        }

        private void btn_calisan_guncelle_Click(object sender, EventArgs e)
        {
            // Şifre kutusu boşsa mevcut şifre değişmez
            var hatalar = _calisanService.CalisanGuncelle(FormdanCalisanOlustur());
            if (hatalar.Count > 0)
            {
                MessageBox.Show(string.Join(Environment.NewLine, hatalar), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Çalışan başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Güncelleme sonrası çalışan listesine dönülür
            (this.FindForm() as form_baslangic)?.sayfa_yukle(new UcCalisanListesi());
        }

        private Calisan FormdanCalisanOlustur()
        {
            string cinsiyet = radio_calisan_cinsiyet_erkek.Checked ? "Erkek"
                            : radio_calisan_cinsiyet_kadin.Checked ? "Kadın"
                            : "";

            return new Calisan
            {
                Id = SecilenCalisanId,
                Ad = txt_calisan_adi.Text.Trim(),
                Soyad = txt_calisan_soyadi.Text.Trim(),
                Cinsiyet = cinsiyet,
                DTarihi = dtp_calisan_d_tarihi.Value.Date,
                Tc = txt_calisan_tc.Text.Trim(),
                Foto = string.IsNullOrEmpty(secilenFotoYolu) ? null : secilenFotoYolu,
                Telefon = mtxt_calisan_gsm.Text,
                Email = txt_calisan_email.Text.Trim(),
                KullaniciAdi = txt_calisan_kullanici_adi.Text.Trim(),
                Sifre = txt_calisan_sifre.Text,
                Adres = txt_calisan_adres.Text.Trim(),
                Yetki = cmb_calisan_yetki.SelectedItem?.ToString() ?? "",
                Maas = nud_calisan_maas.Value,
                BaslamaTarihi = dtp_calisan_baslama_tarihi.Value.Date
            };
        }
    }
}
