using System;
using System.Collections.Generic;

namespace KutuphaneSistemi
{
    class Kitap
    {
        public string ISBN;
        public string Ad;
        public string Yazar;
        public bool OduncteMi;
    }

    class Uye
    {
        public int UyeNo;
        public string AdSoyad;
        public List<Kitap> AldigiKitaplar;

        public Uye()
        {
            AldigiKitaplar = new List<Kitap>();
        }
    }

    class Kutuphane
    {
        public List<Kitap> Kitaplar;
        public List<Uye> Uyeler;

        public Kutuphane()
        {
            Kitaplar = new List<Kitap>();
            Uyeler = new List<Uye>();
        }

        public void KitapEkle()
        {
            Kitap k = new Kitap();

            Console.Write("ISBN: ");
            k.ISBN = Console.ReadLine();

            Console.Write("Kitap Adı: ");
            k.Ad = Console.ReadLine();

            Console.Write("Yazar: ");
            k.Yazar = Console.ReadLine();

            k.OduncteMi = false;
            Kitaplar.Add(k);

            Console.WriteLine("Kitap eklendi.");
        }

        public void KitapListele()
        {
            if (Kitaplar.Count == 0)
            {
                Console.WriteLine("Hiç kitap yok.");
                return;
            }

            for (int i = 0; i < Kitaplar.Count; i++)
            {
                Kitap k = Kitaplar[i];

                Console.WriteLine(
                    k.ISBN + " - " +
                    k.Ad + " - " +
                    k.Yazar + " - " +
                    (k.OduncteMi ? "Ödünçte" : "Müsait")
                );
            }
        }

        public void KitapAra()
        {
            Console.Write("Aranacak kitap adı: ");
            string aranan = Console.ReadLine();

            bool bulundu = false;

            for (int i = 0; i < Kitaplar.Count; i++)
            {
                if (Kitaplar[i].Ad.ToLower().Contains(aranan.ToLower()))
                {
                    Console.WriteLine(
                        Kitaplar[i].Ad + " - " + Kitaplar[i].Yazar
                    );
                    bulundu = true;
                }
            }

            if (!bulundu)
            {
                Console.WriteLine("Kitap bulunamadı.");
            }
        }

        public void KitapSil()
        {
            Console.Write("Silinecek ISBN: ");
            string isbn = Console.ReadLine();

            bool silindi = false;

            for (int i = 0; i < Kitaplar.Count; i++)
            {
                if (Kitaplar[i].ISBN == isbn)
                {
                    Kitaplar.RemoveAt(i);
                    silindi = true;
                    Console.WriteLine("Kitap silindi.");
                    break;
                }
            }

            if (!silindi)
            {
                Console.WriteLine("Kitap bulunamadı.");
            }
        }

        public void UyeEkle()
        {
            Uye u = new Uye();

            Console.Write("Üye No: ");
            u.UyeNo = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ad Soyad: ");
            u.AdSoyad = Console.ReadLine();

            Uyeler.Add(u);
            Console.WriteLine("Üye eklendi.");
        }

        public void UyeListele()
        {
            if (Uyeler.Count == 0)
            {
                Console.WriteLine("Üye yok.");
                return;
            }

            for (int i = 0; i < Uyeler.Count; i++)
            {
                Console.WriteLine(
                    Uyeler[i].UyeNo + " - " + Uyeler[i].AdSoyad
                );
            }
        }

        public void OduncVer()
        {
            Console.Write("Üye No: ");
            int uyeNo = Convert.ToInt32(Console.ReadLine());

            Uye secilenUye = null;

            for (int i = 0; i < Uyeler.Count; i++)
            {
                if (Uyeler[i].UyeNo == uyeNo)
                {
                    secilenUye = Uyeler[i];
                    break;
                }
            }

            if (secilenUye == null)
            {
                Console.WriteLine("Üye bulunamadı.");
                return;
            }

            Console.Write("ISBN: ");
            string isbn = Console.ReadLine();

            Kitap secilenKitap = null;

            for (int i = 0; i < Kitaplar.Count; i++)
            {
                if (Kitaplar[i].ISBN == isbn)
                {
                    secilenKitap = Kitaplar[i];
                    break;
                }
            }

            if (secilenKitap == null)
            {
                Console.WriteLine("Kitap bulunamadı.");
                return;
            }

            if (secilenKitap.OduncteMi)
            {
                Console.WriteLine("Kitap zaten ödünçte.");
                return;
            }

            secilenKitap.OduncteMi = true;
            secilenUye.AldigiKitaplar.Add(secilenKitap);

            Console.WriteLine("Kitap ödünç verildi.");
        }

        public void OduncListe()
        {
            bool varMi = false;

            for (int i = 0; i < Uyeler.Count; i++)
            {
                if (Uyeler[i].AldigiKitaplar.Count > 0)
                {
                    Console.WriteLine("--- " + Uyeler[i].AdSoyad + " ---");

                    for (int j = 0; j < Uyeler[i].AldigiKitaplar.Count; j++)
                    {
                        Console.WriteLine(
                            Uyeler[i].AldigiKitaplar[j].Ad
                        );
                    }

                    varMi = true;
                }
            }

            if (!varMi)
            {
                Console.WriteLine("Ödünç kitap yok.");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Kutuphane kutuphane = new Kutuphane();

            while (true)
            {
                Console.WriteLine("---- KÜTÜPHANE SİSTEMİ---- ");
                Console.WriteLine("1. Yeni Kitap Ekle");
                Console.WriteLine("2. Tüm Kitapları Listele");
                Console.WriteLine("3. Kitap Ara");
                Console.WriteLine("4. Kitap Sil");
                Console.WriteLine("5. Üye Ekle");
                Console.WriteLine("6. Üyeleri Listele");
                Console.WriteLine("7. Kitap Ödünç Ver");
                Console.WriteLine("8. Ödünç Alınan Kitapları Listele");
                Console.WriteLine("0. Çıkış");

                Console.Write("Seçim: ");
                string secim = Console.ReadLine();

                if (secim == "1") kutuphane.KitapEkle();
                else if (secim == "2") kutuphane.KitapListele();
                else if (secim == "3") kutuphane.KitapAra();
                else if (secim == "4") kutuphane.KitapSil();
                else if (secim == "5") kutuphane.UyeEkle();
                else if (secim == "6") kutuphane.UyeListele();
                else if (secim == "7") kutuphane.OduncVer();
                else if (secim == "8") kutuphane.OduncListe();
                else if (secim == "0") break;
                else Console.WriteLine("Hatalı seçim");
            }
        }
    }
}
