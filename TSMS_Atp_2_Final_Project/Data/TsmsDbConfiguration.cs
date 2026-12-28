using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.SqlServer;

namespace TSMS_Atp_2_Final_Project.Data
{
    /// <summary>
    /// Code-based replacement of the &lt;entityFramework&gt; section of Web.config.
    /// </summary>
    public class TsmsDbConfiguration : DbConfiguration
    {
        public TsmsDbConfiguration()
        {
            SetDefaultConnectionFactory(new LocalDbConnectionFactory("mssqllocaldb"));
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
        }
    }
}
