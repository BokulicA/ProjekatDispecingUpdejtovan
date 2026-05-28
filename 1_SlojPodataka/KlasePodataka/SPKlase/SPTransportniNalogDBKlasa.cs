using System.Data;
using System.Data.SqlClient;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class SPTransportniNalogDBKlasa
    {
        private string _konekcija;
        public SPTransportniNalogDBKlasa(string konekcija) { _konekcija = konekcija; }

        public DataSet DajSveNaloge()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_konekcija))
            { new SqlDataAdapter(new SqlCommand("DajSveNaloge", conn) { CommandType = CommandType.StoredProcedure }).Fill(ds); }
            return ds;
        }

        public DataSet DajKreiraneNaloge()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_konekcija))
            { new SqlDataAdapter(new SqlCommand("DajKreiraneNaloge", conn) { CommandType = CommandType.StoredProcedure }).Fill(ds); }
            return ds;
        }

        public DataSet DajNalogePoKlijentu(int klijentID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("DajNalogePoKlijentu", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@KlijentID", klijentID);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public DataSet DajNalogPoID(int id)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("DajNalogPoID", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@NalogID", id);
                new SqlDataAdapter(cmd).Fill(ds);
            }
            return ds;
        }

        public bool DodajNalog(TransportniNalogKlasa n)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("NoviTransportniNalog", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Naziv", n.Naziv);
                cmd.Parameters.AddWithValue("@PolaznaDestinacija", n.PolaznaDestinacija);
                cmd.Parameters.AddWithValue("@KrajnjaDestinacija", n.KrajnjaDestinacija);
                cmd.Parameters.AddWithValue("@Nosivost", n.Nosivost);
                cmd.Parameters.AddWithValue("@KlijentID", n.KlijentID);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DodeliNalog(int nalogID, int vozacID, string registracija)
        {
            using (SqlConnection conn = new SqlConnection(_konekcija))
            {
                SqlCommand cmd = new SqlCommand("DodeliNalog", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@NalogID", nalogID);
                cmd.Parameters.AddWithValue("@VozacID", vozacID);
                cmd.Parameters.AddWithValue("@Registracija", registracija);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
