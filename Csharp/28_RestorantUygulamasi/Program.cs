namespace _28_RestorantUygulamasi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Proje Ödev

            /* ******** RESTAURANT OTOMASYONU **********
            Masa Siparişler Yemek Yönetici
            Toplam 5 Masa olacak
            ANAMENU
            1-Sipariş Al
            2-Hesap Al
            3-Menü Düzenle
            4-Çıkış
            
            Her gelen müşteri ilk boş masaya oturtulacak
            Kaç kişisiniz diye sorulacak ve her kişiye ayrı ayrı menü yazdırılarak yemek seçmesi istenecek.
            Yemek seçimi sonrası başka bir arzunuz var mı diye sorulacak.
            Evet -> Tekrar menü yazdır ve yemek siparişi al
            Hayır -> 1.masa 2. müşteri için aynı işlemleri yap
            Masadaki herkesin siparişi alındıysa tekrar ana menüye dön   
             */
            #endregion
            List<Masa> masalar = new List<Masa>()
            {
                new Masa(){Id=1,Dolu=false},
                new Masa(){Id=2,Dolu=false},
                new Masa(){Id=3,Dolu=false},
                new Masa(){Id=4,Dolu=false},
                new Masa(){Id=5,Dolu=false},
            };
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1-Sipariş al\n2-Hesap al\n3-Menü Düzenle\n4-Çıkış\n5-Yemek Ekle");
                int secim;
                if ((int.TryParse(Console.ReadLine(), out secim)) && secim > 0 && secim < 6)
                {
                    if (secim == 1)
                    {
                        Masa musteriMasa = new Masa();
                        Console.WriteLine("Kaç kişisiniz");
                        int kisiSayisi =Convert.ToInt32(Console.ReadLine());
                        musteriMasa = Masa.MasaDoldur(masalar);
                        if (musteriMasa == null)
                        {
                            Console.WriteLine("Maalesef doluyuz...");
                            Thread.Sleep(2000);
                            continue;
                        }
                        int i = 1;
                        while (kisiSayisi >= i)
                        {
                            musteriMasa.Siparisler.Add(Siparis.SiparisAl(musteriMasa.Id));
                            Console.WriteLine("Başka bir arzunuz var mı ? (E/H)");
                            bool cevap = Console.ReadLine().ToUpper() == "E" ? true : false;
                            if (!cevap)
                            {
                                Console.Clear();
                                i++;
                            }

                        }

                    }
                    else if (secim == 2)
                    {
                        Masa.DoluMasa(masalar);
                        Siparis.HesapAl(masalar);

                    }
                    else if (secim == 3)
                    {
                        Yemek.MenuDuzenle();
                    }
                    else if (secim==4)
                    {
                        Console.WriteLine("Uygulama kapanıyor gün sonu almayı unutma");
                        for (int i = 5; i >0; i--)
                        {
                            Console.WriteLine($"{i}");
                            Thread.Sleep(1000);
                            Console.Clear();

                        }
                        break;
                    }
                    else if(secim==5)
                    {
                        Yemek.YemekEkle();
                        
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Hatalı seçim");
                        Thread.Sleep(2000);
                    }
                }
            }
        }
    }
}
