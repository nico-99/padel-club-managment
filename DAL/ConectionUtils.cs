using System.Configuration;

namespace DAL
{
    public static class ConectionUtils
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["PadelClubConn"].ConnectionString;
        }
    }
}
