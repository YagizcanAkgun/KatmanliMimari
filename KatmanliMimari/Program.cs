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

            Kategori kat = new Kategori();
            kat.isim = "Kalorifer";
            kat.aciklama = "Sıcak Su ile ısıtırız";

            if(islem.KategoriIsimKontrol(kat.isim))
            {
                if(islem.KategoriEkle(kat))
                {
                    Console.WriteLine("Ekleme Başarılı");
                }
                else
                {
                    Console.WriteLine("Bİr Hata Oluştu");
                }
            }
            else
            {
                Console.WriteLine("Bu Kategori Daha Önce Eklenmiş");
            }



            #endregion
        }
    }
}
