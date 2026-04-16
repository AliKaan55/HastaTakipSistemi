using System.Data.SqlClient;
namespace HastaTakipSistemi
{
    internal class frmSqlBaglanti
    {
        string adres = @"Data Source=DESKTOP-L8F1FGT\SQLEXPRESS01;Initial Catalog=db_HastaneYönetim;Integrated Security=True;Encrypt=False;";
        public SqlConnection baglan()
        {
          SqlConnection baglanti= new SqlConnection(adres);
            baglanti.Open();
            return baglanti;
        }
    }
}
