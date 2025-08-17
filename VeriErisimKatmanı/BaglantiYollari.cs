using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeriErisimKatmanı
{
    internal class BaglantiYollari
    {
        // Static proje build edildiğinde sunucu rami üzerinde otomatik olarak oluşur
        // Kullanılması için nesne oluşturmak gerekmez

        public static string LocalYol = @"Data Source=DESKTOP-AKFTUSI\SQLEXPRESS; Initial Catalog= NORTHWND; Integrated Security= True";

        public static string CanliSunucu = @"Data Source=mssql01.trwww.com; Inital Catalog=NORTWND; Integrated Security=True";
    }
}
