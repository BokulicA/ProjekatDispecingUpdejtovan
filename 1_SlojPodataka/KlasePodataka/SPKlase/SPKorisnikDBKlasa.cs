using System;
using System.Data;
using System.Data.SqlClient;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class SPKorisnikDBKlasa
    {
        private string _konekcija;
        public SPKorisnikDBKlasa(string konekcija) { _konekcija = konekcija; }

        public DataSet DajSveKorisnike()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_konekcija))
            { new SqlDataAdapter(new SqlCommand("DajSveKorisnike", conn) { CommandType = CommandType.StoredProcedure }).Fill(ds); }
            return ds;
        }

        public DataSet DajKorisnikaPoID(int id)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("DajKorisnikaPoID", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@KorisnikID", id);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public KorisnikKlasa DajKorisnikaPoKorisnickomImenu(string km)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("DajKorisnikaPoKorisnickomImenu", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@KorisnickoIme", km);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return new KorisnikKlasa
                        {
                            KorisnikID = Convert.ToInt32(r["KorisnikID"]),
                            Ime = r["Ime"].ToString(),
                            Prezime = r["Prezime"].ToString(),
                            KorisnickoIme = r["KorisnickoIme"].ToString(),
                            Lozinka = r["Lozinka"].ToString(),
                            TipKorisnika = r["TipKorisnika"].ToString()
                        };
                }
            }
            return null;
        }

        public bool DodajKorisnika(KorisnikKlasa k)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("NoviKorisnik", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Ime", k.Ime);
                cmd.Parameters.AddWithValue("@Prezime", k.Prezime);
                cmd.Parameters.AddWithValue("@KorisnickoIme", k.KorisnickoIme);
                cmd.Parameters.AddWithValue("@Lozinka", k.Lozinka);
                cmd.Parameters.AddWithValue("@TipKorisnika", k.TipKorisnika);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool IzmeniKorisnika(int id, KorisnikKlasa k)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("IzmeniKorisnika", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@KorisnikID", id);
                cmd.Parameters.AddWithValue("@Ime", k.Ime);
                cmd.Parameters.AddWithValue("@Prezime", k.Prezime);
                cmd.Parameters.AddWithValue("@KorisnickoIme", k.KorisnickoIme);
                cmd.Parameters.AddWithValue("@Lozinka", k.Lozinka);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ObrisiKorisnika(int id)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("ObrisiKorisnika", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@KorisnikID", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
