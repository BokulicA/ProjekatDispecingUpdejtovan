using System.Data;
using System.Data.SqlClient;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class SPKamionDBKlasa
    {
        private string _konekcija;
        public SPKamionDBKlasa(string konekcija) { _konekcija = konekcija; }

        public DataSet DajSveKamione()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_konekcija))
            { new SqlDataAdapter(new SqlCommand("DajSveKamione", conn) { CommandType = CommandType.StoredProcedure }).Fill(ds); }
            return ds;
        }

        public DataSet DajKamionPoRegistraciji(string reg)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("DajKamionPoRegistraciji", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Registracija", reg);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public bool DodajKamion(KamionKlasa k)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("NoviKamion", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Registracija", k.Registracija);
                cmd.Parameters.AddWithValue("@Marka", k.Marka);
                cmd.Parameters.AddWithValue("@Nosivost", k.Nosivost);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool IzmeniKamion(string staraReg, KamionKlasa k)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("IzmeniKamion", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@StaraRegistracija", staraReg);
                cmd.Parameters.AddWithValue("@Registracija", k.Registracija);
                cmd.Parameters.AddWithValue("@Marka", k.Marka);
                cmd.Parameters.AddWithValue("@Nosivost", k.Nosivost);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ObrisiKamion(string reg)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("ObrisiKamion", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Registracija", reg);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
