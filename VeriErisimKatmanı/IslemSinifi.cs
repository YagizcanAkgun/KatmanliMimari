using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeriErisimKatmanı
{
    public class IslemSinifi
    {
        SqlConnection conn;
        SqlCommand cmd;

        public IslemSinifi() 
        {
            //conn = new SqlConnection(@"Data Source=DESKTOP-AKFTUSI\SQLEXPRESS; Inital Catalog= NORTHWND; Integrated Security= True");
            conn = new SqlConnection(BaglantiYollari.LocalYol);
            cmd = conn.CreateCommand();
        }

        #region Kategori Metotları

        // Kategori Ekleme

        public bool KategoriEkle(string isim, string aciklama)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Categories(CategoryName, Descriptions) VALUES(@isim,@aciklama)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", isim);
                cmd.Parameters.AddWithValue("@aciklama", aciklama);
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        public bool KategoriEkle(Kategori kat)
        {
            try 
            {
                cmd.CommandText = "INSERT INTO Categories(CategoryName, Description) VALUES(@i,@a)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue(@"a", kat.aciklama);
                cmd.Parameters.AddWithValue(@"i", kat.isim);
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        public List<Kategori> KategoriListele()
        {
            List<Kategori> kategoriler = new List<Kategori>();
            try
            {
                cmd.CommandText = "SELECT CategoryID, CategoryName, Description FROM Categories";
                cmd.Parameters.Clear();
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kategori kat = new Kategori();
                    kat.ID = reader.GetInt32(0);
                    kat.isim = reader.GetString(1);
                    if (!reader.IsDBNull(2)) // Gelen veri NULL değil ise
                    {
                        kat.aciklama = reader.GetString(2);
                    }
                    else
                    {
                        kat.aciklama = "Kategori açıklaması girilmemiştir";
                    }
                    kategoriler.Add(kat);
                }
                return kategoriler;
            }
            catch
            {
                return null;
            }
            finally
            {
                conn.Close();
            }
        }

        public void sil(int KatID)
        {
            try
            {
                cmd.CommandText = "DELETE Categories WHERE CategoryID=@cid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@cid", KatID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        public bool KategoriDuzenle(Kategori kat)
        {
            try 
            {
                cmd.CommandText = "UPDATE Categories SET CategoryName=@cn, Descriptşon=@ds WHERE CategoryID=@cid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@cid", kat.ID);
                //SqlParameter sp = new SqlParameter("@cn", kat.isim);
                //cmd.Parameters.Add(sp);
                cmd.Parameters.AddWithValue("@cn", kat.isim);
                cmd.Parameters.AddWithValue("@ds", kat.aciklama);
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                conn.Close();
            }

        }

        public bool KategoriIsimKontrol(string isim)
        {
            try
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Categories WHERE CategoryName=@cn";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@cn", isim);
                conn.Open();

                int sayi = Convert.ToInt32(cmd.ExecuteScalar());
                if (sayi == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                conn.Close();
            }
        }

        #endregion

        #region Ürün Metotları

        public List<Urun> UrunListele()
        {
            List<Urun> urunler = new List<Urun>();
            try
            {
                cmd.CommandText = "SELECT P.ProductID, P.ProductName, P.SupplierID, S.CompanyName, P.CategoryID, C.CategoryName, P.UnitPrice, P.UnitsInStock, P.ReorderLevel, P.Discontinued FROM Products AS P JOIN Suppliers AS S ON P.SupplierID = S.SupplierID JOIN Categories AS C ON  P.CategoryID = C.CategoryID";
                cmd.Parameters.Clear();
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Urun u = new Urun();
                    u.UrunID = reader.GetInt32(0);
                    u.UrunAdi = reader.GetString(1);
                    u.TedarikciID = reader.GetInt32(2);
                    u.Tedarikci = reader.GetString(3);
                    u.KategoriID = reader.GetInt32(4);
                    u.Kategori = reader.GetString(5);
                    u.Fiyat = reader.GetDecimal(6);
                    u.Stok = reader.GetInt16(7);
                    u.GuvelikStok = reader.GetInt16(8);
                    u.SatistaMi = reader.GetBoolean(9);
                    urunler.Add(u);
                }
                return urunler;
            }
            catch
            {
                return null;
            }
            finally
            {
                conn.Close();
            }
        }

        public bool UrunEkle(Urun urn)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Products(ProductName,SupplierID,CategoryID,UnitPrice,UnitsInStock,ReorderLevel,Discontinued) VALUES (@productName,@supplierID,@categoryID,@unitPrice,@unitsInStock,@reorderLevel,@discontinued)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@productName",urn.UrunAdi);
                cmd.Parameters.AddWithValue("@suppliersID",urn.TedarikciID);
                cmd.Parameters.AddWithValue("@categoryID",urn.KategoriID);
                cmd.Parameters.AddWithValue("@unitPrice",urn.Fiyat);
                cmd.Parameters.AddWithValue("@unitsInStock",urn.Stok);
                cmd.Parameters.AddWithValue("@reorderLevel",urn.GuvelikStok);
                cmd.Parameters.AddWithValue("@discontinued",urn.SatistaMi);
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        public void KategoriSil(int UrunID)
        {
            try
            {
                cmd.CommandText = "DELETE Products WHERE ProductID = @pid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@pid", UrunID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        public bool UrunDuzenle(Urun urn)
        {
            try
            {
                cmd.CommandText = "UPDATE Products SET ProductName = @pn, SupplierID = @sid, CategoryID = @cid, UnitPrice = @up, UnitsInStock = @uis, ReorderLevel = @rl, Discontinued = @dc WHERE ProductID = @pid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@pid", urn.UrunID);
                cmd.Parameters.AddWithValue("@pn",urn.UrunAdi);
                cmd.Parameters.AddWithValue("@sid",urn.TedarikciID);
                cmd.Parameters.AddWithValue("@cid", urn.KategoriID);
                cmd.Parameters.AddWithValue("@up", urn.Fiyat);
                cmd.Parameters.AddWithValue("@uis", urn.Stok);
                cmd.Parameters.AddWithValue("@rl",urn.GuvelikStok);
                cmd.Parameters.AddWithValue("@dc",urn.SatistaMi);
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        public bool UrunIsimKontrol(string isim)
        {
            try
            {
                cmd.CommandText = "SELECT COUNT (*) FROM Products WHERE ProductName = @pn";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@pn", isim);
                conn.Open();

                int sayi = Convert.ToInt32(cmd.ExecuteScalar());

                if (sayi == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                conn.Close();
            }
        }
        #endregion

        #region Tedarikçi Metotları

        // Listeleme yapılmadı Joın kısmı anlaşılmamış

        public bool TedarikciEKle(Tedarikciler ted)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Suppliers(SupplierID, CompanyName, ContactName, Address, City, Region, Country, Phone) VALUES (@supplierID, @companyName, @contactName, @address, @city, @region, @country, @phone)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@supplierID", ted.ID);
                cmd.Parameters.AddWithValue("@companyName", ted.FirmaADi);
                cmd.Parameters.AddWithValue("@contactName", ted.KisiAdi);
                cmd.Parameters.AddWithValue("@address", ted.Adres);
                cmd.Parameters.AddWithValue("@city", ted.Sehir);
                cmd.Parameters.AddWithValue("@region", ted.Bölge);
                cmd.Parameters.AddWithValue("country", ted.Ulke);
                cmd.Parameters.AddWithValue("phone", ted.TelNo);
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        public void TedarikciSil(int ID)
        {
            try
            {
                cmd.CommandText = "DELETE Suppliers WHERE SupplierID = @sid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@sid",ID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        public bool TedarikciDuzenle(Tedarikciler ted)
        {
            try
            {
                cmd.CommandText = "UPDATE Suppliers SET CompanyName = @cn, ContactName = @ctn, Address = @ad, City = @cy, Counrty ctry, Phone = @ph WHERE SupplierID = @sid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@sid", ted.ID);
                cmd.Parameters.AddWithValue("@cn", ted.FirmaADi);
                cmd.Parameters.AddWithValue("@ctn", ted.KisiAdi);
                cmd.Parameters.AddWithValue("@ad", ted.Adres);
                cmd.Parameters.AddWithValue("@cy", ted.Sehir);
                cmd.Parameters.AddWithValue("@ctry", ted.Ulke);
                cmd.Parameters.AddWithValue("@ph", ted.TelNo);
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        public bool TedarikciFirmaKontrol(string isim)
        {
            try
            {
                cmd.CommandText = "SELECT COUNT (*) FROM Suppliers WHERE CompanyName = @cn";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@cn", isim);
                conn.Open();

                int sayi = Convert.ToInt32(cmd.ExecuteScalar());

                if(sayi == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
                
            }
            finally
            {
                conn.Close();
            }
        }

        #endregion

        #region Personel Metotları

        public bool PersonelEkle(Personeller personeller)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Employees(EmployeeID, LastName, FirstName, Title, BirthDate, Address, City, Region, Country) VALUES (@employeedID, @lastName, @firstName, @title, @birthDate, @address, @city, @region, @country)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@employeedID", personeller.ID);
                cmd.Parameters.AddWithValue("@lastName", personeller.SoyIsim);
                cmd.Parameters.AddWithValue("@firstName", personeller.isim);
                cmd.Parameters.AddWithValue("@title", personeller.Makami);
                cmd.Parameters.AddWithValue("@birthDate", personeller.DogumGunu);
                cmd.Parameters.AddWithValue("@address", personeller.Adres);
                cmd.Parameters.AddWithValue("@city", personeller.Sehir);
                cmd.Parameters.AddWithValue("@region", personeller.Bolge);
                cmd.Parameters.AddWithValue("@country", personeller.Ulke);
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        public bool PersonelKontrol(string isim)
        {
            try
            {
                cmd.CommandText = "SELECT COUNT (*) Employees WHERE LastName = @ln";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ln", isim);
                conn.Open() ;
                cmd.ExecuteNonQuery();

                int sayi = Convert.ToInt32(cmd.ExecuteScalar());

                if(sayi ==  0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                conn.Close();
            }
        }

        public bool PersonelDuzenle(Personeller per)
        {
            try
            {
                cmd.CommandText = "UPDATE Employees SET LastName = @ln, FirstName = @fn, Title = @tt, BirthDate = @bd, Address = @ad, City = @cty, Region = @reg, Country = @cntry WHERE EmployeID = empid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ln", per.SoyIsim);
                cmd.Parameters.AddWithValue("@fn", per.isim);
                cmd.Parameters.AddWithValue("@tt", per.Makami);
                cmd.Parameters.AddWithValue("@bd", per.DogumGunu);
                cmd.Parameters.AddWithValue("@ad", per.Adres);
                cmd.Parameters.AddWithValue("@cty", per.Sehir);
                cmd.Parameters.AddWithValue("@reg", per.Bolge);
                cmd.Parameters.AddWithValue("@cntry", per.Ulke);
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        public void PersonelSİlme(int ID)
        {
            try
            {
                cmd.CommandText = "DELETE Employees WHERE EmployeeID = @empid";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@empid", ID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        #endregion

        #region Sipariş Metotları

        //public bool SiparisEKle(Siparisler sip, Tedarikciler ted, Personeller per)
        //{
        //    try
        //    {
        //        cmd.CommandText = "INSERT INTO Orders(OrderID,OrderDate), Customers(CustomerID), Eployees(EployeeID)";
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }
        //}

        // Sipariş metodu yapılamadı 
        #endregion

    }
}
