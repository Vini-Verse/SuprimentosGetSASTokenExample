namespace Suprimentos
{
    public class StorageAccountConnectionString
    {
        public string ConnectionString { get; set; }

        public string AccountName { get; set; }
        public string AccountKey { get; set; }
        public StorageAccountConnectionString(string connectionString, string accountName, string accountKey)
        {
            ConnectionString = connectionString;
            AccountName = accountName;
            AccountKey = accountKey;
        }
    }
}
