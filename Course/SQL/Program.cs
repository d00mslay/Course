using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.SqlServer.Storage.Internal;
using System.Data.SqlTypes;
using System.Configuration;
namespace SQL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            ADOFrameWork ado = new ADOFrameWork(connectionString);
            ado.Show();

            EFrameWork ef = new EFrameWork();
            ef.Show();

        }
    }
}
