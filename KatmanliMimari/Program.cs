using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VeriErisimKatmanı;

namespace KatmanliMimari
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IslemSinifi islem = new IslemSinifi();

            #region Kategori Listeleme

            //List<Kategori> Kategoriler = islem.KategoriListele();

            //foreach (Kategori item in Kategoriler)
            //{
            //    Console.WriteLine((item.ID) + ") " + (item.isim));
            //}

            #endregion

            #region Kategori Ekle

            //Kategori kat = new Kategori();
            //kat.isim = "Kalorifer";
            //kat.aciklama = "Sıcak Su ile ısıtırız";

            //if(islem.KategoriIsimKontrol(kat.isim))
            //{
            //    if(islem.KategoriEkle(kat))
            //    {
            //        Console.WriteLine("Ekleme Başarılı");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Bİr Hata Oluştu");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Bu Kategori Daha Önce Eklenmiş");
            //}



            #endregion

            #region Ürün Ekleme

            Urun u = new Urun();
            u.UrunAdi = "Palamut Lakerdası";
            u.KategoriID = 8;
            u.TedarikciID = 5;
            u.Fiyat = 450;
            u.Stok = 100;
            u.GuvelikStok = 75;
            u.SatistaMi = false;

            if(islem.UrunEkle(u))
            {
                Console.WriteLine("Ürün ekleme işlemi başarılı");
            }
            else
            {
                Console.WriteLine("Ürün ekleme işlemi başarısız lütfen tekrar deneyiniz");
            }
            #endregion

            #region Ürün Listeleme

            //List<Urun> urunler = islem.UrunListele();

            //foreach (Urun item in urunler)
            //{

            //    Console.WriteLine("*-*-*-*-*-*-*-" + (item.UrunID) + "*-*-*-*-*-*-*-");
            //    Console.WriteLine("İsim = " + (item.UrunAdi));
            //    Console.WriteLine("Fiyat = " + (item.Fiyat) + " TL");
            //    Console.WriteLine("Kategori = " + (item.Kategori));
            //    Console.WriteLine("Tedarikçi = " + (item.Tedarikci));
            //    Console.WriteLine("");
            //}

            #endregion

            #region Satışı devam eden ürünler

            //List<Urun> urunler = islem.UrunListele();

            //foreach (Urun item in urunler)
            //{
            //    if(!item.SatistaMi)
            //    {
            //        Console.WriteLine("*-*-*-*-*-*-*-" + (item.UrunID) + "*-*-*-*-*-*-*-");
            //        Console.WriteLine("İsim = " + (item.UrunAdi));
            //        Console.WriteLine("Fiyat = " + (item.Fiyat) + " TL");
            //        Console.WriteLine("Kategori = " + (item.Kategori));
            //        Console.WriteLine("Tedarikçi = " + (item.Tedarikci));
            //        Console.WriteLine("");
            //    }
            //}

            #endregion
        }
    }
}
