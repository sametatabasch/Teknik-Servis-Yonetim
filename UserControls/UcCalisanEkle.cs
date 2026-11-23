
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Teknik_Servis_Yönetim.Models;
using Teknik_Servis_Yönetim.Services;

namespace Teknik_Servis_Yönetim.UserControls
{
    public partial class UcCalisanEkle : UserControl
    {
        private string secilenFotoYolu = "";
        private readonly CalisanService _calisanService = new CalisanService();

        public UcCalisanEkle()
        {
            InitializeComponent();
        }

        private void UcCalisanEkle_Load(object sender, EventArgs e)
        {
            // Günümüzden 65 ve 18 yıl öncesi aralığı
            DateTime minDate = DateTime.Today.AddYears(-65);
            DateTime maxDate = DateTime.Today.AddYears(-18);

            // Load tekrar çağrıldığında (form temizlenirken) eski sınırlar yeni değeri reddetmesin diye önce sınırlar açılır
            dtp_calisan_d_tarihi.MinDate = DateTimePicker.MinimumDateTime;
            dtp_calisan_d_tarihi.MaxDate = DateTimePicker.MaximumDateTime;

            // DateTimePicker varsayılan olarak bugünü tuttuğundan,
            // MaxDate (18 yıl öncesi) atandığında hata vermemesi için önce Value ayarlanır:
            dtp_calisan_d_tarihi.Value = maxDate;
            dtp_calisan_d_tarihi.MinDate = minDate;
            dtp_calisan_d_tarihi.MaxDate = maxDate;

            // Yetki ComboBox listesi
            cmb_calisan_yetki.Items.Clear();
            cmb_calisan_yetki.Items.AddRange(new object[] { "Teknisyen", "Sekreter", "Yönetici" });
            cmb_calisan_yetki.SelectedIndex = 0;

            // Başlama tarihi varsayılan olarak bugün
            dtp_calisan_baslama_tarihi.Value = DateTime.Today;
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

        private void btn_calisan_kaydet_Click(object sender, EventArgs e)
        {
            var hatalar = _calisanService.CalisanEkle(FormdanCalisanOlustur());
            if (hatalar.Count > 0)
            {
                MessageBox.Show(string.Join(Environment.NewLine, hatalar), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Çalışan başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            txt_calisan_adi.Clear();
            txt_calisan_soyadi.Clear();
            radio_calisan_cinsiyet_erkek.Checked = false;
            radio_calisan_cinsiyet_kadin.Checked = false;
            txt_calisan_tc.Clear();
            secilenFotoYolu = "";
            pcb_calisan_foto.ImageLocation = null;
            pcb_calisan_foto.Image = null;
            mtxt_calisan_gsm.Clear();
            txt_calisan_email.Clear();
            txt_calisan_adres.Clear();
            txt_calisan_kullanici_adi.Clear();
            txt_calisan_sifre.Clear();
            nud_calisan_maas.Value = 0;
            UcCalisanEkle_Load(this, EventArgs.Empty); // tarih ve yetki varsayılanlarını geri yükler
        }

        private Calisan FormdanCalisanOlustur()
        {
            string cinsiyet = radio_calisan_cinsiyet_erkek.Checked ? "Erkek"
                            : radio_calisan_cinsiyet_kadin.Checked ? "Kadın"
                            : "";
           
            return new Calisan
            {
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
