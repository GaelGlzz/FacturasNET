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
    public class FacturaRepository
    {
        private readonly IMongoCollection<Factura> _collection;

        public FacturaRepository()
        {
            _collection = MongoConnection.Instance.Database
                .GetCollection<Factura>("facturas");
        }

        public List<Factura> GetAll()
        {
            return _collection.Find(_ => true).ToList();
        }

        public void Insert(Factura factura)
        {
            _collection.InsertOne(factura);
        }

        public void Delete(ObjectId id)
        {
            var filter = Builders<Factura>.Filter.Eq(f => f.Id, id);
            _collection.DeleteOne(filter);
        }
    }
}
