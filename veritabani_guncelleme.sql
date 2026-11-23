-- ========================================================
-- Mevcut veritabanını yeni kurallara uyarlar (bir kez çalıştırın):
--  * Örnek çalışanların T.C. kimlik numaraları geçerli numaralarla değiştirilir
--  * Telefonlar (555) 123-4567 biçimine getirilir
-- Şifreler için işlem gerekmez: eski düz metin şifreler ilk girişte otomatik hashlenir.
-- ========================================================
USE teknik_servis;

UPDATE calisanlar SET tc = '10000010428', telefon = '(555) 111-0004' WHERE tc = '10000000004';
UPDATE calisanlar SET tc = '10000010114', telefon = '(555) 111-0001' WHERE tc = '10000000001';
UPDATE calisanlar SET tc = '10000010282', telefon = '(555) 111-0002' WHERE tc = '10000000002';
UPDATE calisanlar SET tc = '10000010350', telefon = '(555) 111-0003' WHERE tc = '10000000003';
