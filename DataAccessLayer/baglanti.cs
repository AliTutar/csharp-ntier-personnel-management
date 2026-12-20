using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class baglanti
    {
        public static SqlConnection bgl = new SqlConnection(@"Data Source=DESKTOP-A8VTLLB\SQLEXPRESS;Initial Catalog=DbPersonel;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
    }
}
