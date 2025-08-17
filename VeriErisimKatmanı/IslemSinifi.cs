using System;
using System.Collections.Generic;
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

    }
}
