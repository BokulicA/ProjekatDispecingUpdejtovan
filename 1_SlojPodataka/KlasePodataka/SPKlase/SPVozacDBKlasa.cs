using System;
using System.Data;
using System.Data.SqlClient;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class SPVozacDBKlasa
    {
        private string _konekcija;
        public SPVozacDBKlasa(string konekcija) { _konekcija = konekcija; }

        public DataSet DajSveVozace()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_konekcija))
            { new SqlDataAdapter(new SqlCommand("DajSveVozace", conn) { CommandType = CommandType.StoredProcedure }).Fill(ds); }
            return ds;
        }

        public DataSet DajVozacaPoID(int id)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("DajVozacaPoID", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@VozacID", id);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public bool DodajVozaca(VozacKlasa v)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("NoviVozac", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Ime", v.Ime);
                cmd.Parameters.AddWithValue("@Prezime", v.Prezime);
                cmd.Parameters.AddWithValue("@BrojTelefona", v.BrojTelefona);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool IzmeniVozaca(int id, VozacKlasa v)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("IzmeniVozaca", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@VozacID", id);
                cmd.Parameters.AddWithValue("@Ime", v.Ime);
                cmd.Parameters.AddWithValue("@Prezime", v.Prezime);
                cmd.Parameters.AddWithValue("@BrojTelefona", v.BrojTelefona);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ObrisiVozaca(int id)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("ObrisiVozaca", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@VozacID", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
