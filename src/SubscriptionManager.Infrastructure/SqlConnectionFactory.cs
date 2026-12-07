using System.Data;
using Microsoft.Data.SqlClient;

namespace SubscriptionManager.Infrastructure;

public class SqlConnectionFactory(string connectionString) : ISqlConnectionFactory
{
    public IDbConnection CreateConnection()
    {
        return new SqlConnection(connectionString);
    }
}

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}