using Microsoft.Extensions.Configuration;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Data
{
    /// <summary>
    /// Creates TsmsDBContext instances on the ConnectionStrings:TsmsDBContext setting of appsettings.json.
    /// </summary>
    public class TsmsDbContextFactory
    {
        private readonly string _connectionString;

        public TsmsDbContextFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("TsmsDBContext");
        }

        public TsmsDBContext Create()
        {
            return new TsmsDBContext(_connectionString);
        }
    }
}
