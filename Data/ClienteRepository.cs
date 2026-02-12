using MongoDB.Bson;
using MongoDB.Driver;
using MongoDBApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MongoDBApp.Data
{
    public class ClienteRepository
    {
        private readonly IMongoCollection<Cliente> _collection;

        public ClienteRepository()
        {
            _collection = MongoConnection.Instance.Database
                .GetCollection<Cliente>("clientes");
        }

        public List<Cliente> GetAll()
        {
            return _collection.Find(_ => true).ToList();
        }

        public void Insert(Cliente cliente)
        {
            _collection.InsertOne(cliente);
        }

        public void Update(Cliente cliente)
        {
            var filter = Builders<Cliente>.Filter.Eq(c => c.Id, cliente.Id);
            _collection.ReplaceOne(filter, cliente);
        }

        public void Delete(ObjectId id)
        {
            var filter = Builders<Cliente>.Filter.Eq(c => c.Id, id);
            _collection.DeleteOne(filter);
        }
    }
}
