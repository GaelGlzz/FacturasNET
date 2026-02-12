using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;


namespace MongoDBApp.Data
{
    public sealed class MongoConnection
    {
        private static MongoConnection _instance;
        private static readonly object _lock = new object();

        public IMongoDatabase Database { get; }

        private MongoConnection()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            Database = client.GetDatabase("FacturacionDB");
        }

        public static MongoConnection Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new MongoConnection();
                    return _instance;
                }
            }
        }
    }
}
